namespace FlexiBarStub4.flexibar.mesgs
{  /// Kokila -  10/06/2025       
   /// <summary>    
    //Reply to WatchDogDisable. 
    /// </summary>
    public class WatchDogDisableReply : SmallReply
    {
        public WatchDogDisableReply() : base(MesgTypes.WATCHDOG_DISABLE)
        {
        }


        protected internal const int DATA_SIZE = 0;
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

        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];
            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            offset++;

            myMisconfigured = ((buffer[offset] & MesgResults.MISCONFIGURED_MASK) != 0);
            myDirectConnected = ((buffer[offset] & MesgResults.DIRECT_CONNECTED_MASK) != 0);

            if (myDataOffset + DATA_SIZE <= buffer.Length)
            {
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
            return base.ToString() + " misconfigured=" + myMisconfigured + " directConnected=" + myDirectConnected;
        }

    }

}


