using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.DeviceUtility;

public class SlimLightControl : LightControl
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base[StateType.StandBy] = "COCCOC";
		base[StateType.Breakdown] = "TCCTCC";
		base[StateType.TurnLeft] = "CCOCOO";
		base[StateType.TurnRight] = "COOCCO";
		base[StateType.MoveForward] = "CCOCCO";
		base[StateType.MoveBackward] = "COOCOO";
		base[StateType.LowPower] = "FCCFCC";
		base[StateType.Pause] = "CCTCOT";
		base[StateType.Manual] = "CCTCOT";
		base[StateType.Halt] = "CCCCCC";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SlimLightControl()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}
}
