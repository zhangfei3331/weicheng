using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class HandleMove : SimpleDataSensor, IItemsDisplay, IHandleMove
{
	[CompilerGenerated]
	private double gNUyVfm8PW;

	[CompilerGenerated]
	private double SIJyDcw1Zg;

	[XmlAttribute]
	public double MaxForwardVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gNUyVfm8PW;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gNUyVfm8PW = value;
		}
	}

	[XmlAttribute]
	public double MaxBackwardVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SIJyDcw1Zg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SIJyDcw1Zg = value;
		}
	}

	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			double realValue = base.RealValue;
			if (realValue > Math.Abs(MaxForwardVelocity))
			{
				return Math.Abs(MaxForwardVelocity);
			}
			if (realValue < 0.0 - Math.Abs(MaxBackwardVelocity))
			{
				return 0.0 - Math.Abs(MaxBackwardVelocity);
			}
			return realValue;
		}
	}

	public override string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "手柄行驶速度";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HandleMove()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		MaxForwardVelocity = double.NaN;
		MaxBackwardVelocity = double.NaN;
		base.DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		if (MaxForwardVelocity == double.NaN)
		{
			MaxForwardVelocity = 1.5;
		}
		if (MaxBackwardVelocity == double.NaN)
		{
			MaxBackwardVelocity = 1.0;
		}
		if (MaxForwardVelocity <= 0.1)
		{
			throw new ArgumentException("MaxForwardVelocity of HandleMove Sencer must big than 0.1");
		}
		if (Math.Abs(MaxBackwardVelocity) <= 0.1)
		{
			throw new ArgumentException("MaxBackwardVelocity of HandleMove Sencer must big than 0.1");
		}
	}
}
