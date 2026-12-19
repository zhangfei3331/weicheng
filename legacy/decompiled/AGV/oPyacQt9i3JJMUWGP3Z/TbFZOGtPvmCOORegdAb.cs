using System.Linq;
using System.Runtime.CompilerServices;
using AGV;
using AGV.RunStatus;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace oPyacQt9i3JJMUWGP3Z;

internal class TbFZOGtPvmCOORegdAb
{
	private static SwitchSencer YdGpc9069E;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Initialize()
	{
		YdGpc9069E = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static bool LyipCpDQUf()
	{
		if (LaserHelper.xDt8x41b1j())
		{
			return false;
		}
		if (App.AGV.KNRbkBLh4g().RunStatusType == RunStatusType.Manual && YdGpc9069E.ForceMove)
		{
			return false;
		}
		return LaserHelper.ja882Xf9FN();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TbFZOGtPvmCOORegdAb()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
