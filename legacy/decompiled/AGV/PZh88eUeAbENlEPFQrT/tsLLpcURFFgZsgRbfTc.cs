using System.Linq;
using System.Runtime.CompilerServices;
using AGV;
using AGV.Geometry;
using AGV.Mock;
using AGV.Paths;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace PZh88eUeAbENlEPFQrT;

internal class tsLLpcURFFgZsgRbfTc
{
	[CompilerGenerated]
	private MockConfigurable w1oBZ3xKG9;

	private MockAGVParameter kN5BdCDDle;

	private MockMotionControl vFrBIto8i2;

	private MockPostureAnalyser PC9Bz8dYck;

	private PathCalculate AaNwTE51qb;

	private Point zGZwUDeJIp;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public MockConfigurable o0eBFS0A2Q()
	{
		return w1oBZ3xKG9;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void kHGBn6ds4n(MockConfigurable P_0)
	{
		w1oBZ3xKG9 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public tsLLpcURFFgZsgRbfTc(MockAGVParameter P_0, MockMotionControl P_1, MockPostureAnalyser P_2)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		kN5BdCDDle = P_0;
		vFrBIto8i2 = P_1;
		PC9Bz8dYck = P_2;
		AaNwTE51qb = new PathCalculate(0.4, 0.2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void uSMBVabh6i()
	{
		if (PC9Bz8dYck.ArmPosture.GetPosition().DistanceFrom(zGZwUDeJIp) > 0.02)
		{
			ILog logger = LogManager.GetLogger("Motion");
			if (logger.IsDebugEnabled)
			{
				logger.Debug($"agv pose:{PC9Bz8dYck.ArmPosture}");
			}
			zGZwUDeJIp = PC9Bz8dYck.ArmPosture.GetPosition();
		}
		if (vFrBIto8i2.uAZw2TpMgC() == 0.0)
		{
			return;
		}
		if (vFrBIto8i2.R44wx9rUw8())
		{
			if (vFrBIto8i2.Path == null)
			{
				kN5BdCDDle.Velocity = 0.0;
				kN5BdCDDle.SteeringAngle = 0.0;
			}
			else
			{
				kN5BdCDDle.Velocity = 0.0;
				kN5BdCDDle.SteeringAngle = 0.0;
				vFrBIto8i2.Mipw5WHhKE(10000.0);
			}
		}
		else
		{
			if (vFrBIto8i2.AFEwO0dQYh() || vFrBIto8i2.Path == null)
			{
				kN5BdCDDle.Velocity = 0.0;
				return;
			}
			double num;
			Posture posture = yweBSNJNhB(out num);
			kN5BdCDDle.Velocity = vFrBIto8i2.uAZw2TpMgC() * (double)(vFrBIto8i2.Path.Forward ? 1 : (-1));
			PC9Bz8dYck.ArmPosture = posture;
			vFrBIto8i2.Mipw5WHhKE(num);
			if (num < 0.03)
			{
				vFrBIto8i2.h6IwkQanG9(_0020: true);
			}
		}
		vFrBIto8i2.JWhw0xXMfD(_0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Posture yweBSNJNhB(out double P_0)
	{
		Path path = ((vFrBIto8i2.CtrlPath == null || vFrBIto8i2.GqDVQcf2wfg()) ? vFrBIto8i2.Path : vFrBIto8i2.CtrlPath);
		Posture result = AaNwTE51qb.fyKwjGT4d5(path, PC9Bz8dYck.ArmPosture, vFrBIto8i2.uAZw2TpMgC() * 0.01);
		Point end = vFrBIto8i2.Path.Segments.Last().End;
		P_0 = result.GetPosition().DistanceFrom(end);
		return result;
	}
}
