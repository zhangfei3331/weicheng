using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV;
using g5L695wqDfUkqbXGhN;
using pivYF53qtoLJmq75OR;

namespace AGVMap;

[TypeConverter(typeof(bAckTMWw1iqXTka76U))]
public struct MapPosture
{
	[CompilerGenerated]
	private double DB9buATpqk;

	[CompilerGenerated]
	private double T4MbWbuoEt;

	[CompilerGenerated]
	private double DoBb3drp1A;

	[XmlAttribute]
	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DB9buATpqk;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DB9buATpqk = value;
		}
	}

	[XmlAttribute]
	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return T4MbWbuoEt;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			T4MbWbuoEt = value;
		}
	}

	[XmlAttribute]
	public double Theta
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DoBb3drp1A;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DoBb3drp1A = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapPosture(double x, double y, double theta)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this = default(MapPosture);
		X = x;
		Y = y;
		Theta = theta;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator ==(MapPosture lhs, MapPosture rhs)
	{
		if (Math.Abs(lhs.X - rhs.X) < 0.001 && Math.Abs(lhs.Y - rhs.Y) < 0.001)
		{
			return Math.Abs(lhs.Theta - rhs.Theta) < 0.035;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator !=(MapPosture lhs, MapPosture rhs)
	{
		return !(lhs == rhs);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object obj)
	{
		return this == (MapPosture)obj;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MapPosture Parse(string value)
	{
		string[] array = value.Split(new char[1] { ',' });
		return new MapPosture
		{
			X = double.Parse(array[0]),
			Y = double.Parse(array[1]),
			Theta = double.Parse(array[2])
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return X.ToString("F3") + "," + Y.ToString("F3") + "," + Theta.ToString("F3");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture GetPosture()
	{
		return new Posture(X, Y, Theta);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IList<MapPosture> ParseAll(string value)
	{
		List<MapPosture> list = new List<MapPosture>();
		if (string.IsNullOrEmpty(value))
		{
			return list;
		}
		value = value.Replace("\r\n", ";");
		string[] array = value.Split(new char[1] { ';' });
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != "")
			{
				list.Add(Parse(array[i]));
			}
		}
		return list;
	}
}
