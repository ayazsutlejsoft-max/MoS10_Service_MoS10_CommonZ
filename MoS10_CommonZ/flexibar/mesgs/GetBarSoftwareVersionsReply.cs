using FlexiBarStub4.flexibar.bartools.util;

namespace FlexiBarStub4.flexibar.mesgs
{

    public class GetBarSoftwareVersionsReply : SmallReply
    {

        public GetBarSoftwareVersionsReply() : base(MesgTypes.GET_BAR_SOFTWARE_VERSIONS)
        {
        }

        protected internal bool myMisconfigured;
        protected internal bool myDirectConnected;
        protected internal string mySystemVersion = "0.0.0";
        protected internal string myMainVersion = "0.0.0";
        protected internal string myLogicTopVersion = "0.0.0.0";
        protected internal string myLogicGIPVersion = "0.0.0.0";
        protected internal string myPC503Version = "0.0";
        private static readonly int DATA_SIZE = 16;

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

        public virtual string SystemVersion
        {
            get
            {
                return mySystemVersion;
            }
            set
            {
                mySystemVersion = value;
            }
        }

        public virtual string MainVersion
        {
            get
            {
                return myMainVersion;
            }
            set
            {
                myMainVersion = value;
            }
        }

        public virtual string LogicTopVersion
        {
            get
            {
                return myLogicTopVersion;
            }
            set
            {
                myLogicTopVersion = value;
            }
        }

        public virtual string LogicGIPVersion
        {
            get
            {
                return myLogicGIPVersion;
            }
            set
            {
                myLogicGIPVersion = value;
            }
        }

        public virtual string PC503Version
        {
            get
            {
                return myPC503Version;
            }
            set
            {
                myPC503Version = value;
            }
        }

        public override sbyte[] encode()
        {
            List<string> temp = new List<string>();
            sbyte[] res = new sbyte[DATA_SIZE];

            temp = mySystemVersion.Split('.').ToList();
            res[0] = sbyte.Parse(temp[0]);
            res[1] = sbyte.Parse(temp[1]);
            res[2] = sbyte.Parse(temp[2]);

            temp = myMainVersion.Split('.').ToList();
            res[3] = sbyte.Parse(temp[0]);
            res[4] = sbyte.Parse(temp[1]);
            res[5] = sbyte.Parse(temp[2]);

            temp = myLogicTopVersion.Split('.').ToList();
            res[6] = sbyte.Parse(temp[0]);
            res[7] = sbyte.Parse(temp[1]);
            res[8] = sbyte.Parse(temp[2]);
            res[9] = sbyte.Parse(temp[3]);

            temp = myLogicGIPVersion.Split('.').ToList();
            res[10] = sbyte.Parse(temp[0]);
            res[11] = sbyte.Parse(temp[1]);
            res[12] = sbyte.Parse(temp[2]);
            res[13] = sbyte.Parse(temp[3]);

            temp = myPC503Version.Split('.').ToList();
            res[14] = sbyte.Parse(temp[0]);
            res[15] = sbyte.Parse(temp[1]);

            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);
            if (MesgResults.isOK(res) && myDataOffset != buffer.Length)
            {
                myMisconfigured = ((buffer[offset + 1] & MesgResults.MISCONFIGURED_MASK) != 0);
                myDirectConnected = ((buffer[offset + 1] & MesgResults.DIRECT_CONNECTED_MASK) != 0);
                if (myDataOffset + mySize <= buffer.Length)
                {
                    mySystemVersion = $"{buffer[myDataOffset++]}.{buffer[myDataOffset++]}.{buffer[myDataOffset++]}";
                    myMainVersion = $"{buffer[myDataOffset++]}.{buffer[myDataOffset++]}.{buffer[myDataOffset++]}";
                    myLogicTopVersion = $"{buffer[myDataOffset++]}.{buffer[myDataOffset++]}.{buffer[myDataOffset++]}.{buffer[myDataOffset++]}";
                    myLogicGIPVersion = $"{buffer[myDataOffset++]}.{buffer[myDataOffset++]}.{buffer[myDataOffset++]}.{buffer[myDataOffset++]}";
                    myPC503Version = $"{buffer[myDataOffset++]}.{buffer[myDataOffset++]}";
                    myDataOffset += mySize;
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
            return base.ToString() + " misconfigured=" + myMisconfigured + " directConnected=" + myDirectConnected + " systemVersion=" + mySystemVersion + " mainVersion=" + myMainVersion + " logicTopVersion=" + myLogicTopVersion + " logicGIPVersion=" + myLogicGIPVersion + " PC503Version=" + myPC503Version;
        }

    }


}