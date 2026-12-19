using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Device.Sensor.Legacy;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class SteeringCoder : CoderSencerOf32Bits, ISteeringCoder
{
	private static readonly int YJ1UMEsdeR;

	private static readonly int uMaU7xk1qu;

	private static readonly int safUX3Dmhs;

	private int f3fUkv0Up8;

	private bool w45UHWeMsX;

	[CompilerGenerated]
	private int SYNUgPV1Ae;

	[CompilerGenerated]
	private double NCcUaov7Vi;

	[XmlAttribute]
	public int SteeringZero
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SYNUgPV1Ae;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SYNUgPV1Ae = value;
		}
	}

	[XmlAttribute]
	public double Magnification
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return NCcUaov7Vi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			NCcUaov7Vi = value;
		}
	}

	public override int Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (G7AU8K7uMS() && base.Value < uMaU7xk1qu)
			{
				return base.Value + YJ1UMEsdeR;
			}
			return base.Value;
		}
	}

	public double LastRadian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return JdPUFNJPC8(f3fUkv0Up8);
		}
	}

	public double Radian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return JdPUFNJPC8(Value);
		}
	}

	public int Change
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Value - f3fUkv0Up8;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private bool G7AU8K7uMS()
	{
		return SteeringZero > safUX3Dmhs;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SteeringCoder()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		w45UHWeMsX = true;
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		f3fUkv0Up8 = Value;
		base.Refresh(data, dataSpan);
		if (w45UHWeMsX)
		{
			w45UHWeMsX = false;
			f3fUkv0Up8 = Value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double JdPUFNJPC8(int P_0)
	{
		return (double)(P_0 - SteeringZero) * Magnification;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SteeringCoder()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		YJ1UMEsdeR = 67108864;
		uMaU7xk1qu = 100000;
		safUX3Dmhs = YJ1UMEsdeR - uMaU7xk1qu;
	}
}
