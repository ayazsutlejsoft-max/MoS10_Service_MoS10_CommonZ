namespace FlexiBarStub4.flexibar.mesgs
{

    public class GetWifiConfigCmd : SmallCmd<GetWifiConfigReply>
    {

        public GetWifiConfigCmd(int type) : base(MesgTypes.GET_WIFI_CONFIG)
        {
            myType = type;
        }

        protected internal const int DATA_SIZE = 1;

        protected internal int myType;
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
        public static string configName(int value)
        {
            return GetWifiConfigReply.configName(value);
        }

        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];
            int offset = 0;
            res[offset++] = (sbyte)myType;

            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (myDataOffset + DATA_SIZE <= buffer.Length)
            {
                myType = (int)buffer[myDataOffset];
                myDataOffset += DATA_SIZE;
            }
            else
            {
                //throw new MesgTooSmallException();
            }

            return res;
        }

        public override string ToString()
        {
            return base.ToString() + " myType=" + configName(myType);
        }

    }

}