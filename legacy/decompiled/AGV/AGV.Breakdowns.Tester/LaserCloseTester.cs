using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class LaserCloseTester : SwitchTesterBase
{
	[XmlIgnore]
	private int ihNGKE1kFV;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.LaserLeftState.HasFlag(LaserState.Close) || base.Switch.LaserRightState.HasFlag(LaserState.Close) || base.Switch.LaserFrontState.HasFlag(LaserState.Close) || base.Switch.LaserBackState.HasFlag(LaserState.Close))
		{
			if (++ihNGKE1kFV > 5)
			{
				return new Breakdown(34603526, Emergency.Warning);
			}
		}
		else
		{
			ihNGKE1kFV = 0;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LaserCloseTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
