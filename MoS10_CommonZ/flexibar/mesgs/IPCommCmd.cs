using System;
using System.ComponentModel.Design;
using System.Text;


namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
    /// <summary>
    /// Command between host and IP-based plugin (either direction).
    /// </summary>
    public class IPCommCmd : SmallCmd<SmallReply>
    {
        public IPCommCmd() : base(MesgTypes.IP_COMM_MESG)
        {
        }

        public IPCommCmd(string barID, MesgEncoder mesg) : this()
        {
            myBarID = barID;
            myData = mesg;
        }

        public IPCommCmd(bool directConn, bool miscon, int result, int size, string barID, int seqN, SmallCmd<SmallReply> cmd) : this()
        {
            myMisconfigured = miscon;
            myDirectConnected = directConn;
            myResult = result;
            mySize = size;
            myBarID = barID;
            mySeqN = seqN;
            myData = cmd;
        }

        private static readonly int DATA_SIZE = Limits.BAR_ID_SIZE + Limits.IP_SEQN_SIZE;
        private string myBarID;
        protected internal bool myMisconfigured;
        protected internal bool myDirectConnected;

        public virtual string BarID
        {
            get
            {
                return myBarID;
            }
            set
            {
                myBarID = value;
            }
        }


        public virtual bool Misconfigured
        {
            get
            {
                return myMisconfigured;
            }
            set
            {
                myMisconfigured = value;
            }
        }


        public virtual bool DirectConnected
        {
            get
            {
                return myDirectConnected;
            }
        }

        public override sbyte[] encode()
        {
            return encode(myData != null ? ((MesgEncoder)myData).encode() : new sbyte[0]);
        }

        public override sbyte[] encode(sbyte[] tail)
        {
            sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
            int offset = 0;
            sbyte[] id = (string.ReferenceEquals(myBarID, null) ? new sbyte[0] : myBarID.GetBytes());
            int i = 0;
            while (i < Math.Min(id.Length, Limits.BAR_ID_SIZE))
            {
                res[offset++] = id[i++];
            }
            while (i < Limits.BAR_ID_SIZE)
            {
                res[offset++] = (sbyte)0;
                i++;
            }
            Utils.intToLittleEndian(mySeqN, res, offset, Limits.IP_SEQN_SIZE);

            if (tail != null)
            {
                Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
            }

            res = base.encode(res);
            res[1] = (sbyte)(res[1] | (myMisconfigured ? MesgResults.MISCONFIGURED_MASK : 0) | (myDirectConnected ? MesgResults.DIRECT_CONNECTED_MASK : 0));

            return res;
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                myMisconfigured = ((buffer[offset + 1] & MesgResults.MISCONFIGURED_MASK) != 0);
                myDirectConnected = ((buffer[offset + 1] & MesgResults.DIRECT_CONNECTED_MASK) != 0);

                if (myDataOffset + DATA_SIZE <= buffer.Length)
                {
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < Limits.BAR_ID_SIZE; i++)
                    {
                        if (buffer[myDataOffset + i] == (sbyte)0)
                        {
                            break;
                        }
                        else
                        {
                            sb.Append((char)buffer[myDataOffset + i]);
                        }
                    }
                    myBarID = sb.ToString();
                    myDataOffset += Limits.BAR_ID_SIZE;

                    mySeqN = Utils.littleEndianToInt(buffer, myDataOffset, Limits.IP_SEQN_SIZE);
                    myDataOffset += Limits.IP_SEQN_SIZE;


                    //myData = SmallCmd<SmallReply>.decodeMesg(buffer, myDataOffset);

                    switch (SmallCmd<SmallReply>.GetMsgTyp(buffer, myDataOffset))
                    {

                        case MesgTypes.ACKNOWLEDGE_EVENTS:
                            AcknowledgeEventsCmd obj2 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj2, buffer, myDataOffset);
                            break;
                        case MesgTypes.BLUETOOTH_TEST:
                            BluetoothTestCmd obj3 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj3, buffer, myDataOffset);
                            break;
                        case MesgTypes.CLEAR_LOCK_FAULT:
                            ClearLockFaultCmd obj4 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj4, buffer, myDataOffset);
                            break;
                        case MesgTypes.CLEAR_RESET_FLAG:
                            ClearResetFlagCmd obj5 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj5, buffer, myDataOffset);
                            break;
                        case MesgTypes.CLEAR_HOST_COMM_STATS:
                            ClearHostCommStatsCmd obj6 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj6, buffer, myDataOffset);
                            break;
                        case MesgTypes.CLEAR_STATS:
                            ClearStatsCmd obj7 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj7, buffer, myDataOffset);
                            break;
                        case MesgTypes.COLD_RESET:
                            ColdResetCmd obj8 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj8, buffer, myDataOffset);
                            break;
                        // Kokila - 09/22/2025 - commented to accommodate NG messages
                        //case MesgTypes.DIRECT_CONNECTED_STATUS:
                        //    DirectConnectedStatusCmd obj9 = new();
                        //    myData = SmallCmd<SmallReply>.decodeMessage(obj9, buffer, myDataOffset);
                        //    break;
                        case MesgTypes.GET_BANKED_RAM_DATA:
                            GetBankedRamDataCmd obj10 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj10, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_BAR_TIME:
                            GetBarTimeCmd obj11 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj11, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_CONFIG_INFO:
                            GetConfigInfoCmd obj12 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj12, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_EVENTS:
                            GetEventsCmd obj13 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj13, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_FIRST_EVENT:
                            GetFirstEventCmd obj14 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj14, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_FIXED_PARAMS:
                            GetFixedParamsCmd obj15 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj15, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_FLASH:
                            GetFlashCmd obj16 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj16, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_HOST_COMM_STATS:
                            GetHostCommStatsCmd obj17 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj17, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_LOGICAL_CONFIG:
                            GetLogicalConfigCmd obj18 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj18, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_MODEL_NAME:
                            GetModelNameCmd obj19 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj19, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_MODULE_DATE:
                            GetModuleDateCmd obj20 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj20, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_NEXT_EVENT:
                            GetNextEventCmd obj21 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj21, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_PARAMS:
                            GetParamsCmd obj22 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj22, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_PHYSICAL_CONFIG:
                            GetPhysicalConfigCmd obj23 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj23, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_PLUGIN_ADDRESSES:
                            GetPluginAddressesCmd obj24 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj24, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_SETTABLE_PARAMS:
                            GetSettableParamsCmd obj25 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj25, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_DATA:
                            GetStaticRamDataCmd obj26 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj26, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_INFO:
                            GetStaticRamInfoCmd obj27 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj27, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_STATUS:
                            GetStatusCmd obj28 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj28, buffer, myDataOffset);
                            break;
                        case MesgTypes.GET_WIFI_PARAMS:
                            GetWiFiParamsCmd obj29 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj29, buffer, myDataOffset);
                            break;
                        case MesgTypes.HELLO:
                            HelloCmd obj30 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj30, buffer, myDataOffset);
                            break;
                        case MesgTypes.HOST_COMM_STATUS:
                            HostCommStats obj31 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj31, buffer, myDataOffset);
                            break;
                        case MesgTypes.INIT_LOGICAL_CONFIG:
                            InitLogicalConfigCmd obj32 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj32, buffer, myDataOffset);
                            break;
                        case MesgTypes.MISCONFIGURED_STATUS:
                            MisconfiguredStatusCmd obj33 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj33, buffer, myDataOffset);
                            break;
                        //case MesgTypes.PLAP_CLEAR_STATS:
                        //	((MesgDecoder)(res = new PlapClearStatsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_FIND:
                        //	((MesgDecoder)(res = new PlapFindCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_PARAMS:
                        //	((MesgDecoder)(res = new PlapGetParamsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_BAR_TABLE:
                        //	((MesgDecoder)(res = new PlapGetBarTableCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_STATUS:
                        //	((MesgDecoder)(res = new PlapGetStatusCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapGetTraceMaskCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_CONFIRM:
                        //	((MesgDecoder)(res = new PlapResetConfirmCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_REQUEST:
                        //	((MesgDecoder)(res = new PlapResetRequestCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SAVE_PARAMS:
                        //	((MesgDecoder)(res = new PlapSaveParamsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_PARAMS:
                        //	((MesgDecoder)(res = new PlapSetParamsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapSetTraceMaskCmd())).decode(buffer, offset);
                        //	break;
                        case MesgTypes.POWER_STATUS:
                            PowerStatusCmd obj34 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj34, buffer, myDataOffset);
                            break;
                        case MesgTypes.PUT_BAR_EVENT:
                            PutBarEventCmd obj35 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj35, buffer, myDataOffset);
                            break;
                        case MesgTypes.PUT_EXTERNAL_EVENT:
                            PutExternalEventCmd obj36 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj36, buffer, myDataOffset);
                            break;
                        case MesgTypes.RECORD_CREATE:
                            RecordCreateCmd obj37 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj37, buffer, myDataOffset);
                            break;
                        case MesgTypes.RECORD_FIND:
                            RecordFindCmd obj38 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj38, buffer, myDataOffset);
                            break;
                        case MesgTypes.RECORD_READ:
                            RecordReadCmd obj39 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj39, buffer, myDataOffset);
                            break;
                        case MesgTypes.RECORD_SWAP:
                            RecordSwapCmd obj40 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj40, buffer, myDataOffset);
                            break;
                        case MesgTypes.RECORD_WRITE:
                            RecordWriteCmd obj41 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj41, buffer, myDataOffset);
                            break;
                        case MesgTypes.REFILL_LED:
                            RefillLedCmd obj42 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj42, buffer, myDataOffset);
                            break;
                        case MesgTypes.REFILLING_STATUS:
                            RefillingStatusCmd obj43 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj43, buffer, myDataOffset);
                            break;
                        case MesgTypes.REGISTER_BAR:
                            RegisterBarCmd obj44 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj44, buffer, myDataOffset);
                            break;
                        case MesgTypes.RESET:
                            ResetCmd obj45 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj45, buffer, myDataOffset);
                            break;
                        case MesgTypes.REWIND_EVENT_SPOOLER:
                            RewindEventSpoolerCmd obj46 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj46, buffer, myDataOffset);
                            break;
                        case MesgTypes.SAVE_CONFIG:
                            SaveConfigCmd obj47 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj47, buffer, myDataOffset);
                            break;
                        case MesgTypes.SAVE_SETTABLE_PARAMS:
                            SaveSettableParamsCmd obj48 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj48, buffer, myDataOffset);
                            break;
                        case MesgTypes.SEND_BROADCAST:
                            SendBroadcastCmd obj49 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj49, buffer, myDataOffset);
                            break;
                        case MesgTypes.SEND_TO_PHYSICAL:
                            SendToPhysicalCmd obj50 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj50, buffer, myDataOffset);
                            break;
                        //case MesgTypes.SET_BLUETOOTH_ADDRESS:
                        //    SetBluetoothAddressCmd obj51 = new();
                        //    myData = SmallCmd<SmallReply>.decodeMessage(obj51, buffer, myDataOffset);
                        //    break;
                        case MesgTypes.SET_GIP_POWER:
                            SetGipPowerCmd obj52 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj52, buffer, myDataOffset);
                            break;
                        case MesgTypes.SET_LIGHT_LEVELS:
                            SetLightLevelsCmd obj53 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj53, buffer, myDataOffset);
                            break;
                        case MesgTypes.SET_LOCK_INTENTION:
                            SetLockIntentionCmd obj54 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj54, buffer, myDataOffset);
                            break;
                        case MesgTypes.SET_LOGICAL_CONFIG:
                            SetLogicalConfigCmd obj55 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj55, buffer, myDataOffset);
                            break;
                        case MesgTypes.SET_PARAMS:
                            SetParamsCmd obj56 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj56, buffer, myDataOffset);
                            break;
                        case MesgTypes.SET_VEND_TIME:
                            SetVendTimeCmd obj61 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj61, buffer, myDataOffset);
                            break;
                        case MesgTypes.SET_WIFI_PARAMS:
                            SetWiFiParamsCmd obj57 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj57, buffer, myDataOffset);
                            break;
                        case MesgTypes.VIRTUAL_REFILLING:
                            VirtualRefillingCmd obj58 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj58, buffer, myDataOffset);
                            break;
                        case MesgTypes.WARM_RESET:
                            WarmResetCmd obj59 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj59, buffer, myDataOffset);
                            break;
                        case MesgTypes.ZIGBEE_FRAGMENT_WRAPPER:
                            ZigbeeFragmentWrapper obj60 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj60, buffer, myDataOffset);
                            break;
                        case MesgTypes.EVENTS_FROM_BAR:
                            EventsFromBarCmd obj62 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj62, buffer, myDataOffset);
                            break;
                        // Kokila - 10/06/2025 -  added as per NG bar requirements
                        case MesgTypes.SET_BAR_TIME:
                            SetBarTimeCmd obj63 = new();
                            myData = SmallCmd<SmallReply>.decodeMessage(obj63, buffer, myDataOffset);
                            break;
                            //default:
                            //    myData = SmallCmd<SmallReply>.decodeMesg(buffer, myDataOffset);
                            //    break;

                    }

                }
                else
                {
                    //				res = myResult = MesgResults.MESG_TOO_SMALL;
                    //throw new UndecodableFlexibarMesgException();
                }
            }

            return res;
        }

        public override string ToString()
        {
            return base.ToString() + " barID=" + myBarID + " misconfigured=" + myMisconfigured + " directConnected" + myDirectConnected + " data=" + (myData == null ? "null" : myData.ToString());
        }

        public override bool isSame(Mesg other)
        {
            return base.isSame(other) && myMisconfigured == ((IPCommCmd)other).Misconfigured && myDirectConnected == ((IPCommCmd)other).DirectConnected && myBarID.Equals(((IPCommCmd)other).BarID) && mySeqN == ((IPCommCmd)other).getSeqN() && (myData == null ? true : ((SmallCmd<SmallReply>)myData).isSame((Mesg)other.getData()));
        }
    } // end class IPCommCmd


}