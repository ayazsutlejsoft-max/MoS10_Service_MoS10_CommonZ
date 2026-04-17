using FlexiBarStub4.flexibar.bartools.util;

namespace FlexiBarStub4.flexibar.mesgs
{
    public class GetBarStatusReply : SmallReply
    {
        public GetBarStatusReply() : base(MesgTypes.GET_BAR_STATUS)
        {
        }

        protected internal const int DATA_SIZE = 9;

        protected internal int myId;
        protected internal bool myMisconfigured;
        protected internal bool myDirectConnected;
        protected internal long myFieldData = 0;

        public const int NONE = 0;
        public const int WIFI_RSSI_LEVEL = 1;
        public const int WIFI_NOISE_LEVEL = 2;
        public const int WIFI_BIT_RATE = 3;
        public const int WIFI_CHANNEL_FREQUENCY = 4;
        public const int WIFI_LINK_STATUS = 5;
        public const int ETHERNET_LINK_STATE = 6;
        public const int GIP_RX_BYTE_COUNT = 16;
        public const int GIP_TX_BYTE_COUNT = 17;
        public const int GIP_RX_MSG_COUNT = 18;
        public const int GIP_TX_MSG_COUNT = 19;
        public const int GIP_RX_BCC_FAILURE_COUNT = 20;
        public const int GIP_RX_TIMEOUT_COUNT = 21;
        public const int GIP_RX_STUB_COUNT = 22;
        public const int GIP_XFER_TIMEOUT_COUNT = 23;
        public const int GIP_XFER_RETRY_COUNT = 24;
        public const int GIP_XFER_RETRY_FAIL_COUNT = 25;
        public const int CPU_UP_TIME = 32;
        public const int CPU_LOAD = 33;
        public const int CPU_DIE_TEMPERATURE = 34;
        public const int RAM_TOTAL = 35;
        public const int RAM_USED = 36;
        public const int COLD_BOOT_COUNT = 48;
        public const int WARM_BOOT_COUNT = 49;
        public const int WATCHDOG_BITE_COUNT = 50;

        public const int TOTAL_EVENT_COUNT = 26;
        public const int LOST_EVENT_COUNT = 27;
        public const int CURRENT_EVENT_COUNT = 28;
        public const int FREE_SPACE_ON_ROOT_PARTITION = 37;
        public const int FREE_SPACE_ON_MEDIA_CONF_PARTITION = 38;
        public const int FREE_SPACE_ON_MEDIA_DATA_PARTITION = 39;


        private static IntToStringMap toStringMap = new IntToStringMap();

        static GetBarStatusReply()
        {
            toStringMap.add(NONE, "NONE");
            toStringMap.add(WIFI_RSSI_LEVEL, "WIFI_RSSI_LEVEL");
            toStringMap.add(WIFI_NOISE_LEVEL, "WIFI_NOISE_LEVEL");
            toStringMap.add(WIFI_BIT_RATE, "WIFI_BIT_RATE");
            toStringMap.add(WIFI_CHANNEL_FREQUENCY, "WIFI_CHANNEL_FREQUENCY");
            toStringMap.add(WIFI_LINK_STATUS, "WIFI_LINK_STATUS");
            toStringMap.add(ETHERNET_LINK_STATE, "ETHERNET_LINK_STATE");
            toStringMap.add(GIP_RX_BYTE_COUNT, "GIP_RX_BYTE_COUNT");
            toStringMap.add(GIP_TX_BYTE_COUNT, "GIP_TX_BYTE_COUNT");
            toStringMap.add(GIP_RX_MSG_COUNT, "GIP_RX_MSG_COUNT");
            toStringMap.add(GIP_TX_MSG_COUNT, "GIP_TX_MSG_COUNT");
            toStringMap.add(GIP_RX_BCC_FAILURE_COUNT, "GIP_RX_BCC_FAILURE_COUNT");
            toStringMap.add(GIP_RX_TIMEOUT_COUNT, "GIP_RX_TIMEOUT_COUNT");
            toStringMap.add(GIP_RX_STUB_COUNT, "GIP_RX_STUB_COUNT");
            toStringMap.add(GIP_XFER_TIMEOUT_COUNT, "GIP_XFER_TIMEOUT_COUNT");
            toStringMap.add(GIP_XFER_RETRY_COUNT, "GIP_XFER_RETRY_COUNT");
            toStringMap.add(GIP_XFER_RETRY_FAIL_COUNT, "GIP_XFER_RETRY_FAIL_COUNT");
            toStringMap.add(CPU_UP_TIME, "CPU_UP_TIME");
            toStringMap.add(CPU_LOAD, "CPU_LOAD");
            toStringMap.add(CPU_DIE_TEMPERATURE, "CPU_DIE_TEMPERATURE");
            toStringMap.add(RAM_TOTAL, "RAM_TOTAL");
            toStringMap.add(RAM_USED, "RAM_USED");
            toStringMap.add(COLD_BOOT_COUNT, "COLD_BOOT_COUNT");
            toStringMap.add(WARM_BOOT_COUNT, "WARM_BOOT_COUNT");
            toStringMap.add(WATCHDOG_BITE_COUNT, "WATCHDOG_BITE_COUNT");

            toStringMap.add(TOTAL_EVENT_COUNT, "TOTAL_EVENT_COUNT");
            toStringMap.add(LOST_EVENT_COUNT, "LOST_EVENT_COUNT");
            toStringMap.add(CURRENT_EVENT_COUNT, "CURRENT_EVENT_COUNT");
            toStringMap.add(FREE_SPACE_ON_ROOT_PARTITION, "FREE_SPACE_ON_ROOT_PARTITION");
            toStringMap.add(FREE_SPACE_ON_MEDIA_CONF_PARTITION, "FREE_SPACE_ON_MEDIA_CONF_PARTITION");
            toStringMap.add(FREE_SPACE_ON_MEDIA_DATA_PARTITION, "FREE_SPACE_ON_MEDIA_DATA_PARTITION");
        }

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

        public virtual long FieldData
        {
            get
            {
                return myFieldData;
            }
            set
            {
                myFieldData = value;
            }
        }

        public virtual IntToStringMap BarStatusMap
        {
            get
            {
                return toStringMap;
            }
        }

        public static string fieldName(int value)
        {
            return toStringMap.getString(value);
        }

        public override sbyte[] encode()
        {

            sbyte[] res = new sbyte[DATA_SIZE];
            int offset = 0;
            res[offset++] = (sbyte)myId;
            Utils.longToLittleEndian(myFieldData, res, offset, DATA_SIZE);

            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                myMisconfigured = ((buffer[offset + 1] & MesgResults.MISCONFIGURED_MASK) != 0);
                myDirectConnected = ((buffer[offset + 1] & MesgResults.DIRECT_CONNECTED_MASK) != 0);
                if (myDataOffset < buffer.Length)
                {
                    myId = buffer[myDataOffset++];
                    myFieldData = Utils.littleEndianToLong(buffer, myDataOffset, DATA_SIZE);
                    myDataOffset += DATA_SIZE - 1;
                }
                else
                {
                    //	throw new MesgTooSmallException();
                }
            }

            return res;
        }

        public override string ToString()
        {
            return base.ToString() + " misconfigured=" + myMisconfigured + " directConnected=" + myDirectConnected + $" {fieldName(myId)}=" + myFieldData;
        }
    }
}
