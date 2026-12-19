using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class HandleDevice : SimpleDataSensor, IItemsDisplay
{
	[CompilerGenerated]
	private double a2yzgX9wK;

	[CompilerGenerated]
	private double cXuJNTa7CO;

	[CompilerGenerated]
	private ForkChannel LrQJJGPfN2;

	[XmlAttribute]
	public double MaxVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return a2yzgX9wK;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			a2yzgX9wK = value;
		}
	}

	[XmlAttribute]
	public double MinVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return cXuJNTa7CO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			cXuJNTa7CO = value;
		}
	}

	[XmlAttribute]
	public virtual ForkChannel Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LrQJJGPfN2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			LrQJJGPfN2 = value;
		}
	}

	public double Velocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			double realValue = base.RealValue;
			if (realValue > MaxVelocity)
			{
				return MaxVelocity;
			}
			if (realValue < MinVelocity)
			{
				return MinVelocity;
			}
			return realValue;
		}
	}

	public override string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Function switch
			{
				ForkChannel.X => "手柄货叉前后", 
				ForkChannel.Y => "手柄货叉左右", 
				ForkChannel.Z => "手柄货叉上下", 
				ForkChannel.P => "手柄货叉俯仰", 
				ForkChannel.C => "手柄货叉夹抱", 
				_ => throw new NotSupportedException(Function.ToString()), 
			};
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public HandleDevice()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		base.DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		if (MaxVelocity == 0.0 && MinVelocity == 0.0)
		{
			throw new ArgumentException("miss config for MaxVelocity or MinVelocity");
		}
	}
}
