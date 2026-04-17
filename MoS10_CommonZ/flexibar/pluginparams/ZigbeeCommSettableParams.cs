using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.utility;
namespace FlexiBarStub4.flexibar.pluginparams
{
    public class ZigbeeCommSettableParams : SettableParams, Limits
    {
        public ZigbeeCommSettableParams() : base(PluginTypes.LM3S_COMM)
        {
            setDefaults();
        }

        public ZigbeeCommSettableParams(int version) : base(PluginTypes.LM3S_COMM, version)
        {
        }

        public ZigbeeCommSettableParams(int hostCommTimeout, int hostCommFailTime, int eventPollTime, int registerPeriod) : base(PluginTypes.LM3S_COMM)
        {
            myHostCommTimeout = hostCommTimeout;
            myHostCommFailTime = hostCommFailTime;
            myEventPollTime = eventPollTime;
            myRegisterPeriod = registerPeriod;
        }

        public ZigbeeCommSettableParams(int size, int version, int hostCommTimeout, int hostCommFailTime, int eventPollTime, int registerPeriod) : this(version)
        {
            mySize = size;
            myHostCommTimeout = hostCommTimeout;
            myHostCommFailTime = hostCommFailTime;
            myEventPollTime = eventPollTime;
            myRegisterPeriod = registerPeriod;
        }

        // For all versions
        private int myHostCommTimeout;
        private int myHostCommFailTime;
        private int myEventPollTime;
        // KRTK - 12/24/2024 - Added as per new ICD changes
        private int myHostIPAddress;
        private int myRegisterPeriod;
        private const int EVENT_POLL_TIME = 10;
        private const int REGISTER_PERIOD = 10;

        private static readonly int DATA_SIZE = 4 + Limits.IP_ADDRESS_SIZE;

        public override void setDefaults()
        {
            base.setDefaults();
            HostCommTimeout = 10;
            HostCommFailTime = 0;
            EventPollTime = EVENT_POLL_TIME;
            RegisterPeriod = REGISTER_PERIOD;
            fireParameterChange();
            updateDisplay();
        }

        public override void setParam(string name, string value)
        {
            int val = Utils.intFromString(value);

            if (name.Equals("hostCommTimeout"))
            {
                myHostCommTimeout = val;
            }
            else if (name.Equals("hostCommFailTime"))
            {
                myHostCommFailTime = val;
            }
            else if (name.Equals("eventPollTime"))
            {
                myEventPollTime = val;
            }
            else if (name.Equals("registerPeriod"))
            {
                myRegisterPeriod = val;
            }
        }

        public void setParams(SettableParams @params)
        {
            base.setParams(@params);
            if (@params is ZigbeeCommSettableParams)
            {
                ZigbeeCommSettableParams p = (ZigbeeCommSettableParams)@params;
                myHostCommTimeout = p.HostCommTimeout;
                myHostCommFailTime = p.HostCommFailTime;
                myEventPollTime = p.EventPollTime;
                // KRTK - 12/24/2024 - Added as per new ICD changes
                myHostIPAddress = p.HostIPAddress;
                myRegisterPeriod = p.RegisterPeriod;
                fireParameterChange();
                updateDisplay();
            }

        }

        public virtual int HostCommTimeout
        {
            get
            {
                return myHostCommTimeout;
            }
            set
            {
                myHostCommTimeout = value;
            }
        }

        public virtual int HostCommFailTime
        {
            get
            {
                return myHostCommFailTime;
            }
            set
            {
                myHostCommFailTime = value;
            }
        }

        public virtual int EventPollTime
        {
            get
            {
                return myEventPollTime;
            }
            set
            {
                myEventPollTime = value;
            }
        }

        // KRTK - 12/24/2024 - Added as per new ICD changes
        public virtual int HostIPAddress
        {
            get
            {
                return myHostIPAddress;
            }
            set
            {
                myHostIPAddress = value;
            }
        }

        public virtual int RegisterPeriod
        {
            get
            {
                return myRegisterPeriod;
            }
            set
            {
                myRegisterPeriod = value;
            }
        }

        private int DataSize
        {
            get
            {
                return DATA_SIZE;
            }
        }

        /// <summary>
        /// Return the encoding of this preceded by the encoding of the superclass.
        /// </summary>
		public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[DataSize];
            int offset = 0;
            Utils.intToLittleEndian(myHostCommTimeout, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;
            Utils.intToLittleEndian(myHostCommFailTime, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;
            Utils.intToLittleEndian(myEventPollTime, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;
            // KRTK - 12/24/2024 - Added as per new ICD changes
            Utils.intToBigEndian(myHostIPAddress, res, offset, Limits.SIZEOF_LONG);
            offset += Limits.SIZEOF_LONG;
            Utils.intToLittleEndian(myRegisterPeriod, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;

            return base.encode(res);
        }

        /// <summary>
        /// Return the encoding of this preceded by the encoding of the superclass.
        /// </summary>
        public override sbyte[] encode(sbyte[] tail)
        {
            sbyte[] res = new sbyte[DataSize + (tail == null ? 0 : tail.Length)];
            int offset = 0;
            Utils.intToLittleEndian(myHostCommTimeout, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;
            Utils.intToLittleEndian(myHostCommFailTime, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;
            Utils.intToLittleEndian(myEventPollTime, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;
            // KRTK - 12/24/2024 - Added as per new ICD changes
            Utils.intToBigEndian(myHostIPAddress, res, offset, Limits.SIZEOF_LONG);
            offset += Limits.SIZEOF_LONG;
            Utils.intToLittleEndian(myRegisterPeriod, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;

            if (tail != null && tail.Length > 0)
            {
                Array.Copy(tail, 0, res, offset, tail.Length);
            }
            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                if (myDataOffset + DataSize <= buffer.Length)
                {
                    int i = 0;
                    myHostCommTimeout = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
                    myDataOffset += Limits.SIZEOF_BYTE;
                    myHostCommFailTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
                    myDataOffset += Limits.SIZEOF_BYTE;
                    myEventPollTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
                    myDataOffset += Limits.SIZEOF_BYTE;
                    // KRTK - 12/24/2024 - Added as per new ICD changes
                    myHostIPAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
                    myDataOffset += Limits.SIZEOF_LONG;
                    myRegisterPeriod = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
                    myDataOffset += Limits.SIZEOF_BYTE;

                    mySize += DataSize;
                }
                else
                {
                    //throw new MesgTooSmallException();
                }
            }
            return res;
        }

        public override string ToString()
        {
            return base.ToString() + ", hostCommTimeout=" + myHostCommTimeout + ", hostCommFailTime=" + myHostCommFailTime + ", eventPollTime=" + myEventPollTime + ", registerPeriod=" + myRegisterPeriod + ", ipAddress=" + Formats.ipAddressToString(myHostIPAddress);
        }
    }


}