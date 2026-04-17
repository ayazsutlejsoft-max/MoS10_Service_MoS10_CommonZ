namespace FlexiBarStub4.flexibar.mesgs
{
    public class GetBarStatusCmd : SmallCmd<GetBarStatusReply>
    {
        public GetBarStatusCmd() : base(MesgTypes.GET_BAR_STATUS)
        {
        }

        protected internal const int DATA_SIZE = 2;

        protected internal int myReset;
        protected internal int myId;

        public virtual int Reset
        {
            get
            {
                return myReset;
            }
            set
            {
                myReset = value;
            }
        }

        public virtual int ID
        {
            get
            {
                return myId;
            }
            set
            {
                myId = value;
            }
        }

        public static string fieldName(int value)
        {
            return GetBarStatusReply.fieldName(value);
        }

        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];
            int offset = 0;
            res[0] = (sbyte)myReset;
            res[1] = (sbyte)myId;

            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (myDataOffset + DATA_SIZE == buffer.Length)
            {
                this.myReset = buffer[myDataOffset++];
                this.myId = buffer[myDataOffset];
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
            return base.ToString() + " reset=" + (myReset == 1) + " field=" + fieldName(ID);
        }
    }
}