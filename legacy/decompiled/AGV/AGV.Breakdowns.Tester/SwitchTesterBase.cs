using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public abstract class SwitchTesterBase : BreakdownTester
{
	[CompilerGenerated]
	private SwitchSencer WlivaBlaXw;

	[XmlIgnore]
	protected SwitchSencer Switch
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return WlivaBlaXw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			WlivaBlaXw = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SwitchTesterBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Switch = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}
}
