using FlexiBarStub4.flexibar.bartools.util;

namespace FlexiBarStub4.flexibar.mesgs
{

    public class GetServerLinkReply : SmallReply
    {

        public GetServerLinkReply() : base(MesgTypes.GET_SERVER_LINK)
        {
        }

        public const int NONE = 0;
        public const int ETHERNET = 1;
        public const int WIFI = 2;
        public const int ZIGBEE = 3;

        private static IntToStringMap toStringMap = new IntToStringMap();

        static GetServerLinkReply()
        {
            toStringMap.add(NONE, "NONE");
            toStringMap.add(ETHERNET, "ETHERNET");
            toStringMap.add(WIFI, "WIFI");
            toStringMap.add(ZIGBEE, "ZIGBEE");
        }

        protected internal const int DATA_SIZE = 1;
        protected internal bool myMisconfigured;
        protected internal bool myDirectConnected;
        protected internal int myServerLink;
        protected internal int myRespTimeout;
        protected internal int myMaxRetries;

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
            return toStringMap.getString(value);
        }

        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[1];
            int offset = 0;
            res[offset++] = (sbyte)this.myServerLink;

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
            return base.ToString() + " serverLink=" + GetServerLinkReply.commsName(myServerLink) + " misconfigured=" + myMisconfigured + " directConnected=" + myDirectConnected + " respTimeout=" + myRespTimeout + " maxRetries=" + myMaxRetries;
        }

    }


}