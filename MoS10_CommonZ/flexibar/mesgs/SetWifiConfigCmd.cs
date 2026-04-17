namespace FlexiBarStub4.flexibar.mesgs
{
    public class SetWifiConfigCmd : SmallCmd<SetWifiConfigReply>
    {
        public SetWifiConfigCmd(int type, string configData) : base(MesgTypes.SET_WIFI_CONFIG)
        {
            myType = type;
            myConfigData = configData;
        }

        protected internal int myType;
        protected internal bool myAutofail;
        protected internal string myConfigData = "";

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
            return GetWifiConfigReply.configName(value);
        }


        public override sbyte[] encode()
        {

            sbyte[] res = new sbyte[myConfigData.Length + 1];
            res[0] = (sbyte)(myType);
            Array.Copy(!string.ReferenceEquals(myConfigData, null) ? myConfigData.GetBytes() : new sbyte[1], 0, res, 1, res.Length - 1);

            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                if (myDataOffset < buffer.Length)
                {
                    myType = buffer[myDataOffset++];
                    myConfigData = StringHelper.NewString(buffer, myDataOffset, --mySize);
                    myDataOffset += mySize;

                    if (myType > 10 && myType < 14)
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
            return base.ToString() + $" {configName(myType)}=" + myConfigData;
        }
    }
}
