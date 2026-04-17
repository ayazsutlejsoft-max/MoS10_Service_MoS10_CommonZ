using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class ZigbeeCommStatus : LM3SCommStatus
    {
		public ZigbeeCommStatus() : base(PluginTypes.LM3S_COMM)
		{
		}

		public ZigbeeCommStatus(int type) : base(type)
		{
		}

		public override string ToString()
		{
			return base.ToString() + ")";
		}

	} // end class XPortCommStatus

}
