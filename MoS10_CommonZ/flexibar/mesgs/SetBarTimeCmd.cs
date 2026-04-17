
namespace FlexiBarStub4.flexibar.mesgs
{
    /// Kokila -  10/06/2025       
    /// <summary>    
    //Command used to set the current bar time.. 
    /// </summary>
    public class SetBarTimeCmd : SmallCmd<SetBarTimeReply>
    {
        public  SetBarTimeCmd() :base(MesgTypes.SET_BAR_TIME)
        {
        }
  
        protected internal const int DATA_SIZE = 4;
        protected internal int myBarTime = 0;

        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];

            int offset = 0;
            //myBarTime = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            // KRTK - 12/18/2025 - Adding local timezone offset to UTC to send local time to bars
            myBarTime = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() + TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalSeconds);
            Utils.intToLittleEndian(myBarTime, res, offset, DATA_SIZE);
            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (myDataOffset + DATA_SIZE == buffer.Length)
            {
                int barTime = Utils.littleEndianToInt(buffer, myDataOffset, DATA_SIZE);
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
            return base.ToString() + " myBarTime=" + myBarTime;
        }
    }

}
