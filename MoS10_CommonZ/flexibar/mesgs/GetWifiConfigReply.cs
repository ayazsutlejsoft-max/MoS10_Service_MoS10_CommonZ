using FlexiBarStub4.flexibar.bartools.util;

namespace FlexiBarStub4.flexibar.mesgs
{
    public class GetWifiConfigReply : SmallReply
    {
        public GetWifiConfigReply() : base(MesgTypes.GET_WIFI_CONFIG)
        {
        }

        protected internal int myType;
        protected internal bool myAutofail;
        protected internal bool myMisconfigured;
        protected internal bool myDirectConnected;
        protected internal string myConfigData = "";

        public const int SSID = 1;
        public const int PASSPHRASE = 2;
        public const int REGION = 3;

        public const int SSID_FAIL = 11;
        public const int PASSPHRASE_FAIL = 12;
        public const int REGION_FAIL = 13;

        private static IntToStringMap toStringMap = new IntToStringMap();

        static GetWifiConfigReply()
        {
            toStringMap.add(SSID, "SSID");
            toStringMap.add(PASSPHRASE, "PASSPHRASE");
            toStringMap.add(REGION, "REGION");

            toStringMap.add(SSID_FAIL, "SSID_FAIL");
            toStringMap.add(PASSPHRASE_FAIL, "PASSPHRASE_FAIL");
            toStringMap.add(REGION_FAIL, "REGION_FAIL");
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
            set
            {
                myDirectConnected = value;
            }
        }

        public virtual int Type
        {
            get
            {
                return myType;
            }
            set
            {
                myType = value;
            }
        }


        public virtual string ConfigData
        {
            get
            {
                return myConfigData;
            }
            set
            {
                myConfigData = value;
            }
        }


        public virtual bool AutoFail
        {
            get
            {
                return myAutofail;
            }
            set
            {
                myAutofail = value;
            }
        }

        public static string configName(int value)
        {
            return toStringMap.getString(value);
        }


        public override sbyte[] encode()
        {

            sbyte[] res = new sbyte[myConfigData.Length + 1];
            res[0] = (sbyte)(myType + (myAutofail? 10: 0));
            Array.Copy(!string.ReferenceEquals(myConfigData, null) ? myConfigData.GetBytes() : new sbyte[1], 0, res, 1, res.Length-1);

            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                myMisconfigured = ((buffer[offset + 1] & MesgResults.MISCONFIGURED_MASK) != 0);
                myDirectConnected = ((buffer[offset + 1] & MesgResults.DIRECT_CONNECTED_MASK) != 0);
                if (myDataOffset < buffer.Length)
                {
                    myType = buffer[myDataOffset++];
                    myConfigData = StringHelper.NewString(buffer, myDataOffset, --mySize);
                    myDataOffset += mySize;

                    if(myType>10 && myType < 14)
                    {
                        myAutofail = true;
                    }
                }
                else
                {
                    //	throw new MesgTooSmallException();
                }
            }

            return res;
        }

        public override string ToString()
        {
            return base.ToString() + " misconfigured=" + myMisconfigured + " directConnected=" + myDirectConnected + $" { configName(myType)}=" + myConfigData;
        }
    }
}
