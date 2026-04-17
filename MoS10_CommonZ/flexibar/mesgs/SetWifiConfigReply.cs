namespace FlexiBarStub4.flexibar.mesgs
{
    public class SetWifiConfigReply : SmallReply
    {
        public SetWifiConfigReply() : base(MesgTypes.SET_WIFI_CONFIG)
        {
        }

        protected internal bool myMisconfigured;
        protected internal bool myDirectConnected;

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

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            offset++;

            myMisconfigured = ((buffer[offset] & MesgResults.MISCONFIGURED_MASK) != 0);
            myDirectConnected = ((buffer[offset] & MesgResults.DIRECT_CONNECTED_MASK) != 0);
            return res;
        }

        public override string ToString()
        {
            return base.ToString() + " misconfigured=" + myMisconfigured + " directConnected=" + myDirectConnected;
        }
    }
}