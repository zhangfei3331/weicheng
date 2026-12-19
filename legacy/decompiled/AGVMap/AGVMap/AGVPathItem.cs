using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Serialization;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public struct AGVPathItem
{
	private double UO7Wpars5;

	private double i4j3Eypf4;

	private double H4tVnuFNo;

	[XmlAttribute]
	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return UO7Wpars5;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			UO7Wpars5 = Math.Round(value, 3);
		}
	}

	[XmlAttribute]
	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return i4j3Eypf4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			i4j3Eypf4 = Math.Round(value, 3);
		}
	}

	[XmlAttribute]
	public double R
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return H4tVnuFNo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			H4tVnuFNo = Math.Round(value, 3);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVPathItem(double x, double y, double r)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this = default(AGVPathItem);
		X = x;
		Y = y;
		R = r;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static AGVPathItem Parse(string value)
	{
		string[] array = value.Split(new char[1] { ',' });
		return new AGVPathItem
		{
			X = double.Parse(array[0]),
			Y = double.Parse(array[1]),
			R = double.Parse(array[2])
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ObservableCollection<AGVPathItem> PathItemsParse(string value)
	{
		ObservableCollection<AGVPathItem> observableCollection = new ObservableCollection<AGVPathItem>();
		value = value.Replace("\r\n", ";");
		value = value.TrimEnd(new char[1] { ';' });
		string[] array = value.Split(new char[1] { ';' });
		for (int i = 0; i < array.Length; i++)
		{
			observableCollection.Add(Parse(array[i]));
		}
		return observableCollection;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ObservableCollection<AGVPathItem> PathItemsParse2(string value)
	{
		ObservableCollection<AGVPathItem> observableCollection = new ObservableCollection<AGVPathItem>();
		value = value.Replace("\r\n", ";");
		value = value.TrimEnd(new char[1] { ';' });
		string[] array = value.Split(new char[1] { ';' });
		foreach (string text in array)
		{
			if (!text.Contains("B") && !text.Contains("F"))
			{
				observableCollection.Add(Parse(text));
			}
		}
		return observableCollection;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(X.ToString("F3"));
		stringBuilder.Append(",");
		stringBuilder.Append(Y.ToString("F3"));
		stringBuilder.Append(",");
		stringBuilder.Append(R.ToString("F3"));
		return stringBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator ==(AGVPathItem lhs, AGVPathItem rhs)
	{
		if (Math.Abs(lhs.X - rhs.X) < 0.001 && Math.Abs(lhs.Y - rhs.Y) < 0.001)
		{
			return Math.Abs(lhs.R - rhs.R) < 0.001;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator !=(AGVPathItem lhs, AGVPathItem rhs)
	{
		return !(lhs == rhs);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object obj)
	{
		return this == (AGVPathItem)obj;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double CalculateAngle(AGVPathItem pathItem1, AGVPathItem pathItem2)
	{
		double x = pathItem1.X - pathItem2.X;
		return Math.Atan2(pathItem1.Y - pathItem2.Y, x);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double CalculateDistance(AGVPathItem pathItem1, AGVPathItem pathItem2)
	{
		return Math.Sqrt(Math.Pow(Math.Abs(pathItem1.Y - pathItem2.Y), 2.0) + Math.Pow(Math.Abs(pathItem1.X - pathItem2.X), 2.0));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapPoint GetPosition()
	{
		return new MapPoint
		{
			X = X,
			Y = Y
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool PositionCloseWith(AGVPathItem other)
	{
		if (Math.Abs(X - other.X) < 0.001)
		{
			return Math.Abs(Y - other.Y) < 0.001;
		}
		return false;
	}
}
