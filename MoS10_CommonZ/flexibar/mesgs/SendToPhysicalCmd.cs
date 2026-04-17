// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>
    /// This represents a message of type SEND_TO_PHYSICAL, from bar comm module to bar.    
    /// </summary>
    public class SendToPhysicalCmd : HostToBarCmd<HostToBarReply> //
    {
        public SendToPhysicalCmd() : base(MesgTypes.SEND_TO_PHYSICAL)
        {
        }

        public SendToPhysicalCmd(int gipN, int address, MesgEncoder mesg) : base(MesgTypes.SEND_TO_PHYSICAL)
        {
            myGipN = gipN;
            myPluginAddress = address;
            myData = mesg;
        }

        public SendToPhysicalCmd(int barAddress, int gipN, int address, MesgEncoder mesg) : base(MesgTypes.SEND_TO_PHYSICAL, barAddress)
        {
            myGipN = gipN;
            myPluginAddress = address;
            myData = mesg;
        }

        private int myGipN;
        private int myPluginAddress;
        private new const int DATA_SIZE = 2;

        public int getGipN()
        {
            return (int)myGipN;
        }

        public int getPiAddress()
        {
            return (int)myPluginAddress;
        }

        public override sbyte[] encode()
        {
            sbyte[] data = (myData == null ? new sbyte[0] : ((MesgEncoder)myData).encode());
            sbyte[] res = new sbyte[DATA_SIZE + (data == null ? 0 : data.Length)];

            res[0] = (sbyte)myGipN;
            res[1] = (sbyte)myPluginAddress;

            if (data != null && data.Length > 0)
            {
                Array.Copy(data, 0, res, DATA_SIZE, data.Length);
            }

            return base.encode(res);
        }

        /// <summary>
        /// Attempt to decode the given message to a BSToBarCommCmd. </summary>
        /// <param name="buffer"> the array of sbytes containing the message. </param>
        /// <param name="offset"> the index where the message starts. </param> </returns>
        /// <returns> the result of the decoding (<seealso cref= mesg.MesgResults). </seealso>
        /// <exception cref="UndecodableFlexibarMesgException">  </exception>
        
        //ORIGINAL LINE: public int decode(sbyte[] buffer, int offset) throws UndecodableFlexibarMesgException
        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                // The message must include gipN,pluginAddr followed by a SmallCmd.
                if (myDataOffset + DATA_SIZE <= buffer.Length)
                {
                    myGipN = buffer[myDataOffset++];
                    myPluginAddress = buffer[myDataOffset++];

                    if (myDataOffset < buffer.Length)
                    {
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
                            // Kokila -10/06/2025  - commented to accommodate NG messages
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
                        //throw new MesgTooSmallException();
                    }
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
            return MesgTypes.mesgTypeName(getType()) + "[" + "barAddress=" + base.BarAddress + " gipN=" + myGipN + " pluginAddress=" + myPluginAddress + (myData == null ? "" : (" " + myData.ToString())) + "]";
        }

        public override string traceString()
        {
            return MesgTypes.mesgTypeName(getType()) + "[" + "barAddress=" + base.BarAddress + " gipN=" + myGipN + " pluginAddress=" + myPluginAddress + Mesg.traceString(myData) + "]";
        }
    } // end class SendToPhysicalCmd


}