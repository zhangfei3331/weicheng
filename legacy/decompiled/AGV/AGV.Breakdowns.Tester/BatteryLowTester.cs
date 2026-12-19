using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Actuator;
using AGV.RunStatus;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class BatteryLowTester : BreakdownTester
{
	[CompilerGenerated]
	private bool j2RG75nj48;

	[CompilerGenerated]
	private int KlMGZBHkiC;

	private IBatteryManager PDRGdcit8y;

	private DateTime KuwGITw2vK;

	[XmlAttribute]
	public bool EnableShutdown
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return j2RG75nj48;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			j2RG75nj48 = value;
		}
	}

	[XmlAttribute]
	public int ShutdownDelayInSeconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KlMGZBHkiC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			KlMGZBHkiC = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BatteryLowTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		PDRGdcit8y = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IBatteryManager>().FirstOrDefault();
		ShutdownDelayInSeconds = 600;
		KuwGITw2vK = DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (PDRGdcit8y.IsRatherLow)
		{
			RunStatusBase.LightControl.RatherLowPower();
			return new Breakdown(37748754, Emergency.Unrecoverable)
			{
				Action = c0WGn2x55x
			};
		}
		KuwGITw2vK = DateTime.Now;
		if (PDRGdcit8y.IsLow)
		{
			RunStatusBase.LightControl.LowPower();
			return new Breakdown(35651843, Emergency.Warning);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void c0WGn2x55x(IBreakdown P_0)
	{
		if (EnableShutdown && KuwGITw2vK.AddSeconds(ShutdownDelayInSeconds) < DateTime.Now)
		{
			OutputCode[] outputCodes = new OutputCode[1]
			{
				new OutputCode
				{
					OutputType = OutputType.Shutdown,
					IsEnabled = true
				}
			};
			AGV.Actuator.ActuatorManager.Manager.MakeOutput(outputCodes);
		}
	}
}
