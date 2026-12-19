using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Xml.Serialization;
using fNXDmvufUqKek4a9Wk;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

[TypeConverter(typeof(SyMgmLJDOAy5lgg7Pt))]
public struct PolyonEdge
{
	[CompilerGenerated]
	private double KYGbgTn2M9;

	[CompilerGenerated]
	private double s46boiR5yx;

	[XmlAttribute]
	public double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KYGbgTn2M9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			KYGbgTn2M9 = value;
		}
	}

	[XmlAttribute]
	public double Angle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return s46boiR5yx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			s46boiR5yx = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PolyonEdge(double length, double angle)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this = default(PolyonEdge);
		Length = length;
		Angle = angle;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator ==(PolyonEdge lhs, PolyonEdge rhs)
	{
		if (lhs.Length == rhs.Length)
		{
			return lhs.Angle == rhs.Angle;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator !=(PolyonEdge lhs, PolyonEdge rhs)
	{
		return !(lhs == rhs);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object obj)
	{
		return this == (PolyonEdge)obj;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PolyonEdge(Point p)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this = default(PolyonEdge);
		Length = ((Point)(ref p)).X;
		Angle = ((Point)(ref p)).Y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static PolyonEdge Parse(string value)
	{
		string[] array = value.Split(new char[1] { ',' });
		return new PolyonEdge
		{
			Length = double.Parse(array[0]),
			Angle = double.Parse(array[1])
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ObservableCollection<PolyonEdge> EdgesParse(string value)
	{
		ObservableCollection<PolyonEdge> observableCollection = new ObservableCollection<PolyonEdge>();
		value = value.Replace("\r\n", "*");
		string[] array = value.Split(new char[1] { '*' });
		for (int i = 0; i < array.Length; i++)
		{
			observableCollection.Add(Parse(array[i]));
		}
		return observableCollection;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return Length.ToString("F3") + "," + Angle.ToString("F3");
	}
}
