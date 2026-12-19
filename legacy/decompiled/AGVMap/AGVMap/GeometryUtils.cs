using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public static class GeometryUtils
{
	[CompilerGenerated]
	private sealed class _003CGeneratePtsOnLine_003Ed__10 : IEnumerable<Point>, IEnumerable, IEnumerator<Point>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private Point _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private double stepsize;

		public double _003C_003E3__stepsize;

		private Point start;

		public Point _003C_003E3__start;

		private Point end;

		public Point _003C_003E3__end;

		private Point _003Ccurrent_003E5__2;

		private Point _003Cnewnode_003E5__3;

		Point IEnumerator<Point>.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				return _003C_003E2__current;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		public _003CGeneratePtsOnLine_003Ed__10(int _003C_003E1__state)
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (stepsize <= 0.0)
				{
					throw new ArgumentException("stepsize must be +ve!");
				}
				_003Ccurrent_003E5__2 = start;
				_003C_003E2__current = start;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00d2;
			case 2:
				_003C_003E1__state = -1;
				_003Ccurrent_003E5__2 = _003Cnewnode_003E5__3;
				_003Cnewnode_003E5__3 = default(Point);
				goto IL_00d2;
			case 3:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_00d2:
				if (PtDist(_003Ccurrent_003E5__2, end) > stepsize)
				{
					_003Cnewnode_003E5__3 = PointOnTheWayOfLine(_003Ccurrent_003E5__2, end, stepsize);
					_003C_003E2__current = _003Cnewnode_003E5__3;
					_003C_003E1__state = 2;
					return true;
				}
				_003C_003E2__current = end;
				_003C_003E1__state = 3;
				return true;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<Point> IEnumerable<Point>.GetEnumerator()
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			_003CGeneratePtsOnLine_003Ed__10 _003CGeneratePtsOnLine_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGeneratePtsOnLine_003Ed__ = this;
			}
			else
			{
				_003CGeneratePtsOnLine_003Ed__ = new _003CGeneratePtsOnLine_003Ed__10(0);
			}
			_003CGeneratePtsOnLine_003Ed__.start = _003C_003E3__start;
			_003CGeneratePtsOnLine_003Ed__.end = _003C_003E3__end;
			_003CGeneratePtsOnLine_003Ed__.stepsize = _003C_003E3__stepsize;
			return _003CGeneratePtsOnLine_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Point>)this).GetEnumerator();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IntersectTest(IList<Point> pointsA, IList<Point> pointsB)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (pointsA.Count() != pointsB.Count())
		{
			throw new ArgumentException("Size of two list not the same!");
		}
		for (int i = 0; i < pointsA.Count; i++)
		{
			Point p = pointsA[i];
			Point q = pointsA[(i + 1) % pointsA.Count];
			for (int j = 0; j < pointsB.Count; j++)
			{
				if (doIntersect(p, q, pointsB[j], pointsB[(j + 1) % pointsB.Count]))
				{
					return true;
				}
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool onSegment(Point p, Point q, Point r, double tolerance = 0.001)
	{
		if (tolerance <= 0.0)
		{
			throw new ArgumentException("tolerance must be +ve!");
		}
		double num = Math.Sqrt(Math.Pow(((Point)(ref p)).X - ((Point)(ref r)).X, 2.0) + Math.Pow(((Point)(ref p)).Y - ((Point)(ref r)).Y, 2.0));
		double num2 = Math.Sqrt(Math.Pow(((Point)(ref p)).X - ((Point)(ref q)).X, 2.0) + Math.Pow(((Point)(ref p)).Y - ((Point)(ref q)).Y, 2.0));
		double num3 = Math.Sqrt(Math.Pow(((Point)(ref q)).X - ((Point)(ref r)).X, 2.0) + Math.Pow(((Point)(ref q)).Y - ((Point)(ref r)).Y, 2.0));
		if (!(Math.Abs(num - num2 - num3) < tolerance))
		{
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int YGN2yay2J(Point P_0, Point P_1, Point P_2)
	{
		double num = (((Point)(ref P_1)).Y - ((Point)(ref P_0)).Y) * (((Point)(ref P_2)).X - ((Point)(ref P_1)).X) - (((Point)(ref P_1)).X - ((Point)(ref P_0)).X) * (((Point)(ref P_2)).Y - ((Point)(ref P_1)).Y);
		if (num == 0.0)
		{
			return 0;
		}
		if (!(num > 0.0))
		{
			return 2;
		}
		return 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool doIntersect(Point p1, Point q1, Point p2, Point q2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		int num = YGN2yay2J(p1, q1, p2);
		int num2 = YGN2yay2J(p1, q1, q2);
		int num3 = YGN2yay2J(p2, q2, p1);
		int num4 = YGN2yay2J(p2, q2, q1);
		if (num != num2 && num3 != num4)
		{
			return true;
		}
		if (num == 0 && onSegment(p1, p2, q1))
		{
			return true;
		}
		if (num2 == 0 && onSegment(p1, q2, q1))
		{
			return true;
		}
		if (num3 == 0 && onSegment(p2, p1, q2))
		{
			return true;
		}
		if (num4 == 0 && onSegment(p2, q1, q2))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool ContainTest(IList<Point> polygon, Point p)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (polygon.Count < 3)
		{
			throw new ArgumentException("polygon must have at least 3 pts!");
		}
		Point q = default(Point);
		((Point)(ref q))._002Ector(double.MaxValue, ((Point)(ref p)).Y);
		int num = 0;
		int num2 = 0;
		do
		{
			int num3 = (num2 + 1) % polygon.Count;
			if (doIntersect(polygon[num2], polygon[num3], p, q))
			{
				if (YGN2yay2J(polygon[num2], p, polygon[num3]) == 0)
				{
					return onSegment(polygon[num2], p, polygon[num3]);
				}
				num++;
			}
			num2 = num3;
		}
		while (num2 != 0);
		return (num & 1) == 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double Dist_Pt_To_Line(Point _curr, Point _prev, Point p)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return Dist_Pt_To_Line_With_Pt(_curr, _prev, p).Item1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Tuple<double, Point> Dist_Pt_To_Line_With_Pt(Point _curr, Point _prev, Point p)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		double num = ((Point)(ref p)).X - ((Point)(ref _prev)).X;
		double num2 = ((Point)(ref p)).Y - ((Point)(ref _prev)).Y;
		double num3 = ((Point)(ref _curr)).X - ((Point)(ref _prev)).X;
		double num4 = ((Point)(ref _curr)).Y - ((Point)(ref _prev)).Y;
		Point item = default(Point);
		double num5 = num * num3 + num2 * num4;
		double num6 = num3 * num3 + num4 * num4;
		double num7 = -1.0;
		if (num6 != 0.0)
		{
			num7 = num5 / num6;
		}
		if (num7 < 0.0 || num7 > 1.0)
		{
			return new Tuple<double, Point>(-1.0, item);
		}
		double num8 = ((Point)(ref _prev)).X + num7 * num3;
		double num9 = ((Point)(ref _prev)).Y + num7 * num4;
		double num10 = ((Point)(ref p)).X - num8;
		double num11 = ((Point)(ref p)).Y - num9;
		((Point)(ref item))._002Ector(num8, num9);
		return new Tuple<double, Point>(Math.Sqrt(num10 * num10 + num11 * num11), item);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double AngleDiff(double angle1, double angle2)
	{
		double num = (angle2 - angle1 + Math.PI) % (Math.PI * 2.0) - Math.PI;
		if (!(num < -Math.PI))
		{
			return Math.Abs(num);
		}
		return Math.Abs(num + Math.PI * 2.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double AngleBetweenTwoVector(Point vec1, Point vec2)
	{
		double num = ((Point)(ref vec1)).X * ((Point)(ref vec2)).X + ((Point)(ref vec1)).Y * ((Point)(ref vec2)).Y;
		double num2 = Math.Sqrt((Math.Pow(((Point)(ref vec1)).X, 2.0) + Math.Pow(((Point)(ref vec1)).Y, 2.0)) * (Math.Pow(((Point)(ref vec2)).X, 2.0) + Math.Pow(((Point)(ref vec2)).Y, 2.0)));
		return Math.Acos(num / num2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Point PointOnTheWayOfLine(Point start, Point end, double dist)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		double num = PtDist(start, end);
		if (num == 0.0)
		{
			throw new ArgumentException("Start and end point are the same!");
		}
		double num2 = dist / num;
		return new Point((((Point)(ref end)).X - ((Point)(ref start)).X) * num2 + ((Point)(ref start)).X, (((Point)(ref end)).Y - ((Point)(ref start)).Y) * num2 + ((Point)(ref start)).Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGeneratePtsOnLine_003Ed__10))]
	public static IEnumerable<Point> GeneratePtsOnLine(Point start, Point end, double stepsize)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new _003CGeneratePtsOnLine_003Ed__10(-2)
		{
			_003C_003E3__start = start,
			_003C_003E3__end = end,
			_003C_003E3__stepsize = stepsize
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Tuple<double, double> Line_To_Polar_Coord(Point a, Point b)
	{
		double num3;
		double item;
		if (Math.Abs(((Point)(ref b)).X - ((Point)(ref a)).X) > 1E-10)
		{
			double num = (((Point)(ref b)).Y - ((Point)(ref a)).Y) / (((Point)(ref b)).X - ((Point)(ref a)).X);
			double num2 = ((Point)(ref b)).Y - num * ((Point)(ref b)).X;
			num3 = Math.Atan(-1.0 / num);
			item = num2 * Math.Sin(num3);
		}
		else
		{
			num3 = 0.0;
			item = ((Point)(ref b)).X;
		}
		return new Tuple<double, double>(num3, item);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double PtDist(Point a, Point b)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Point.Subtract(a, b);
		return ((Vector)(ref val)).Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int OrientationOfTri(Point a, Point b, Point c)
	{
		double num = (((Point)(ref b)).X - ((Point)(ref a)).X) * (((Point)(ref b)).Y + ((Point)(ref a)).Y);
		double num2 = (((Point)(ref c)).X - ((Point)(ref b)).X) * (((Point)(ref c)).Y + ((Point)(ref b)).Y);
		double num3 = (((Point)(ref a)).X - ((Point)(ref c)).X) * (((Point)(ref a)).Y + ((Point)(ref c)).Y);
		return Math.Sign(num + num2 + num3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool DetectCollisions(FrameworkElement rect1, FrameworkElement rect2)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (rect1 is Line && rect2 is Line)
		{
			Line val = (Line)(object)((rect1 is Line) ? rect1 : null);
			Line val2 = (Line)(object)((rect2 is Line) ? rect2 : null);
			Point p = new Point(val.X1, val.Y1);
			Point q = default(Point);
			((Point)(ref q))._002Ector(val.X2, val.Y2);
			Point p2 = default(Point);
			((Point)(ref p2))._002Ector(val2.X1, val2.Y1);
			Point q2 = default(Point);
			((Point)(ref q2))._002Ector(val2.X2, val2.Y2);
			return doIntersect(p, q, p2, q2);
		}
		Rect val3 = default(Rect);
		((Rect)(ref val3))._002Ector(Canvas.GetLeft((UIElement)(object)rect1), Canvas.GetTop((UIElement)(object)rect1), rect1.ActualWidth, rect1.ActualHeight);
		Rect val4 = default(Rect);
		((Rect)(ref val4))._002Ector(Canvas.GetLeft((UIElement)(object)rect2), Canvas.GetTop((UIElement)(object)rect2), rect2.ActualWidth, rect2.ActualHeight);
		return ((Rect)(ref val3)).IntersectsWith(val4);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double EgdeAngle(MapPoint point1, MapPoint point2)
	{
		double x = point2.X - point1.X;
		return Math.Atan2(point2.Y - point1.Y, x);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double Angle2Rad(this double degree)
	{
		return degree * Math.PI / 180.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double Rad2Angle(this double rad)
	{
		return rad * 180.0 / Math.PI;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double Round2PI(this double rad)
	{
		while (rad > Math.PI * 2.0)
		{
			rad -= Math.PI * 2.0;
		}
		while (rad < Math.PI * -2.0)
		{
			rad += Math.PI * 2.0;
		}
		return rad;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IList<Point> CreateRectangle(double x, double y, double width, double height)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		return (IList<Point>)(object)new Point[4]
		{
			new Point(x, y),
			new Point(x + width, y),
			new Point(x + width, y + height),
			new Point(x, y + height)
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IList<Point> CreateRectangle(string value)
	{
		string[] array = value.Split(new char[1] { ',' });
		return CreateRectangle(double.Parse(array[0]), double.Parse(array[1]), double.Parse(array[2]), double.Parse(array[3]));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IList<Point> ParsePolygon(string value)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (value[0] == 'R')
		{
			string[] array = value.Substring(1).Split(new char[1] { ',' });
			return CreateRectangle(double.Parse(array[0]), double.Parse(array[1]), double.Parse(array[2]), double.Parse(array[3]));
		}
		List<Point> list = new List<Point>();
		string[] array2 = value.Split(new char[1] { ';' });
		foreach (string text in array2)
		{
			list.Add(Point.Parse(text));
		}
		return list;
	}
}
