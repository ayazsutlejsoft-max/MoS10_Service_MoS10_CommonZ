using FlexiBarStub4.utility;
using System.Text;

namespace FlexiBarStub4.flexibar.mesgs
{
    public class ZigbeeFragmentWrapper : SmallCmd<SmallReply>
    {
        public ZigbeeFragmentWrapper() : base(MesgTypes.ZIGBEE_FRAGMENT_WRAPPER) { }

        private string myBarID;
        private int myType;
        private int myFragmentID;
        private int myFragmentCount;
        private sbyte[] myGipFragment;

        private static readonly int DATA_SIZE = Limits.BAR_ID_SIZE + Limits.IP_SEQN_SIZE;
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
