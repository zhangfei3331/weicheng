using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class StopButtonTester : SwitchTesterBase
{
	private int sX9vGTBw2E;

	[CompilerGenerated]
	private int bc9vveqU8k;

	[XmlAttribute]
	public int WaitSeconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bc9vveqU8k;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			bc9vveqU8k = value;
		}
	}

	[XmlAttribute]
	public override bool Enable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return true;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StopButtonTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		WaitSeconds = 2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.Stop)
		{
			sX9vGTBw2E = AGV.Sensor.SencerManager.Manager.Frequency * WaitSeconds;
			return KOGvQanypI();
		}
		if (--sX9vGTBw2E > 0)
		{
			return KOGvQanypI();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Breakdown KOGvQanypI()
	{
		return new Breakdown(37748739, Emergency.Unrecoverable);
	}
}
