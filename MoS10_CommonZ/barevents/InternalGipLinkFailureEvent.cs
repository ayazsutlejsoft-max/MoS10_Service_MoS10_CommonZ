namespace FlexiBarStub4.flexibar.barevents
{
    using FlexiBarStub4.flexibar.mesgs;
    using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
    using Utils = FlexiBarStub4.flexibar.mesgs.Utils;

    public class InternalGipLinkFailureEvent : InternalEvent
    {
        /// <summary>
        /// Subtypes
        /// </summary>

        public InternalGipLinkFailureEvent() : base(BarEvent.INTERNAL_GIP_LINK_FAILURE_EVENT)
        {
        }

        public InternalGipLinkFailureEvent(InternalGipLinkFailureEventData eventData) : base(BarEvent.INTERNAL_GIP_LINK_FAILURE_EVENT)
        {
            setErrorCode(eventData.getErrorCode());
            myData = eventData.getData();
        }

        public InternalGipLinkFailureEvent(int size, int id, int time, int gipN, int gipAddress, int errorCode, int data) : this()
        {
            myEventSize = size;
            myEventId = id;
            myEventTime = time;
            myGipN = gipN;
            myGipAddress = gipAddress;
            myErrorCode = errorCode;
            myData = data;
        }

        public InternalGipLinkFailureEvent(int pEventId, int pEventType, int pEventSize, int pDataOffset, int pEventTime, int pGipNumber, int pGipAddress, int pErrorCode, int pData)
        {

            myEventId = pEventId;
            myEventType = pEventType;
            myEventSize = pEventSize; // Filled in by Datastore plugin; 1 byte.
            myDataOffset = pDataOffset;
            myEventTime = pEventTime;
            myGipN = pGipNumber;
            myGipAddress = pGipAddress;
            myErrorCode = pErrorCode;
            myData = pData;
        }

        private int myErrorCode;
        private int myData;
        private new static readonly int DATA_SIZE = 2 * Limits.SIZEOF_LONG;

        public override string ToString()
        {
            return base.ToString() + $" ErrorCode={(uint)myErrorCode} Data={(uint)myData}";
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


        //ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                if (myEventType == BarEvent.INTERNAL_GIP_LINK_FAILURE_EVENT)
                {
                    if (myDataOffset + DATA_SIZE <= buffer.Length)
                    {
                        myErrorCode = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
                        myDataOffset += Limits.SIZEOF_LONG;
                        myData = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
                        myDataOffset += Limits.SIZEOF_LONG;
                    }
                    else
                    {
                        //throw new MesgTooSmallException();
                    }
                }
                else
                {
                    //throw new InvalidEventTypeException();
                }
            }

            return res;
        }

        public override bool isSame(BarEvent other)
        {
            return base.isSame(other) && myErrorCode == ((InternalGipLinkFailureEvent)other).getErrorCode() && myData == ((InternalGipLinkFailureEvent)other).getData();
        }
    }


}