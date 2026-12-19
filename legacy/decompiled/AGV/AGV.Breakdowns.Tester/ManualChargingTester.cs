using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class ManualChargingTester : SwitchTesterBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public ManualChargingTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Enable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.Charging && !DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IBatteryManager>().First().Charging)
		{
			MakeOutput(new OutputCode
			{
				OutputType = OutputType.TorqueOff,
				IsEnabled = true
			});
			return new Breakdown(AGV.ErrorCode.ErrorCode.ManualCharging, Emergency.Unrecoverable);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void MakeOutput(OutputCode outputCode)
	{
		OutputCode[] outputCodes = new OutputCode[1] { outputCode };
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(outputCodes);
	}
}
