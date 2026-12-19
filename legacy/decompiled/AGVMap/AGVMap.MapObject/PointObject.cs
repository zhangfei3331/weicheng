using System.Runtime.CompilerServices;
using System.Windows;
using System.Xml.Serialization;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public abstract class PointObject : MapObjectBase, IPointObject
{
	protected double _angle;

	protected double _markheight;

	protected int _marksize;

	protected MapPoint _position;

	[XmlAttribute]
	public double Angle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _angle;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (_angle != value)
			{
				_angle = value;
				OnPropertyChanged("Angle", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public double MarkHeight
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _markheight;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (_markheight != value)
			{
				_markheight = value;
				OnPropertyChanged("MarkHeight(m)", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public int MarkSize
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _marksize;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (_marksize != value)
			{
				_marksize = value;
				OnPropertyChanged("MarkSize(mm)", refreshNeeded: true);
			}
		}
	}

	[XmlElement]
	public MapPoint Position
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return _position;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (_position != value)
			{
				_position = value;
				OnPropertyChanged("Position(m)", refreshNeeded: true);
			}
		}
	}

	public override string Description
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Position.ToString();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected PointObject(int objectId, ObjectType objectType)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, objectType);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetPointQuiet(MapPoint position, double angle)
	{
		_position = position;
		_angle = angle;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetPointQuiet1(double markheight, int marksize)
	{
		_markheight = markheight;
		_marksize = marksize;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetPointQuiet2(int marksize)
	{
		_marksize = marksize;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Move(Point offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Position = Position.Offset(offset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool ObjectinRect(Rect range)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		return ((Rect)(ref range)).Contains(new Point(Position.X, Position.Y));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void CopyValueFromOther(MapObjectBase other)
	{
		PointObject pointObject = other as PointObject;
		_angle = pointObject._angle;
		_position = pointObject._position;
		base.CopyValueFromOther(other);
	}
}
