using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Device.Sensor.Legacy;
using AGV.Geometry;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class Gyroscope : CoderSencerOf32Bits, IItemsDisplay
{
	private uint MF5yQIbBJ3;

	[CompilerGenerated]
	private int NOOySNTohA;

	[CompilerGenerated]
	private double v67ymTDn9S;

	[CompilerGenerated]
	private GyroscopeFunction EiJyjxpI1C;

	[CompilerGenerated]
	private long ks2yZDKlOY;

	[CompilerGenerated]
	private int xbFy416cOe;

	[CompilerGenerated]
	private bool eI5yTpJXyO;

	[XmlAttribute]
	public int ZeroDrift
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return NOOySNTohA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			NOOySNTohA = value;
		}
	}

	[XmlAttribute]
	public double Magnification
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return v67ymTDn9S;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			v67ymTDn9S = value;
		}
	}

	[XmlAttribute]
	public virtual GyroscopeFunction Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return EiJyjxpI1C;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			EiJyjxpI1C = value;
		}
	}

	public int Degree
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (int)LongDegree;
		}
	}

	[XmlIgnore]
	public long LongDegree
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ks2yZDKlOY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			ks2yZDKlOY = value;
		}
	}

	[XmlIgnore]
	public int Changed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xbFy416cOe;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			xbFy416cOe = value;
		}
	}

	public double RadianChanged
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (double)Changed * Magnification;
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "陀螺仪" + Function;
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = base.Value.ToString();
			array[1] = new Radian((double)LongDegree * Magnification).Value.ToString();
			return array;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return eI5yTpJXyO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			eI5yTpJXyO = value;
		}
	}

	public int ItemsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Gyroscope()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		EiJyjxpI1C = GyroscopeFunction.Z;
		base._002Ector();
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		MF5yQIbBJ3++;
		int value = Value;
		base.Refresh(data, dataSpan);
		Changed = flCyUdhDCc(value);
		if (Degree != 0 || value != 0)
		{
			LongDegree += Changed - ZeroDrift;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int flCyUdhDCc(int P_0)
	{
		int num = aZLycknSNW(Value, P_0);
		if (Math.Abs(new Radian((double)num * Magnification).Value) > 0.1)
		{
			num = 0;
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int aZLycknSNW(int P_0, int P_1)
	{
		return P_0 - P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetZeroDrift()
	{
		return (int)((double)LongDegree * 1.0 / (double)MF5yQIbBJ3) + ZeroDrift;
	}
}
