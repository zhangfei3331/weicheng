using System;
using System.Collections.Generic;
using AGV.Geometry;
using AGV.Paths;

namespace AGV.PathCorrecter;

internal class CorrectPallet
{
	private Path _path;

	private List<ISegment> _ListSegments = new List<ISegment>();

	public CorrectPallet(Path path)
	{
		_path = path;
	}

	private double[] VectorMinus(double[] vector1, double[] vector2)
	{
		return new double[3]
		{
			vector1[0] - vector2[0],
			vector1[1] - vector2[2],
			vector2[2] - vector2[2]
		};
	}

	private double[] VectorCross(double[] vector1, double[] vector2)
	{
		return new double[3]
		{
			vector1[1] * vector2[2] - vector1[2] * vector2[1],
			vector1[2] * vector2[0] - vector1[0] * vector2[2],
			vector1[0] * vector2[1] - vector1[1] * vector2[0]
		};
	}

	private double[] getVerticalVector(Point startPoint, Point endPoint)
	{
		double[] array = new double[2];
		double[] vector = new double[3] { startPoint.X, startPoint.Y, 0.0 };
		double[] vector2 = new double[3] { endPoint.X, endPoint.Y, 0.0 };
		double[] vector3 = VectorMinus(vector2, vector);
		double[] vector4 = new double[3] { 0.0, 0.0, 1.0 };
		double[] array2 = VectorCross(vector3, vector4);
		array[0] = array2[0] / Math.Sqrt(Math.Pow(array2[0], 2.0) + Math.Pow(array2[1], 2.0));
		array[1] = array2[1] / Math.Sqrt(Math.Pow(array2[0], 2.0) + Math.Pow(array2[1], 2.0));
		return array;
	}

	private bool rootOfQuadraticEquation(double a, double b, double c, out double x1, out double x2)
	{
		double num = Math.Pow(b, 2.0) - 4.0 * a * c;
		if (num < 0.0)
		{
			x1 = 0.0;
			x2 = 0.0;
			return false;
		}
		x1 = (0.0 - b + Math.Sqrt(num)) / (2.0 * a);
		x2 = (0.0 - b - Math.Sqrt(num)) / (2.0 * a);
		return true;
	}

	private double VectorNorm(Vector vec)
	{
		return Math.Sqrt(Math.Pow(vec.X, 2.0) + Math.Pow(vec.Y, 2.0));
	}

	private Posture GetLastPoint(Posture PalletPostue)
	{
		double batteryToWheel = AGVDefine.BatteryToWheel;
		double num = batteryToWheel + PalletPostue.X + (0.0 - batteryToWheel) * Math.Cos(PalletPostue.Theata);
		double num2 = 0.0 + PalletPostue.Y + (0.0 - batteryToWheel) * Math.Sin(PalletPostue.Theata);
		double theata = PalletPostue.Theata;
		double num3 = _ListSegments[_ListSegments.Count - 1].EndDirection.Value + Math.PI;
		double x = _ListSegments[_ListSegments.Count - 1].End.X;
		double y = _ListSegments[_ListSegments.Count - 1].End.Y;
		double x2 = Math.Cos(num3) * ((0.0 - num) * Math.Cos(theata) - num2 * Math.Sin(theata)) - Math.Sin(num3) * (num * Math.Sin(theata) - num2 * Math.Cos(theata)) + x;
		double y2 = Math.Sin(num3) * ((0.0 - num) * Math.Cos(theata) - num2 * Math.Sin(theata)) + Math.Cos(num3) * (num * Math.Sin(theata) - num2 * Math.Cos(theata)) + y;
		return new Posture(x2, y2, num3 - theata - Math.PI);
	}

	private Point GetSecondLastPoint(Posture PalletPostue)
	{
		double num = 0.792;
		double num2 = num + PalletPostue.X + (0.0 - num) * Math.Cos(PalletPostue.Theata);
		double num3 = 0.0 + PalletPostue.Y + (0.0 - num) * Math.Sin(PalletPostue.Theata);
		double theata = PalletPostue.Theata;
		double num4 = _ListSegments[_ListSegments.Count - 1].EndDirection.Value + Math.PI;
		double x = _ListSegments[_ListSegments.Count - 1].Start.X;
		double y = _ListSegments[_ListSegments.Count - 1].Start.Y;
		double x2 = Math.Cos(num4) * ((0.0 - num2) * Math.Cos(theata) - num3 * Math.Sin(theata)) - Math.Sin(num4) * (num2 * Math.Sin(theata) - num3 * Math.Cos(theata)) + x;
		double y2 = Math.Sin(num4) * ((0.0 - num2) * Math.Cos(theata) - num3 * Math.Sin(theata)) + Math.Cos(num4) * (num2 * Math.Sin(theata) - num3 * Math.Cos(theata)) + y;
		return new Point(x2, y2);
	}

	private bool CutLastCurve()
	{
		if (!(_ListSegments[_ListSegments.Count - 1] is LineSegment))
		{
			return false;
		}
		if (_ListSegments[_ListSegments.Count - 1].Length < AGVDefine.LengthOfShelf + 0.1)
		{
			return false;
		}
		double num = _ListSegments[_ListSegments.Count - 1].Start.X + (_ListSegments[_ListSegments.Count - 1].Length - AGVDefine.LengthOfShelf) * new Vector(1.0, _ListSegments[_ListSegments.Count - 1].StartDirection).X;
		double num2 = _ListSegments[_ListSegments.Count - 1].Start.Y + (_ListSegments[_ListSegments.Count - 1].Length - AGVDefine.LengthOfShelf) * new Vector(1.0, _ListSegments[_ListSegments.Count - 1].StartDirection).Y;
		LineSegment item = new LineSegment(_ListSegments[_ListSegments.Count - 1].Start, new Point(num, num2));
		double x = num + AGVDefine.LengthOfShelf * new Vector(1.0, _ListSegments[_ListSegments.Count - 1].StartDirection).X;
		double y = num2 + AGVDefine.LengthOfShelf * new Vector(1.0, _ListSegments[_ListSegments.Count - 1].StartDirection).Y;
		LineSegment item2 = new LineSegment(new Point(num, num2), new Point(x, y));
		_ListSegments.RemoveAt(_ListSegments.Count - 1);
		_ListSegments.Add(item);
		_ListSegments.Add(item2);
		return true;
	}

	private bool FitLastCurve(Posture palletPosture)
	{
		Posture lastPoint = GetLastPoint(palletPosture);
		Point point = new Point(lastPoint.X, lastPoint.Y);
		Point secondLastPoint = GetSecondLastPoint(palletPosture);
		Vector vector = secondLastPoint - point;
		Vector vector2 = new Vector(1.0, new Radian(lastPoint.Theata));
		double num = Math.Abs(Vector.RadianBetween(vector, vector2));
		double value = _ListSegments[_ListSegments.Count - 1].EndDirection.Value;
		Vector vector3 = new Vector(1.0, new Radian(value));
		Vector vector4 = new Vector(1.0, new Radian(lastPoint.Theata));
		double num2 = vector3.X * vector4.Y - vector3.Y * vector4.X;
		num2 = Math.Asin(num2 / Math.Sqrt(Math.Pow(vector3.X, 2.0) + Math.Pow(vector3.Y, 2.0)) / Math.Sqrt(Math.Pow(vector3.X, 2.0) + Math.Pow(vector3.Y, 2.0)));
		if (Math.Abs(num) < Math.PI / 2.0)
		{
			return false;
		}
		num -= Math.PI / 2.0;
		if (Math.Cos(num) < 0.001)
		{
			num += 0.001;
		}
		double num3 = Math.Abs(point.DistanceFrom(secondLastPoint) / 2.0 / Math.Cos(num));
		num3 = ((num2 < 0.0) ? (0.0 - num3) : num3);
		if (num3 != 0.0)
		{
			ArcSegment item = new ArcSegment(secondLastPoint, point, num3);
			_ListSegments.RemoveAt(_ListSegments.Count - 1);
			_ListSegments.Add(item);
		}
		else if (num3 == 0.0)
		{
			LineSegment item2 = new LineSegment(secondLastPoint, point);
			_ListSegments.RemoveAt(_ListSegments.Count - 1);
			_ListSegments.Add(item2);
		}
		return true;
	}

	private bool FitSecondLastCurve()
	{
		Posture pointA = new Posture(_ListSegments[_ListSegments.Count - 2].Start.X, _ListSegments[_ListSegments.Count - 2].Start.Y, _ListSegments[_ListSegments.Count - 2].StartDirection.Value);
		Posture pointB = new Posture(_ListSegments[_ListSegments.Count - 1].Start.X, _ListSegments[_ListSegments.Count - 1].Start.Y, _ListSegments[_ListSegments.Count - 1].StartDirection.Value);
		if (CreateSCurve(pointA, pointB, out var curveA, out var curveB))
		{
			_ListSegments[_ListSegments.Count - 2] = curveA;
			_ListSegments.Insert(_ListSegments.Count - 1, curveB);
		}
		else
		{
			LineSegment value = new LineSegment(new Point(pointA.X, pointA.Y), new Point(pointB.X, pointB.Y));
			_ListSegments[_ListSegments.Count - 2] = value;
		}
		return true;
	}

	private bool FitSecondThirdLastCurveL()
	{
		if (_ListSegments.Count < 3)
		{
			return false;
		}
		LineSegment value = new LineSegment(new Point(_ListSegments[_ListSegments.Count - 1].Start.X + _ListSegments[_ListSegments.Count - 2].Length * new Vector(1.0, new Radian(_ListSegments[_ListSegments.Count - 1].StartDirection.Value + Math.PI)).X, _ListSegments[_ListSegments.Count - 1].Start.Y + _ListSegments[_ListSegments.Count - 2].Length * new Vector(1.0, new Radian(_ListSegments[_ListSegments.Count - 1].StartDirection.Value + Math.PI)).Y), _ListSegments[_ListSegments.Count - 1].Start);
		_ListSegments[_ListSegments.Count - 2] = value;
		double d = Math.Abs(_ListSegments[_ListSegments.Count - 3].StartDirection.Value + Math.PI - _ListSegments[_ListSegments.Count - 2].EndDirection.Value);
		double num = _ListSegments[_ListSegments.Count - 2].DistanceFrom(_ListSegments[_ListSegments.Count - 3].Start) / (1.0 + Math.Cos(d));
		d = new Radian(_ListSegments[_ListSegments.Count - 2].EndDirection.Value - _ListSegments[_ListSegments.Count - 3].StartDirection.Value).Value;
		Point point2;
		Vector vector;
		if (d > 0.0)
		{
			vector = new Vector(1.0, new Radian(_ListSegments[_ListSegments.Count - 3].StartDirection.Value + Math.PI / 2.0));
			Point point = new Point(_ListSegments[_ListSegments.Count - 3].Start.X + num * vector.X, _ListSegments[_ListSegments.Count - 3].Start.Y + num * vector.Y);
			vector = new Vector(1.0, new Radian(_ListSegments[_ListSegments.Count - 2].EndDirection.Value - Math.PI / 2.0));
			point2 = new Point(point.X + num * vector.X, point.Y + num * vector.Y);
		}
		else
		{
			vector = new Vector(1.0, new Radian(_ListSegments[_ListSegments.Count - 3].StartDirection.Value - Math.PI / 2.0));
			Point point3 = new Point(_ListSegments[_ListSegments.Count - 3].Start.X + num * vector.X, _ListSegments[_ListSegments.Count - 3].Start.Y + num * vector.Y);
			vector = new Vector(1.0, new Radian(_ListSegments[_ListSegments.Count - 2].EndDirection.Value + Math.PI / 2.0));
			point2 = new Point(point3.X + num * vector.X, point3.Y + num * vector.Y);
		}
		if (point2.DistanceFrom(_ListSegments[_ListSegments.Count - 2].End) < 0.001)
		{
			return false;
		}
		vector = _ListSegments[_ListSegments.Count - 2].End - point2;
		double value2 = new Radian(_ListSegments[_ListSegments.Count - 2].EndDirection.Value - vector.Radian.Value).Value;
		if (value2 > Math.PI / 2.0 || value2 < -Math.PI / 2.0)
		{
			return false;
		}
		_ListSegments[_ListSegments.Count - 2] = new LineSegment(point2, _ListSegments[_ListSegments.Count - 2].End);
		if (d > 0.0)
		{
			_ListSegments[_ListSegments.Count - 3] = new ArcSegment(_ListSegments[_ListSegments.Count - 3].Start, point2, num);
		}
		else
		{
			_ListSegments[_ListSegments.Count - 3] = new ArcSegment(_ListSegments[_ListSegments.Count - 3].Start, point2, 0.0 - num);
		}
		return true;
	}

	private bool FitSecondThirdLastCurveS()
	{
		if (_ListSegments.Count < 3)
		{
			return false;
		}
		Posture pointA = new Posture(_ListSegments[_ListSegments.Count - 3].Start.X, _ListSegments[_ListSegments.Count - 3].Start.Y, _ListSegments[_ListSegments.Count - 3].StartDirection.Value);
		Posture pointB = new Posture(_ListSegments[_ListSegments.Count - 2].End.X, _ListSegments[_ListSegments.Count - 2].End.Y, _ListSegments[_ListSegments.Count - 2].EndDirection.Value);
		CreateSCurve(pointA, pointB, out var curveA, out var curveB);
		_ListSegments[_ListSegments.Count - 3] = curveA;
		_ListSegments[_ListSegments.Count - 2] = curveB;
		return true;
	}

	private int JugeSCurveDirection(Posture pointA, Posture pointB)
	{
		Radian radian = new Radian(((new Point(pointB.X, pointB.Y) - new Point(pointA.X, pointA.Y)).Radian.Value - pointA.Theata) * 2.0 + pointA.Theata);
		Radian radian2 = new Radian(radian.Value - pointB.Theata);
		if (radian2.Value > 0.0)
		{
			return 1;
		}
		if (radian2.Value < 0.0)
		{
			return -1;
		}
		return 0;
	}

	private bool CreateSCurve(Posture pointA, Posture pointB, out ArcSegment curveA, out ArcSegment curveB)
	{
		double num = 0.0;
		Vector vector = new Vector(1.0, new Radian(pointA.Theata + Math.PI / 2.0));
		Vector vector2 = new Vector(1.0, new Radian(pointB.Theata - Math.PI / 2.0));
		double num2 = pointB.X - pointA.X;
		double num3 = pointB.Y - pointA.Y;
		double num4 = vector2.X - vector.X;
		double num5 = vector2.Y - vector.Y;
		double num6 = Math.Pow(num4, 2.0) + Math.Pow(num5, 2.0) - 4.0;
		double num7 = 2.0 * (num2 * num4 + num3 * num5);
		double num8 = Math.Pow(num2, 2.0) + Math.Pow(num3, 2.0);
		double num9 = Math.Pow(num7, 2.0) - 4.0 * num6 * num8;
		if (num9 < 0.0)
		{
			curveA = new ArcSegment(new Posture(pointA.X, pointA.Y, pointA.Theata), new Posture(pointA.X + num2 / 2.0, pointA.Y + num3 / 2.0, pointA.Theata));
			curveB = new ArcSegment(new Posture(pointA.X + num2 / 2.0, pointA.Y + num3 / 2.0, pointA.Theata), new Posture(pointB.X, pointB.Y, pointA.Theata));
			return false;
		}
		double num10 = (0.0 - num7 + Math.Pow(num9, 0.5)) / 2.0 / num6;
		double num11 = (0.0 - num7 - Math.Pow(num9, 0.5)) / 2.0 / num6;
		Point point = new Point(pointA.X + num10 * vector.X, pointA.Y + num10 * vector.Y);
		Point point2 = new Point(pointB.X + num10 * vector2.X, pointB.Y + num10 * vector2.Y);
		Point point3 = new Point(pointA.X + num11 * vector.X, pointA.Y + num11 * vector.Y);
		Point point4 = new Point(pointB.X + num11 * vector2.X, pointB.Y + num11 * vector2.Y);
		Point point5 = new Point((point.X + point2.X) / 2.0, (point.Y + point2.Y) / 2.0);
		Point point6 = new Point((point3.X + point4.X) / 2.0, (point3.Y + point4.Y) / 2.0);
		Vector vector3 = new Vector(pointA.X, pointA.Y) - new Vector(point.X, point.Y);
		Vector vector4 = new Vector(point5.X, point5.Y) - new Vector(point.X, point.Y);
		Vector vector5 = new Vector(point5.X, point5.Y) - new Vector(point2.X, point2.Y);
		Vector vector6 = new Vector(pointB.X, pointB.Y) - new Vector(point2.X, point2.Y);
		Vector vector7 = new Vector(pointA.X, pointA.Y) - new Vector(point3.X, point3.Y);
		Vector vector8 = new Vector(point6.X, point6.Y) - new Vector(point3.X, point3.Y);
		Vector vector9 = new Vector(point6.X, point6.Y) - new Vector(point4.X, point4.Y);
		Vector vector10 = new Vector(pointB.X, pointB.Y) - new Vector(point4.X, point4.Y);
		double num12 = Math.Abs(Vector.RadianBetween(vector3, vector4));
		double num13 = Math.Abs(Vector.RadianBetween(vector5, vector6));
		double num14 = Math.Abs(Vector.RadianBetween(vector7, vector8));
		double num15 = Math.Abs(Vector.RadianBetween(vector9, vector10));
		double num16 = Math.Abs(num12 * num10) + Math.Abs(num13 * num10);
		double num17 = Math.Abs(num14 * num11) + Math.Abs(num15 * num11);
		if (num16 > num17)
		{
			num = num11;
		}
		else if (num16 < num17)
		{
			num = num10;
		}
		if (num != 0.0)
		{
			Point point7 = new Point(pointA.X + num * vector.X, pointA.Y + num * vector.Y);
			Point point8 = new Point(pointB.X + num * vector2.X, pointB.Y + num * vector2.Y);
			Point point9 = new Point((point7.X + point8.X) / 2.0, (point7.Y + point8.Y) / 2.0);
			curveA = new ArcSegment(new Point(pointA.X, pointA.Y), point9, num);
			curveB = new ArcSegment(point9, new Point(pointB.X, pointB.Y), 0.0 - num);
			return true;
		}
		curveA = new ArcSegment(new Posture(pointA.X, pointA.Y, pointA.Theata), new Posture(pointA.X + num2 / 2.0, pointA.Y + num3 / 2.0, pointA.Theata));
		curveB = new ArcSegment(new Posture(pointA.X + num2 / 2.0, pointA.Y + num3 / 2.0, pointA.Theata), new Posture(pointB.X, pointB.Y, pointA.Theata));
		return false;
	}

	public Path GetCorrectPath(Posture palletPosture)
	{
		_ListSegments.AddRange(_path.Segments);
		if (!CutLastCurve())
		{
			return _path;
		}
		if (!FitLastCurve(palletPosture))
		{
			return _path;
		}
		if (_ListSegments[_ListSegments.Count - 2].Length > 1.0)
		{
			if (!FitSecondLastCurve())
			{
				return _path;
			}
		}
		else if (!FitSecondThirdLastCurveL() && !FitSecondThirdLastCurveS())
		{
			return _path;
		}
		return new Path(forward: false, _ListSegments);
	}
}
