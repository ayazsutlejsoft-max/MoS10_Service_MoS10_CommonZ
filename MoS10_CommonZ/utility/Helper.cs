using FlexiBarStub4.flexibar.mesgs;
using NTPS5.BsnsOps.Model;
using S5NTP.BarCommandBsnsOps;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Xml;

namespace FlexiBarStub4.utility
{
    #region HelperRegion
    /// <summary>
    /// Helper Class
    /// All type for commonly used Helper methods are defined in here
    /// </summary>
    public static class Helper
    {
        private static Thread th;

        public static string TracePath = System.Configuration.ConfigurationManager.AppSettings["TRACEPATH"];
        public static string ErrorPath = System.Configuration.ConfigurationManager.AppSettings["ERPATH"];
        public static string UDPPath = System.Configuration.ConfigurationManager.AppSettings["UDPPATH"];
        public static int TtlInstldBrCnt = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["TINSTLDBRCNT"]);
        public static int ThrtlChkCnt = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["THRTLECHECK"]);
        public static int KpAlvCntr = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["KPALIVETMR"]);
        public static int SndrThrdCntr = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SENDERTHREADCOUNT"]);

        private static string? CommandToken { get; set; }

        private static BarCommandOps brCmOps;
        /// <summary>
        /// get db config ftom app.config file
        /// </summary>
        /// <returns></returns>
        public static ApplicationDefaults getConfig()
        {
            ApplicationDefaults appDflts = new();
            appDflts.ConnectionStrings = new ConfigurationModel
            {
                DBConnection = System.Configuration.ConfigurationManager.
                        ConnectionStrings["STE.S5NTP"].ConnectionString
            };
            appDflts.TimeOut = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["TIMEOUT"]);
            appDflts.LogMode = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LOGMODE"]);
            appDflts.ERPATH = System.Configuration.ConfigurationManager.AppSettings["ERPATH"];
            appDflts.LOGERROR = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LOGERROR"]);
            appDflts.SRVCRPLYPATH = System.Configuration.ConfigurationManager.AppSettings["SRVCRPLYPATH"];
            appDflts.AUTOREPORTPATH = System.Configuration.ConfigurationManager.AppSettings["AUTOREPORTPATH"];
            appDflts.LOGFILESIZEMB = System.Configuration.ConfigurationManager.AppSettings["LOGFILESIZEMB"];
            appDflts.POSTDATAPATH = System.Configuration.ConfigurationManager.AppSettings["POSTDATAPATH"];
            appDflts.BRMDLXMLSVPATH = System.Configuration.ConfigurationManager.AppSettings["BRMDLXMLSVPATH"];
            appDflts.AutoReportTemplatesPath = System.Configuration.ConfigurationManager.AppSettings["AUTOREPORTTEMPLATESPATH"];
            appDflts.minibarlogo = System.Configuration.ConfigurationManager.AppSettings["MINIBARLOGO"];
            appDflts.EMAILLOGPATH = System.Configuration.ConfigurationManager.AppSettings["EMAILLOGPATH"];
            appDflts.RMBRINVLOGPATH = System.Configuration.ConfigurationManager.AppSettings["RMBRINVLOGPATH"];
            return appDflts;
        }

        /// <summary>
        /// Get total allowed listenerCount from AppConfig file
        /// </summary>
        /// <returns></returns>
        public static int getListenerThreadCount()
        {
            return Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LISTENERTHREADCOUNT"]);
        }

        /// <summary>
        /// SMR - 08/20/2022 -- Builld and pass the gipN and PluginList addresses for getStatus commands
        /// </summary>
        /// <returns></returns>
        public static List<ShelfInfo> getPluginDetailsList(string barTyp)
        {
            List<ShelfInfo> lstBarInfo = new List<ShelfInfo>
                {
                    new ShelfInfo{gipNumber = 1, gipAddress = 1},//DirectComm
                    new ShelfInfo{gipNumber = 1, gipAddress = 2},//Datastore
                    new ShelfInfo{gipNumber = 1, gipAddress = 3},//Config
                    new ShelfInfo{gipNumber = 1, gipAddress = 4},//Global
                    new ShelfInfo{gipNumber = 1, gipAddress = 5},//Power 
                    new ShelfInfo{gipNumber = 1, gipAddress = 6},//Refill 
                    new ShelfInfo{gipNumber = 1, gipAddress = 7},//Safe
                    new ShelfInfo{gipNumber = 2, gipAddress = 1},//Cold cube bottom
                    new ShelfInfo{gipNumber = 2, gipAddress = 2},//Cold cube top
                    new ShelfInfo{gipNumber = 3, gipAddress = 1},//Door bottom(low)
                    new ShelfInfo{gipNumber = 3, gipAddress = 2},//Door top
                };

            if (barTyp == "Coax" || barTyp == "Ethernet")
            {
                lstBarInfo.Add(new ShelfInfo { gipNumber = 4, gipAddress = 1 });//Ambient
                lstBarInfo.Add(new ShelfInfo { gipNumber = 7, gipAddress = 3 });//Door Plugin
                lstBarInfo.Add(new ShelfInfo { gipNumber = 7, gipAddress = 2 });//Bluetoothcommplugin
                lstBarInfo.Add(new ShelfInfo { gipNumber = 7, gipAddress = 1 });//xportCommPlugin
            }
            if (barTyp == "Wi-Fi")
            {
                lstBarInfo.Add(new ShelfInfo { gipNumber = 6, gipAddress = 1 });//Wifi comm port
                lstBarInfo.Add(new ShelfInfo { gipNumber = 7, gipAddress = 1 });//Bluetoothcommplugin
                lstBarInfo.Add(new ShelfInfo { gipNumber = 7, gipAddress = 2 });//Door Plugin
            }

            return lstBarInfo;
        }

        /// <summary>
        /// SMR - 08/20/2022 --  convert the whole UDP packet into object format and bind to datagrid col
        /// </summary>
        /// <param name="udpPckt"></param>
        /// <returns></returns>
        //public static string getCommandObject(Mesg udpObj, string bytesStr)
        //{
        //    string objStr = string.Empty;
        //    StringBuilder sbrdl = new StringBuilder();
        //    //Mesg res = SmallCmd<SmallReply>.decodeMesg(udpPckt, 0);

        //    sbrdl.Append("-Start-\r\n");
        //    sbrdl.Append("Data Packet : " + BitConverter.ToString((byte[])(Array)BarFraming.frame(((IPCommCmd)udpObj).encode())).Replace("-", " ") + "\r\n");
        //    //sbrdl.Append("Bytes : " + bytesStr + "\r\n");
        //    if (udpObj != null)
        //    {
        //        sbrdl.Append("Type: " + udpObj.GetType() + "\r\n");
        //        sbrdl.Append("SeqN: " + udpObj.getSeqN() + "\r\n");
        //        sbrdl.Append("Result: " + udpObj.getResult() + "\r\n");
        //        sbrdl.Append("Data: " + ((Delegate)udpObj.decodeResult).Target.ToString() + "\r\n");
        //        sbrdl.Append("Date & Time: " + DateTime.Now.ToString() + "\r\n");
        //    }
        //    else
        //    {
        //        sbrdl.Append("Res is null");
        //    }
        //    sbrdl.Append("-End-");

        //    objStr = sbrdl.ToString();
        //    WriteToFileAsync(sbrdl.ToString(), UDPPath + ((IPCommCmd)udpObj).BarID + ".txt");
        //    return objStr;
        //}

        /// <summary>
        /// SMR - 08/20/2022 -- Allocate gipNumber and gipaddress based on bar type
        /// </summary>
        public static void SelectGipInfo(string commndType, string barType, out int gipN, out int pluginaddrs)
        {
            int GipN = 0, PluggIn = 0;
            switch (commndType)
            {
                case "CommTest":
                case "ClearResetFlag":
                case "AcknwDataStore":
                    GipN = 1;
                    PluggIn = 2;
                    break;
                case "Reset":
                case "Release":
                    GipN = 1;
                    PluggIn = 4;
                    break;
                case "GetModelName":
                case "GetPluginAddress":
                case "SaveSettableParam":
                    GipN = 1;
                    PluggIn = 3;
                    break;
                case "SetLightLevels":
                    if (barType == "Coax" || barType == "Ethernet")
                    {
                        GipN = 7;
                        PluggIn = 3;
                    }
                    else if (barType == "Wi-Fi")
                    {
                        GipN = 7;
                        PluggIn = 2;
                    }
                    break;
                default:
                    break;
            }

            gipN = GipN;
            pluginaddrs = PluggIn;

        }

        /// <summary>
        /// convert the whole UDP packet into object format
        /// save the converted data into db
        /// </summary>
        /// <param name="udpPckt"></param>
        /// <returns></returns>
        public static string getCommandObject(sbyte[] udpPckt, string cmdTyp, string barID, IPEndPoint endPoint, int cmdSts)
        {
            string objStr = string.Empty;
            StringBuilder sbrdl = new StringBuilder();
            Mesg res;
            (IPCommCmd?, ZigbeeFragmentWrapper?, EventsFromBarCmd?) res3 = new();
            if ((udpPckt[0] & MesgTypes.REPLY_INDICATION_MASK) != 0)
            {
                res = SmallReply.decodeMesg(udpPckt, 0);
            }
            else
            {
                res3 = SmallCmd<SmallReply>.decodeMesg(udpPckt, 0);
                res = res3.Item1;
            }

            string strhex = BitConverter.ToString((byte[])(Array)udpPckt).Replace("-", " ");
            sbrdl.Append("- Start - \r\n");
            sbrdl.Append("Bytes : " + strhex + "\r\n");

            if (res != null)
            {
                sbrdl.Append("Decoded Message: " + ((Delegate)res.decodeResult).Target.ToString() + "\r\n");
                sbrdl.Append("Type: " + res.GetType() + "\r\n");
                sbrdl.Append("SeqN: " + res.getSeqN() + "\r\n");
                sbrdl.Append("Result: " + res.getResult() + "\r\n");
                sbrdl.Append("Data: " + res.getData() + "\r\n");


                //Save the out commands to DB
                //th = new Thread(thread => SaveCommandToDb(cmdTyp, strhex, ((System.Delegate)res.decodeResult).Target.ToString(), res.getSeqN(), Convert.ToInt32(barID), endPoint.Address.ToString(), cmdSts));
                //th.Start();
            }
            else
            {
                sbrdl.Append("Res is null");
            }
            sbrdl.Append("DAte & Time: " + DateTime.Now.ToString() + "\r\n");
            sbrdl.Append(" - End - ");

            objStr = sbrdl.ToString();
            WriteToFileAsync(sbrdl.ToString(), UDPPath + barID + ".txt");
            //WriteToFile(DateTime.Now.ToLocalTime() + ": Packet has been logged in file - getCommandObject", TracePath);
            Constants.CmdLogger.Debug(": Packet has been logged in file - getCommandObject");
            return objStr;
        }

        /// <summary>
        /// Save the command log into DB
        /// </summary>
        /// <param name="cmdtype"></param>
        /// <param name="cmdTxt"></param>
        /// <param name="commObj"></param>
        /// <param name="SeqNumb"></param>
        //public static void SaveCommandToDb(string cmdtype, string cmdTxt, string commObj, int SeqNumb, int BarID, string IPAddrs, int cmdSts)
        //{
        //    string commadType = "";
        //    if (cmdtype == "server reply")
        //    {
        //        commadType = "Reply sent to bar";
        //    }
        //    else if (cmdtype == "command")
        //    {
        //        commadType = "Command received from bar";
        //    }
        //    else if (cmdtype == "reply")
        //    {
        //        commadType = "Reply received from bar";
        //    }
        //    else
        //    {
        //        commadType = "Command sent to bar";
        //    }

        //    Room_new rmObj = RoomPrcsMdl.GetParentRoom(BarID.ToString());

        //    /* DB Save call for all commands -- Start */
        //    brCmOps = new(getConfig());
        //    BarCommandInProcess_SS cmdstb = new BarCommandInProcess_SS
        //    {
        //        //BCS_Requstor = cmdtype == "Server Reply" ? "BS" : "Bar",
        //        BCS_Requstor = commadType,
        //        BCS_CmdType = cmdtype,
        //        BCS_SeqN = SeqNumb,
        //        BCS_CmdObj = commObj,
        //        BCS_CmdStr = cmdTxt,
        //        BCS_CrntStmp = DateTime.Now,
        //        BCS_BarID = BarID,
        //        BCS_IPAddrs = IPAddrs,
        //        BCS_CmdSts = (byte)cmdSts,
        //        BCS_RoomId = (rmObj != null ? (rmObj.RoomNumber != "" ? rmObj.RoomNumber : "0") : "0")
        //    };
        //    //brCmOps.SaveAllBarCommands(cmdstb);
        //    Device.LstCmdObj.Add(cmdstb);
        //    /* DB Save call for all commands -- End */
        //    // WriteToFile(DateTime.Now.ToLocalTime() + ": Packet has been Saved in DB", TracePath);
        //    Constants.CmdLogger.Debug(": Packet has been Saved in DB");
        //}

        /* Code to be moved to common utils - RD 09/07/2022 */
        /// <summary>
        /// Write the log into specific file 
        /// </summary>
        /// <param name="fileContent"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        /*public static string WriteToFile(string fileContent, string path)
        {
            string message = "";

            try
            {
                if (!File.Exists(path))
                {
                    FileStream fs1 = File.Create(path);
                    fs1.Close();
                }
                using (StreamWriter fs = new StreamWriter(path, true))
                {
                    fs.WriteLine("------------------------------------------------");
                    fs.WriteLine(fileContent);
                }
            }
            catch (Exception ex)
            {
                //message = ex.InnerException.ToString();
                return ex.ToString();
            }
            return message;
        }*/


        /// <summary>
        /// GP - 7/26/2023 - Write the log into specific file Creates a new file when size reaches 500 mb 
        /// or date of creation is not same as datetime now adds to zips file. Creates new only everyday.    
        /// </summary>
        /// <param name="fileContent"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static async Task<string> WriteToFileAsync(string fileContent, string path)
        {
            string[] pi;
            string path_;
            string filename;
            DateTime datetime_file;
            string[] Zip_file_entry;
            int Zip_file_Count;
            string Zip_filename;

            string message = "";
            int FileDeadSize;
            try
            {
                FileDeadSize = 500;
                pi = path.Split('.')[0].Split('\\');
                path_ = path.Split('.')[0];
                filename = pi[pi.Length - 1];

                if (!Directory.Exists(path[0..(path.LastIndexOf("\\"))]))
                {
                    Directory.CreateDirectory(path[0..(path.LastIndexOf("\\"))]);
                }
                if (!File.Exists(path))
                {
                    FileStream fs1 = File.Create(path);
                    fs1.Close();
                }
                else
                {
                    FileInfo fileInfo_txt = new FileInfo(path);



                    if (fileInfo_txt.CreationTime.Date != DateTime.Now.Date)
                    {
                        datetime_file = fileInfo_txt.CreationTime.Date;
                    }
                    else
                    {
                        datetime_file = DateTime.Now;
                    }
                    //if (fileInfo_txt.Length > 500 * Math.Pow(1024, 2) || fileInfo_txt.CreationTime.Date != DateTime.Now.Date)
                    if (fileInfo_txt.Length > FileDeadSize * Math.Pow(1024, 2) || fileInfo_txt.CreationTime.Date != DateTime.Now.Date)
                    {
                        string fileInfo_zip_path = path_ + $"{datetime_file.Month}-{datetime_file.Day}-{datetime_file.Year}.zip";
                        if (!File.Exists(fileInfo_zip_path))
                        {
                            using (FileStream zipFile = File.Open(fileInfo_zip_path, FileMode.CreateNew))
                            {
                                using (var archive = new ZipArchive(zipFile, ZipArchiveMode.Update))
                                {
                                    Zip_filename = filename + $"{datetime_file.Month}-{datetime_file.Day}-{datetime_file.Year}_1.txt";
                                    archive.CreateEntryFromFile(path, Path.GetFileName(Zip_filename));
                                }
                            }
                        }
                        else
                        {
                            using (FileStream zipFile = File.Open(fileInfo_zip_path, FileMode.Open))
                            {
                                using (var archive = new ZipArchive(zipFile, ZipArchiveMode.Update))
                                {

                                    Zip_file_Count = 0;
                                    if (archive.Entries.Count > 0)
                                    {
                                        Zip_file_entry = archive.Entries.Last().Name.Split('.')[0].Split('_');
                                        Zip_file_Count = Convert.ToInt32(Zip_file_entry[Zip_file_entry.Length - 1]);
                                    }

                                    Zip_filename = filename + $"{datetime_file.Month}-{datetime_file.Day}-{datetime_file.Year}_{Zip_file_Count + 1}.txt";

                                    archive.CreateEntryFromFile(path, Path.GetFileName(Zip_filename));
                                }
                            }
                        }


                        File.Delete(path);
                        FileStream fs1 = File.Create(path);
                        fs1.Close();
                        File.SetCreationTime(path, DateTime.Now);

                    }
                }
                StreamWriter fs = new StreamWriter(path, true);
                await using (fs.ConfigureAwait(false))
                {
                    fs.WriteLine("------------------------------------------------");
                    fs.WriteLine(fileContent);
                }

            }
            catch (Exception ex)
            {
                //message = ex.InnerException.ToString();
                return ex.ToString();
            }
            return message;
        }


        /* RD 12/20/2022
         * Breaks down string into multiple chunks based on chunksize*/
        public static IEnumerable<string> Split(string str, int chunkSize)
        {
            return Enumerable.Range(0, str.Length / chunkSize)
                .Select(i => str.Substring(i * chunkSize, chunkSize));
        }

        /**
         * String  left/right justified in field of size 'width' using filler 'fill' truncated
         * from left if the string is longer then the allowed width
         * @return string str, left/right justified in field of size 'width'
         * using filler 'fill'.
         */
        private static string justify(bool left, string str, int width, char fill)
        {
            string result;

            if (str.Length < width)
            {
                if (left)
                {
                    result = str + replicate(fill.ToString(), width - str.Length);
                }
                else
                {
                    result = replicate(fill.ToString(), width - str.Length) + str;
                }
            }
            else if (str.Length == width)
            {
                result = str;
            }
            else //if(str.length() > width)
            {
                if (left)
                {
                    result = str.Substring(0, width);
                }
                else
                {
                    result = str.Substring(str.Length - width);
                }
            }
            return result;
        }

        /**
        * @param str the String to replicate.
        * @param nTimes the number of times to replicate str
        * @return the String consisting of nTimes replications of str.
        */
        public static string replicate(string str, int nTimes)
        {
            StringBuilder sb = new StringBuilder(nTimes * str.Length);
            for (int i = 0; i < nTimes; i++)
            {
                sb.Append(str);
            }
            return sb.ToString();
        }

        /**
       * @return string representation of val, right justified in field of size 'width'
       * using filler 'fill'.
       */
        public static string right(string str, int width, char fill)
        {
            return justify(false, str, width, fill);
        }

        /**
       * @return str, left justified in field of size 'width'
       * using filler 'fill'.
       */
        public static string left(string str, int width, char fill)
        {
            return justify(true, str, width, fill);
        }

        /// <summary>
        /// Convert IPCommand to string format
        /// </summary>
        /// <param name="ipCmd"></param>
        /// <returns></returns>
        public static string GetStringHexFormatFrmIPCmdObj(IPCommCmd ipCmd)
        {
            return BitConverter.ToString((byte[])(Array)ipCmd.encode()).Replace("-", " ");
        }

        /// <summary>
        /// Convert a byte[] to string format
        /// </summary>
        /// <param name="inputBytes"></param>
        /// <returns></returns>
        public static string GetStringHexFormatFromByteArry(byte[] inputBytes)
        {
            return BitConverter.ToString(inputBytes).Replace("-", " ");
        }

        /// <summary>
        /// Fetch the UI command Token
        /// </summary>
        /// <returns></returns>
        public static string? GetCommandToken()
        {
            return CommandToken;
        }

        /// <summary>
        /// Set the UI Command Token into Global variable 
        /// </summary>
        /// <param name="pCmdTkn"></param>
        public static void SetCommandToken(string pCmdTkn)
        {
            CommandToken = pCmdTkn;
        }

        /// <summary>
        /// KRTK - 11/27/2023 - Generates content from XML file
        /// </summary>
        /// <returns>List<string></returns>
        public static List<string> getContentFromXml(XmlDocument doc, string root, string child)
        {
            List<string> result = new();
            XmlNode node = doc.SelectSingleNode($"/{root}/{child}");

            if (node != null)
            {
                XmlNodeList nodeList = node.ChildNodes;
                foreach (XmlNode i in nodeList)
                {
                    result.Add(i.InnerXml ?? "-1");
                }
            }
            else
            {
                result.Add("-1");
                result.Add("Node not found");
            }
            return result;
        }

        /**
	     * Check entered values to a list of accepted values for the gainAmp parameters
	     * order of array matters.
	     * @param parseDouble
	     * @return
	     */
        public static int checkValue(decimal parseDouble)
        {
            double data = Convert.ToDouble(parseDouble);
            List<double> ALLOWED_VALUES = new List<double>
                {
                    Constants.AVI0,
                    Constants.AVI1,
                    Constants.AVI2,
                    Constants.AVI3,
                    Constants.AVI4,
                    Constants.AVI5,
                    Constants.AVI6,
                    Constants.AVI7,
                    Constants.AVI8,
                    Constants.AVI9,
                    Constants.AVI10,
                    Constants.AVI11,
                    Constants.AVI12,
                    Constants.AVI13,
                    Constants.AVI14,
                    Constants.AVI15
                };

            if (ALLOWED_VALUES.Contains(data))
            {
                Constants.CmdLogger.Info("[checkValue : UDPFormatter] Double Set: " + data + " Int value Returned: " + ALLOWED_VALUES.IndexOf(data));
                return ALLOWED_VALUES.IndexOf(data);
            }
            else
            {
                Constants.CmdLogger.Debug("[checkValue : UDPFormatter] - Unable to find value; returning: " + 1);
                return 1; // return 1.000 as the default
            }
        }

        /**
	     * Check entered values to a list of accepted values for the Threshold parameters
	     * order of array matters.
	     * @param parseDouble
	     * @return
	     */
        public static byte getThreshold(string threshold)
        {
            double data = Convert.ToDouble(threshold);
            List<double> ALLOWED_VALUES = new List<double>
                {
                    Constants.MPMI0Double,
                    Constants.MPMI1Double,
                    Constants.MPMI2Double,
                    Constants.MPMI3Double,
                    Constants.MPMI4Double,
                    Constants.MPMI5Double,
                    Constants.MPMI6Double,
                    Constants.MPMI7Double,
                    Constants.MPMI8Double,
                    Constants.MPMI9Double,
                    Constants.MPMI10Double,
                    Constants.MPMI11Double,
                    Constants.MPMI12Double,
                    Constants.MPMI13Double,
                    Constants.MPMI14Double,
                    Constants.MPMI15Double
                };

            if (ALLOWED_VALUES.Contains(data))
            {
                Constants.CmdLogger.Info("[checkValue : UDPFormatter] Double Set: " + data + " Int value Returned: " + ALLOWED_VALUES.IndexOf(data));
                return (byte)ALLOWED_VALUES.IndexOf(data);
            }
            else
            {
                Constants.CmdLogger.Debug("[checkValue : UDPFormatter] - Unable to find value; returning: " + 1);
                return (byte)1; // return 1.000 as the default
            }
        }

        /// <summary>
        /// convert sensitivity data to int picked from barmodel
        /// </summary>
        /// <param name="bits"></param>
        /// <returns></returns>
        public static int getBitConversion(string bits)
        {
            int mid = bits.Length / 2; //Get the half size of the bit string, half should be 8 bits
            String[] splitString = { bits.Substring(0, mid), bits.Substring(mid) };
            String fByte = splitString[0];
            String sByte = splitString[1];
            byte firstByte = Convert.ToByte(fByte, 2);
            byte secondByte = Convert.ToByte(sByte, 2);
            int returnBytes = ((firstByte & 0xFF) << 8 | secondByte & 0xFF);
            return returnBytes;
        }

        public static void Split<T>(T[] array, int index, out T[] first, out T[] second)
        {
            first = array.Take(index).ToArray();
            second = array.Skip(index).ToArray();
        }
    }
    #endregion
}
