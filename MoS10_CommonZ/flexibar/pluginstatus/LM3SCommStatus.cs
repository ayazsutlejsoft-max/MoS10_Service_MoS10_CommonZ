using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using FlexiBarStub4.flexibar.bartools.util;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class LM3SCommStatus : HostCommStatus
	{
		public LM3SCommStatus(int type) : base(type)
		{
		}

        private int myMode;
        // KRTK - 12/24/2024 - Added as per new ICD changes
        private int myIPAddress;
        private int[] myMACAddress = new int[] { 0, 0, 0, 0, 0, 0 };
        private int myPartnerNakCount;
        private int myPartnerRebootCount;
        private int myPartnerLinkState;

        private const int MODE_SIZE = 1;
        private const int MAC_ADDRESS_SIZE = 6;
        private const int PARTNER_NAK_COUNT_SIZE = Limits.SIZEOF_TRIPLE;
        private const int PARTNER_REBOOT_COUNT_SIZE = Limits.SIZEOF_TRIPLE;
        private const int PARTNER_LINK_STATE_SIZE = 1;
        private static readonly int DATA_SIZE = (MODE_SIZE + Limits.IP_ADDRESS_SIZE + MAC_ADDRESS_SIZE + PARTNER_NAK_COUNT_SIZE + PARTNER_REBOOT_COUNT_SIZE + PARTNER_LINK_STATE_SIZE) * Limits.SIZEOF_BYTE;

        public const int AWAITING_PARAMS_MODE = 0;
        public const int INIT_MODE = 1;
        public const int AWAITING_ACTIVE_MODE = 2;
        public const int ACTIVE_MODE = 3;
        public const int FAULTY_MODE = 4;

        private static readonly string[] modeNames = new string[] { "AWAITING_PARAMS", "INITIALIZING", "AWAITING_ACTIVE", "ACTIVE", "FAULTY" };

        public virtual string modeName(int mode)
        {
            string res = "???";
            if (0 <= mode && mode < modeNames.Length)
            {
                res = modeNames[mode];
            }
            return res;
        }

        public virtual int modeN(string mode)
        {
            int index = modeNames.ToList().IndexOf(mode);
            return index;
        }

        public virtual void reset()
        {
            base.reset();
            setDefaults();
        }

        public virtual Status Status
        {
            set
            {
                base.Status = value;

                if (value is ZigbeeCommStatus)
                {
                    ZigbeeCommStatus s = (ZigbeeCommStatus)value;
                    Mode = s.Mode;
                    PartnerNakCount = s.PartnerNakCount;
                    PartnerRebootCount = s.PartnerRebootCount;
                    PartnerLinkState = s.PartnerLinkState;
                    // KRTK - 12/24/2024 - Added as per new ICD changes
                    IPAddress = s.IPAddress;
                    MACAddress = s.MACAddress;
                }
            }
        }
        public virtual void setDefaults()
        {
            Mode = AWAITING_PARAMS_MODE;

        }

        // KRTK - 12/24/2024 - Added as per new ICD changes
        public virtual int IPAddress
        {
            get
            {
                return myIPAddress;
            }
            set
            {
                myIPAddress = value;
            }
        }

        // KRTK - 12/24/2024 - Added as per new ICD changes
        public virtual int[] MACAddress
        {
            get
            {
                return myMACAddress;
            }
            set
            {
                myMACAddress = value;
            }
        }

        public virtual int Mode
        {
            get
            {
                return myMode;
            }
            set
            {
                myMode = value;
            }
        }

        public virtual int PartnerNakCount
        {
            get
            {
                return myPartnerNakCount;
            }
            set
            {
                myPartnerNakCount = value;
            }
        }

        public virtual int PartnerRebootCount
        {
            get
            {
                return myPartnerRebootCount;
            }
            set
            {
                myPartnerRebootCount = value;
            }
        }

        public virtual int PartnerLinkState
        {
            get
            {
                return myPartnerLinkState;
            }
            set
            {
                myPartnerLinkState = value;
            }
        }

        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];
            int offset = 0;

            res[offset++] = (sbyte)myMode;
            // KRTK - 12/24/2024 - Added as per new ICD changes
            Utils.intToBigEndian(myIPAddress, res, offset, Limits.IP_ADDRESS_SIZE);
            offset += Limits.IP_ADDRESS_SIZE;
            for (int i = 0; i < MAC_ADDRESS_SIZE; i++)
            {
                Utils.intToBigEndian(myMACAddress[i], res, offset++, Limits.SIZEOF_BYTE);
            }

            Utils.intToLittleEndian(myPartnerNakCount, res, offset, Limits.SIZEOF_TRIPLE);
            offset += Limits.SIZEOF_TRIPLE;
            Utils.intToLittleEndian(myPartnerRebootCount, res, offset, Limits.SIZEOF_TRIPLE);
            offset += Limits.SIZEOF_TRIPLE;
            res[offset++] = (sbyte)myPartnerLinkState;

            return base.encode(res);
        }
        public override sbyte[] encode(sbyte[] tail)
        {
            sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
            int offset = 0;

            res[offset++] = (sbyte)myMode;
            Utils.intToBigEndian(myIPAddress, res, offset, Limits.IP_ADDRESS_SIZE);
            // KRTK - 12/24/2024 - Added as per new ICD changes
            offset += Limits.IP_ADDRESS_SIZE;
            for (int i = 0; i < MAC_ADDRESS_SIZE; i++)
            {
                Utils.intToBigEndian(myMACAddress[i], res, offset++, Limits.SIZEOF_BYTE);
            }

            Utils.intToLittleEndian(myPartnerNakCount, res, offset, Limits.SIZEOF_TRIPLE);
            offset += Limits.SIZEOF_TRIPLE;
            Utils.intToLittleEndian(myPartnerRebootCount, res, offset, Limits.SIZEOF_TRIPLE);
            offset += Limits.SIZEOF_TRIPLE;
            res[offset++] = (sbyte)myPartnerLinkState;

            if (tail != null)
            {
                Array.Copy(tail, 0, res, offset, tail.Length);
            }

            return base.encode(res);
        }

        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                if (myDataOffset + DATA_SIZE <= buffer.Length)
                {
                    myMode = Utils.byteToInt(buffer[myDataOffset++]);
                    // KRTK - 12/24/2024 - Added as per new ICD changes
                    myIPAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.IP_ADDRESS_SIZE);
                    myDataOffset += Limits.IP_ADDRESS_SIZE;
                    for (int i = 0; i < MAC_ADDRESS_SIZE; i++)
                    {
                        myMACAddress[i] = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
                        myDataOffset += Limits.SIZEOF_BYTE;
                    }

                    myPartnerNakCount = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_TRIPLE);
                    myDataOffset += Limits.SIZEOF_TRIPLE;
                    myPartnerRebootCount = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_TRIPLE);
                    myDataOffset += Limits.SIZEOF_TRIPLE;
                    myPartnerLinkState = Utils.byteToInt(buffer[myDataOffset++]);
                    mySize += DATA_SIZE;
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
            string res = base.ToString() + ", mode=" + modeName(myMode) + ", partnerNakCount=" + myPartnerNakCount + ", partnerRebootCount=" + myPartnerRebootCount + ", myPartnerLinkState=" + (myPartnerLinkState == 0 ? "DOWN" : "UP") + ", myIPAddress=" + Formats.ipAddressToString(myIPAddress) + ", macAddress=" + Formats.macAddressToString(myMACAddress);
            return res;
        }

    } // end class LM3SCommStatus

}

