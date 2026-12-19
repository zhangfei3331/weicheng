using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.ErrorCode;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class SmokeTester : SwitchTesterBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (base.Switch.SmokeDetected)
		{
			AGV.Actuator.ActuatorManager.Manager.MakeOutput(new OutputCode[1]
			{
				new OutputCode
				{
					OutputType = OutputType.TorqueOff,
					Value = 1.0
				}
			});
			return new Breakdown(AGV.ErrorCode.ErrorCode.SmokeDetectedError, Emergency.Unrecoverable);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SmokeTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
