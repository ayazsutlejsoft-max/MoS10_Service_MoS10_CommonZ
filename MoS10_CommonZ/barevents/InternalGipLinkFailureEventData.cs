namespace FlexiBarStub4.flexibar.barevents
{
    using FlexiBarStub4.flexibar.mesgs;
    using Utils = FlexiBarStub4.flexibar.mesgs.Utils;

    public class InternalGipLinkFailureEventData : EventData
    {
        public InternalGipLinkFailureEventData() : base(BarEvent.INTERNAL_GIP_LINK_FAILURE_EVENT)
        {
        }

        public InternalGipLinkFailureEventData(int errorCode, int data) : this()
        {
            myErrorCode = errorCode;
            myData = data;
        }

        private int myErrorCode;
        private int myData;
        private static readonly int DATA_SIZE = 2 * Limits.SIZEOF_LONG;

        public override BarEvent getEvent()
        {
            return new InternalGipLinkFailureEvent(this);
        }

        public int getErrorCode()
        {
            return myErrorCode;
        }

        public void setErrorCode(int errorCode)
        {
            myErrorCode = errorCode;
        }

        public int getData()
        {
            return myData;
        }

        public void setData(int data)
        {
            myData = data;
        }
        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];
            int offset = 0;
            Utils.intToLittleEndian(myErrorCode, res, offset, Limits.SIZEOF_LONG);
            offset += Limits.SIZEOF_LONG;
            Utils.intToLittleEndian(myData, res, offset, Limits.SIZEOF_LONG);
            offset += Limits.SIZEOF_LONG;
            return base.encode(res);
        }

        public override bool isSame(EventData other)
        {
            return base.isSame(other) && myErrorCode == ((InternalGipLinkFailureEventData)other).getErrorCode() && myData == ((InternalGipLinkFailureEventData)other).getData();
        }
    }
}