namespace FlexiBarStub4.flexibar.mesgs
{

    public class SetServerLinkCmd : SmallCmd<SetServerLinkReply>
    {

        public SetServerLinkCmd() : base(MesgTypes.SET_SERVER_LINK)
        {
            // KRTK - 06/01/2024 - defaults set as per ICD
            myServerLink = 2;
        }

        public SetServerLinkCmd(int serverLink, int respTimeout, int maxRetries) : base(MesgTypes.SET_SERVER_LINK)
        {
            // KRTK - 06/01/2024 - defaults set as per ICD
            myServerLink = serverLink == 0 ? 2 : serverLink;
            myRespTimeout = respTimeout == 0 ? 2 : respTimeout;
            //myMaxRetries = maxRetries == 0 ? 3 : maxRetries;
            myMaxRetries = maxRetries;
        }

        protected internal const int DATA_SIZE = 1;

        protected internal int myServerLink;
        protected internal int myRespTimeout;
        protected internal int myMaxRetries;

        public virtual int ServerLink
        {
            get
            {
                return myServerLink;
            }
            set
            {
                myServerLink = value;
            }
        }

        public virtual int MaxRetries
        {
            get
            {
                return myMaxRetries;
            }
            set
            {
                myMaxRetries = value;
            }
        }

        public virtual int RespTimeout
        {
            get
            {
                return myRespTimeout;
            }
            set
            {
                myRespTimeout = value;
            }
        }

        public static string commsName(int value)
        {
            return GetServerLinkReply.commsName(value);
        }

        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[3];
            int offset = 0;
            res[offset++] = (sbyte)this.myServerLink;
            res[offset++] = (sbyte)this.myRespTimeout;
            res[offset++] = (sbyte)this.myMaxRetries;

            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (myDataOffset + DATA_SIZE <= buffer.Length)
            {
                myServerLink = (int)buffer[myDataOffset];
                myDataOffset += DATA_SIZE;

                // KRTK - 06/01/2024 - In case RespTimeout and MaxRetries also came which are not coming now
                if (myDataOffset < buffer.Length)
                {
                    myRespTimeout = buffer[myDataOffset++];
                    myMaxRetries = buffer[myDataOffset++];
                }
            }
            else
            {
                //throw new MesgTooSmallException();
            }

            return res;
        }

        public override string ToString()
        {
            return base.ToString() + " serverLink=" + GetServerLinkReply.commsName(myServerLink) + " respTimeout=" + myRespTimeout + " maxRetries=" + myMaxRetries;
        }

    }

}