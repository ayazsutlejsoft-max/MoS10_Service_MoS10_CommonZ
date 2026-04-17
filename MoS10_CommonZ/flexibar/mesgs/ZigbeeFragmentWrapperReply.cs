using FlexiBarStub4.utility;
using System.Text;

namespace FlexiBarStub4.flexibar.mesgs
{
    public class ZigbeeFragmentWrapperReply : SmallReply
    {
        public ZigbeeFragmentWrapperReply() : base(MesgTypes.ZIGBEE_FRAGMENT_WRAPPER_REPLY) { }

        public ZigbeeFragmentWrapperReply(string pBarId, int pSeqN, int pFragmentId, int pFragmentCount, sbyte[] pGipFrgmnt)
        {
            myBarID = pBarId;
            mySeqN = pSeqN;
            myFragmentID = pFragmentId;
            myFragmentCount = pFragmentCount;
            myGipFragment = pGipFrgmnt;
        }

        private bool myDirectConnected;
        private bool myMisconfigured;
        private string myBarID;
        private int myType;
        private int myFragmentID;
        private int myFragmentCount;
        private sbyte[] myGipFragment;

        private static readonly int DATA_SIZE = 23;
        public string getMyBarId()
        {
            return myBarID;
        }

        public int getMySize()
        {
            return mySize;
        }
        public int getMyType()
        {
            return myType;
        }
        public int getMyResult()
        {
            return myResult;
        }
        public int getMyFragmentId()
        {
            return myFragmentID;
        }
        public int getMyFragmentCount()
        {
            return myFragmentCount;
        }
        public sbyte[] getMyGIPFragment()
        {
            return myGipFragment;
        }

        public override sbyte[] encode()
        {
            sbyte[] res = null;

            if (MesgResults.isOK(myResult))
            {
                res = new sbyte[DATA_SIZE + myGipFragment.Length];
                int offset = 0;
                sbyte[] id = (string.ReferenceEquals(myBarID, null) ? new sbyte[0] : myBarID.GetBytes());
                int i = 0;
                while (i < Math.Min(id.Length, Limits.BAR_ID_SIZE))
                {
                    res[offset++] = id[i++];
                }
                while (i < Limits.BAR_ID_SIZE)
                {
                    res[offset++] = (sbyte)0;
                    i++;
                }
                Utils.intToLittleEndian(mySeqN, res, offset, Limits.SIZEOF_LONG);
                offset += Limits.SIZEOF_LONG;
                res[offset] |= (sbyte)myFragmentID;
                res[offset] |= (sbyte)myFragmentCount;
                offset++;
            }
            res = base.encode(res);
            return res;
        }


        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);
            if (MesgResults.isOK(res))
            {

                if (myDataOffset + DATA_SIZE <= buffer.Length)
                {
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < Limits.BAR_ID_SIZE; i++)
                    {
                        if (buffer[myDataOffset + i] == (sbyte)0)
                        {
                            break;
                        }
                        else
                        {
                            sb.Append((char)buffer[myDataOffset + i]);
                        }
                    }
                    myBarID = sb.ToString();
                    myDataOffset += Limits.BAR_ID_SIZE;

                    mySeqN = Utils.littleEndianToInt(buffer, myDataOffset, Limits.IP_SEQN_SIZE);
                    myDataOffset += Limits.IP_SEQN_SIZE;
                    string fragment = string.Format("{0:X}", buffer[myDataOffset]);
                    myFragmentID = Convert.ToInt32(fragment.Substring(0,1));
                    myFragmentCount = Convert.ToInt32(fragment.Substring(fragment.Length - 1, 1));
                    myDataOffset++;

                    sbyte[] unused;

                    Helper.Split(buffer, myDataOffset, out unused, out myGipFragment);
                }

            }

            return res;
        }
    }
}
