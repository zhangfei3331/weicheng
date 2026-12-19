using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public abstract class AutoStatusSwitchTesterBase : AutoStatusTesterBase
{
	[CompilerGenerated]
	private SwitchSencer OtxvmldvUx;

	[XmlIgnore]
	protected SwitchSencer Switch
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OtxvmldvUx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			OtxvmldvUx = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AutoStatusSwitchTesterBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Switch = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}
}
