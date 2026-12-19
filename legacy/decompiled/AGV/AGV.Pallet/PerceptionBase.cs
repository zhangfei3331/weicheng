using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Geometry;
using aOQmUWU27avAeEhtCaK;
using hNVhfoNY7cpAMwaF6Si;
using log4net;

namespace AGV.Pallet;

public abstract class PerceptionBase : Pohew9UJiMhyOZrIVRS
{
	[CompilerGenerated]
	private Posture? yp6y5xhBpa;

	[CompilerGenerated]
	private Posture? cZhyJZumFw;

	[CompilerGenerated]
	private Posture? XmAy2xawGO;

	[CompilerGenerated]
	private string u9xyPwHK5y;

	private double ziry9l9WNv;

	public Posture? ExpectedTargetOdoPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return yp6y5xhBpa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			yp6y5xhBpa = value;
		}
	}

	public Posture? TargetOdoPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return cZhyJZumFw;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			cZhyJZumFw = value;
		}
	}

	public Posture? RelativeTargetPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return XmAy2xawGO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			XmAy2xawGO = value;
		}
	}

	public string DetectPostureMask
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return u9xyPwHK5y;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			u9xyPwHK5y = value;
		}
	}

	public Posture RelativeEndPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (RelativeTargetPosture.HasValue)
			{
				Transform2D transform2D = new Transform2D(Predefine.KxHeEslDxB().LoadPositionX, 0.0, 0.0);
				return (new Transform2D(RelativeTargetPosture.Value) * transform2D.Inverse()).ToPosture();
			}
			return default(Posture);
		}
	}

	public abstract void Config();

	public abstract bool IsCompleted();

	public abstract void Close();

	public abstract void RefreshWithLaserData();

	public abstract void LogError();

	public abstract void Reset();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetupExpectedTargetPosture(Posture end_posture, double target_offset = 0.0)
	{
		ziry9l9WNv = target_offset;
		Transform2D transform2D = new Transform2D(end_posture);
		Transform2D transform2D2 = new Transform2D(App.AGV.kpDb49tlZJ().ArmPosture);
		Transform2D transform2D3 = new Transform2D(App.AGV.kpDb49tlZJ().Odometer);
		Transform2D transform2D4 = new Transform2D(Predefine.KxHeEslDxB().LoadPositionX, 0.0, 0.0);
		Transform2D transform2D5 = transform2D2.Inverse() * transform2D * transform2D4;
		LogManager.GetLogger("AGV").Error($"EndPosture:{transform2D}");
		ExpectedTargetOdoPosture = (transform2D3 * transform2D5).ToPosture();
		TargetOdoPosture = ExpectedTargetOdoPosture;
		RelativeTargetPosture = transform2D5.ToPosture();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ResetPostureMask(string mask = "XYZT")
	{
		ILog logger = LogManager.GetLogger("AGV");
		if (!IsPerceptionResultValid())
		{
			return;
		}
		foreach (char c in mask)
		{
			DetectPostureMask = DetectPostureMask.Replace(c.ToString(), "");
		}
		if (!ExpectedTargetOdoPosture.HasValue || !TargetOdoPosture.HasValue)
		{
			LogManager.GetLogger("AGV").Error("Expected Odo Posture not set");
			TargetOdoPosture = null;
			RelativeTargetPosture = null;
			DetectPostureMask = "";
		}
		else
		{
			Transform2D transform2D = new Transform2D(App.AGV.kpDb49tlZJ().Odometer);
			Transform2D transform2D2 = transform2D.Inverse() * new Transform2D(TargetOdoPosture.Value);
			Transform2D transform2D3 = transform2D.Inverse() * new Transform2D(ExpectedTargetOdoPosture.Value);
			Transform2D transform2D4 = transform2D2.Inverse() * transform2D3;
			Transform2D transform2D5 = new Transform2D(0.0, 0.0, 0.0);
			if (mask.Contains("X"))
			{
				transform2D5.x = transform2D4.x;
			}
			if (mask.Contains("Y"))
			{
				transform2D5.y = transform2D4.y;
			}
			if (mask.Contains("T"))
			{
				transform2D5.theta = transform2D4.theta;
			}
			TargetOdoPosture = (transform2D * transform2D2 * transform2D5).ToPosture();
			RelativeTargetPosture = transform2D2.ToPosture();
			logger.Debug($"[ResetPostureMask] Original RelativeEndPosture:{RelativeEndPosture}");
			RelativeTargetPosture = (transform2D2 * transform2D5).ToPosture();
			logger.Debug($"[ResetPostureMask] Updated RelativeEndPosture:{RelativeEndPosture}");
		}
		logger.Debug("ResetPostureMask.DetectPostureMask:" + DetectPostureMask);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ResetPostureMaskExcept(string mask)
	{
		string text = "";
		string text2 = "XYZT";
		for (int i = 0; i < text2.Length; i++)
		{
			char c = text2[i];
			if (!mask.Contains(c.ToString()))
			{
				text += c;
			}
		}
		ResetPostureMask(text);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool UpdatePostures(Posture target_pos, string mask)
	{
		ILog logger = LogManager.GetLogger("AGV");
		logger.Debug($"Original RelativeEndPosture:{RelativeEndPosture}");
		if (!ExpectedTargetOdoPosture.HasValue)
		{
			logger.Error("Invalid ExpectedTargetOdoPosture or ExpectedRelativeDetectPosture");
			TargetOdoPosture = null;
			RelativeTargetPosture = null;
			return false;
		}
		Transform2D transform2D = new Transform2D(App.AGV.kpDb49tlZJ().Odometer);
		if (!TargetOdoPosture.HasValue || !RelativeTargetPosture.HasValue)
		{
			TargetOdoPosture = ExpectedTargetOdoPosture;
			RelativeTargetPosture = (transform2D.Inverse() * new Transform2D(TargetOdoPosture.Value)).ToPosture();
			logger.Warn("Invalid TargetOdoPosture or RelativeDetectPosture");
		}
		Transform2D transform2D2 = new Transform2D(TargetOdoPosture.Value);
		Transform2D transform2D3 = new Transform2D(ziry9l9WNv, 0.0, 0.0);
		Transform2D transform2D4 = transform2D.Inverse() * transform2D2 * transform2D3.Inverse();
		if (mask.Contains("X"))
		{
			transform2D4.x = target_pos.X;
		}
		if (mask.Contains("Y"))
		{
			transform2D4.y = target_pos.Y;
		}
		if (mask.Contains("T"))
		{
			transform2D4.theta = target_pos.Theata;
		}
		RelativeTargetPosture = (transform2D4 * transform2D3).ToPosture();
		TargetOdoPosture = (transform2D * transform2D4 * transform2D3).ToPosture();
		for (int i = 0; i < mask.Length; i++)
		{
			char value = mask[i];
			if (!Enumerable.Contains(DetectPostureMask, value))
			{
				DetectPostureMask += value;
			}
		}
		logger.Debug($"DetectPostureMask:{DetectPostureMask}, Updated RelativeEndPosture:{RelativeEndPosture}");
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool IsPerceptionResultValid()
	{
		ILog logger = LogManager.GetLogger("AGV");
		if (DetectPostureMask.Count([MethodImpl(MethodImplOptions.NoInlining)] (char o) =>
		{
			return Enumerable.Contains("XYZT", o);
		}) == 0)
		{
			logger.Debug("empty mask:" + DetectPostureMask);
			return false;
		}
		if (!ExpectedTargetOdoPosture.HasValue || !TargetOdoPosture.HasValue || !RelativeTargetPosture.HasValue)
		{
			logger.Debug($"{ExpectedTargetOdoPosture.HasValue},{TargetOdoPosture.HasValue},{RelativeTargetPosture.HasValue}");
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected PerceptionBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		u9xyPwHK5y = "";
		base._002Ector();
	}
}
