using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Xml.Serialization;
using fNXDmvufUqKek4a9Wk;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

[TypeConverter(typeof(SyMgmLJDOAy5lgg7Pt))]
public struct MapPoint
{
	public const double Tolerance = 0.001;

	private double mL6bH95qDf;

	private double AkqbSbXGhN;

	[XmlAttribute]
	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return mL6bH95qDf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			mL6bH95qDf = Math.Round(value, 3);
		}
	}

	[XmlAttribute]
	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return AkqbSbXGhN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			AkqbSbXGhN = Math.Round(value, 3);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapPoint(double x, double y)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this = default(MapPoint);
		X = x;
		Y = y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator ==(MapPoint lhs, MapPoint rhs)
	{
		if (Math.Abs(lhs.X - rhs.X) < 0.001)
		{
			return Math.Abs(lhs.Y - rhs.Y) < 0.001;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator !=(MapPoint lhs, MapPoint rhs)
	{
		return !(lhs == rhs);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object obj)
	{
		return this == (MapPoint)obj;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapPoint(Point p)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this = default(MapPoint);
		X = ((Point)(ref p)).X;
		Y = ((Point)(ref p)).Y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MapPoint Parse(string value)
	{
		string[] array = value.Split(new char[1] { ',' });
		return new MapPoint
		{
			X = double.Parse(array[0]),
			Y = double.Parse(array[1])
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ObservableCollection<MapPoint> PointsParse(string value)
	{
		ObservableCollection<MapPoint> observableCollection = new ObservableCollection<MapPoint>();
		value = value.Replace("\r\n", ";");
		string[] array = value.Split(new char[1] { ';' });
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length != 0)
			{
				observableCollection.Add(Parse(array[i]));
			}
		}
		return observableCollection;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return $"{X:F3},{Y:F3}";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double MapptDist(MapPoint a, MapPoint b)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		return GeometryUtils.PtDist(new Point(a.X, a.Y), new Point(b.X, b.Y));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapPoint Offset(MapPoint offset)
	{
		return new MapPoint(X + offset.X, Y + offset.Y);
	}
}
