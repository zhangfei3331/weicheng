using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class KeyTester : SwitchTesterBase
{
	private int XVmGkt9yxT;

	[CompilerGenerated]
	private int QEEGqa1DXy;

	[XmlAttribute]
	public int WaitSeconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return QEEGqa1DXy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			QEEGqa1DXy = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public KeyTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		WaitSeconds = 2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.Key)
		{
			XVmGkt9yxT = AGV.Sensor.SencerManager.Manager.Frequency * WaitSeconds;
			return wooGO1vfx3();
		}
		if (--XVmGkt9yxT > 0)
		{
			return wooGO1vfx3();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Breakdown wooGO1vfx3()
	{
		return new Breakdown(36700194, Emergency.Alarm);
	}
}
