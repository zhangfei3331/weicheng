using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.DeviceUtility;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV;

[DebuggerStepThrough]
internal class AGVParameter : IAGVParameter
{
	private IVelocityDevice GD4elPrc4q;

	private ISteeringCoder x7ye57GMdO;

	private SwitchSencer OixeJTBA3n;

	private IForkDisplacementUtils fyKe2peMYq;

	[CompilerGenerated]
	private DateTime pcyePgOSkV;

	[CompilerGenerated]
	private Posture FX5e9poxBH;

	[CompilerGenerated]
	private Posture SeDeXKqObt;

	[CompilerGenerated]
	private bool? xixe6sinhA;

	public DateTime Time
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return pcyePgOSkV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			pcyePgOSkV = dateTime;
		}
	}

	public Posture Posture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return App.AGV.PostureAnalyser.Posture;
		}
	}

	public Posture Odometer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return App.AGV.PostureAnalyser.Odometer;
		}
	}

	public Posture ArmPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return App.AGV.PostureAnalyser.ArmPosture;
		}
	}

	public double SteeringAngle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return x7ye57GMdO.Radian;
		}
	}

	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return GD4elPrc4q.Velocity;
		}
	}

	public double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!ArmButtom)
			{
				return Predefine.MoseQkpfFD().TopLength;
			}
			return Predefine.MoseQkpfFD().LSP3SeeDF();
		}
	}

	public bool ArmTop
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return OixeJTBA3n.ForkAtTop;
		}
	}

	public bool ArmButtom
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return OixeJTBA3n.ForkAtBottom;
		}
	}

	public double LiftX
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (fyKe2peMYq == null || !fyKe2peMYq.Functions.Contains("X"))
			{
				return 0.0;
			}
			return fyKe2peMYq.X;
		}
	}

	public double LiftY
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (fyKe2peMYq == null || !fyKe2peMYq.Functions.Contains("Y"))
			{
				return 0.0;
			}
			return fyKe2peMYq.Y;
		}
	}

	public double LiftHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (fyKe2peMYq == null || !fyKe2peMYq.Functions.Contains("Z"))
			{
				return 0.0;
			}
			return fyKe2peMYq.Z;
		}
	}

	public double LiftC
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (fyKe2peMYq == null || !fyKe2peMYq.Functions.Contains("C"))
			{
				return 0.0;
			}
			return fyKe2peMYq.C;
		}
	}

	public double LiftP
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (fyKe2peMYq == null || !fyKe2peMYq.Functions.Contains("P"))
			{
				return 0.0;
			}
			return fyKe2peMYq.P;
		}
	}

	public Posture PalletPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FX5e9poxBH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FX5e9poxBH = fX5e9poxBH;
		}
	}

	public bool? CarryGoods
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xixe6sinhA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			xixe6sinhA = flag;
		}
	}

	public bool TouchGoods
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return OixeJTBA3n.TouchGoods;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVParameter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		x7ye57GMdO = AGV.Sensor.SencerManager.Manager.Devices.OfType<ISteeringCoder>().First();
		GD4elPrc4q = AGV.Sensor.SencerManager.Manager.Devices.OfType<IVelocityDevice>().Last();
		fyKe2peMYq = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IForkDisplacementUtils>().FirstOrDefault();
		OixeJTBA3n = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public Posture AGwe3ja3k0()
	{
		return SeDeXKqObt;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void SwOeOgEbtk(Posture P_0)
	{
		SeDeXKqObt = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void UpdateCarryGoods(bool P_0)
	{
		CarryGoods = P_0;
	}
}
