using ConfigurationBsnsOps;
using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.DataOperations;
using NTPS5.BsnsOps.Model;
using System.Net.Sockets;
using System.Net;
using System.Runtime.CompilerServices;
using S5NTP.ErrorPublisher;
using System.Data;

namespace FlexiBarStub4.utility
{
    /// <summary>
    /// Holds higher priority in the service 
    /// This singleton class instantiate as soon as the service is started.
    /// This initiates all the background tasks and look up methods before listener task starts.
    /// </summary>
    public sealed class CommQueueManager
    {
        private static CommQueueManager instance = null;
        private static BarCommQueue_SS myCommQueue = null;
        private static UdpIPAdapter_3 myUdpLink = null;
        private static Hotel myGlobalOpts = null;
        private static IncomingSaleMessageProcessor saleCommQueue = null;
        private static Alarm alarm = null;
        //private static Dictionary<string, UdpIPAdapter_3> listListener = new();
        private static List< UdpIPAdapter_3> listListener = new();
        private static readonly object padlock = new object();
        public static List<AlarmOptions> alarmOptions = null;
        private static Addresses addresses = null;

        public static CommQueueManager GetInstance()
        {
            lock (padlock)
            {
                if (instance == null)
                {
                    instance = new CommQueueManager();
                }
                return instance;
            }
        }

        /// <summary>
        /// Default Constructor: Initates 
        /// 1. Initates all look up methods whose values are used across the service.
        /// 2. Starts long running threads to capture incoming traffic and send response/UI commands back to bar
        /// 3. Creates the IncomingQueue collectors 
        /// 4. Triggers Alarm instance to run in background
        /// 5. Runs BarCommandQueueLogger and KeepAlive Tasks
        /// </summary>
        public CommQueueManager()
        {
            //myGlobalOpts = new Hotel();
            updateHotelInfo();
            myCommQueue = new BarCommQueue_SS();
            Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);

            GenListenerList();
            openPort();
            openKeepAlivePort();
            openRegPort();
            getMyUpdLink();
            getMyUpdLink();
            saleCommQueue = new IncomingSaleMessageProcessor();
            Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);

            alarm = Alarm.GetInstance();
            Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);

            updateBarInfo();
            Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);

            SaleMsgnrToPms.taskAddSaleToCollectionAsync().ConfigureAwait(false);

            BarQueueLoggetTask.taskBarQueueLoggetTaskAsync().ConfigureAwait(false);

            System.Threading.Timer timer = null;
            timer = new System.Threading.Timer((obj) =>
            {
                KeepAliveTask.taskKeepAliveAsync().ConfigureAwait(false);
                timer.Dispose();
            },
            null, 3000000, System.Threading.Timeout.Infinite);
        }

        //Initiate BarCommQueue class for long running threads
        public static BarCommQueue_SS getMyBarCommQueue()
        {
            if (myCommQueue == null)
                myCommQueue = new BarCommQueue_SS();
            return myCommQueue;
        }

        //Initiates the sales process class to process all incoming sales
        public static IncomingSaleMessageProcessor getMySaleCommQueue()
        {
            if (saleCommQueue == null)
                saleCommQueue = new IncomingSaleMessageProcessor();
            return saleCommQueue;
        }

        //Initiates UdpIPAdapter_3 to process incoming data and send out response/outgoing packets
        public static UdpIPAdapter_3 getMyUpdLink()
        {
            if (myUdpLink == null)
                myUdpLink = new UdpIPAdapter_3(getMyBarCommQueue());
            return myUdpLink;
        }

        //generate a list of UdpIPAdapter_3 to divide the traffic into multiple class instances
        public static void GenListenerList()
        {
            for (int index = 0; index < Helper.getListenerThreadCount(); index++)
            {
                UdpIPAdapter_3 messageBucket = new UdpIPAdapter_3(getMyBarCommQueue());
                // messageBucket.Start();
                if (index > 0 && index % 250 == 0)
                {
                    Task.Delay(2000).ConfigureAwait(continueOnCapturedContext: false);
                }
                listListener.Add(messageBucket);
            }
        }

        //Get the list of UdpIPAdapter_3
        public static List<UdpIPAdapter_3> getMyUpdLinkList()
        {
            if (listListener.Count == 0)
                GenListenerList();
            return listListener;
        }

        //Get the lookup values from DB
        public static Hotel getMyGlobalOpts()
        {
            if (myGlobalOpts == null)
                myGlobalOpts = new Hotel();
            return myGlobalOpts;
        }

        //Initiates the Alarm class
        public static List<AlarmOptions> getMyAlarmOpts()
        {
            ConfigurationOps configurationOps = new(Helper.getConfig());
            // KRTK - 03/26/2024 - commented if condition as we should be fetching updated alarm options always
            //if (alarmOptions == null)
            alarmOptions = configurationOps.GetAlarmOptionsDtls();
            return alarmOptions;
        }

        //Update the Look up collections
        public static void updateHotelInfo()
        {
            myGlobalOpts = new Hotel();

            alarmOptions = getMyAlarmOpts();
            Alarm.UpdateAlarmOptions(alarmOptions);
        }

        //Update Bar info Collector
        public static void updateBarInfo()
        {
            BarInfoUpdateTrigger.taskUpdateBarInfo();
            Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);

            BarLockTrigger.BarLockTriggerSystem();
            Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);

            BarLockTrigger.taskSaveBarCmdTxnAsync();
            Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
        }

        //Get Addesses info From DB
        public static Addresses GetAddresses()
        {
            ConfigurationOps configurationOps = new(Helper.getConfig());
            if (addresses == null)
                addresses = configurationOps.Get_AddressesDtls(addresses);
            return addresses;
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void openPort()
        {
            try
            {
                foreach (int port in Device.myPortList)
                {
                    Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                    IPEndPoint localep = new IPEndPoint(IPAddress.Any, port);
                    socket.Bind(localep);
                    Device.mySockets.Add(socket);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - [openPort : CommQueueManager]", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [openPort : CommQueueManager] " + ex.Message);
            }
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void openKeepAlivePort()
        {
            try
            {
                IPEndPoint localep = new IPEndPoint(IPAddress.Any, Device.KeepAlivePort);
                Device.myKeepAliveSockets.Bind(localep);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - [openKeepAlivePort : CommQueueManager]", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [openKeepAlivePort : CommQueueManager] " + ex.Message);
            }
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void openRegPort()
        {
            try
            {
                IPEndPoint localep = new IPEndPoint(IPAddress.Any, Device.RegPort);
                Device.myRegSockets.Bind(localep);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - [openRegPort : CommQueueManager]", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [openRegPort : CommQueueManager] " + ex.Message);
            }
        }
    }
}
