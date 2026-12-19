using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Geometry;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

public class MotionPathFinder
{
	[CompilerGenerated]
	private sealed class _003CFindDirectionalPosition_003Ed__14 : IEnumerable<ISegment>, IEnumerable, IEnumerator<ISegment>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private ISegment _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Posture posture;

		public Posture _003C_003E3__posture;

		private IList<ISegment> directional_segments;

		public IList<ISegment> _003C_003E3__directional_segments;

		public MotionPathFinder _003C_003E4__this;

		private Point _003Cposition_003E5__2;

		private double _003Ctheata_003E5__3;

		private IEnumerator<ISegment> _003C_003E7__wrap3;

		ISegment IEnumerator<ISegment>.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		public _003CFindDirectionalPosition_003Ed__14(int _003C_003E1__state)
		{
			VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Thread.CurrentThread.ManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				MotionPathFinder motionPathFinder = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003Cposition_003E5__2 = new Point(posture.X, posture.Y);
					_003Ctheata_003E5__3 = posture.Theata;
					_003C_003E7__wrap3 = directional_segments.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap3.MoveNext())
				{
					ISegment current = _003C_003E7__wrap3.Current;
					Radian radian;
					if (current is LineSegment)
					{
						if (!motionPathFinder.xiGEZjSF8h(current as LineSegment, _003Cposition_003E5__2))
						{
							continue;
						}
						radian = motionPathFinder.eSiEV0Ju9m(current as LineSegment, _003Cposition_003E5__2);
					}
					else if (current is ArcSegment)
					{
						if (!motionPathFinder.BaQE4UqdmG(current as ArcSegment, _003Cposition_003E5__2))
						{
							continue;
						}
						ArcSegment arcSegment = current as ArcSegment;
						radian = motionPathFinder.IA4ELu6mYM(arcSegment, _003Cposition_003E5__2);
					}
					else
					{
						if (!(current is SplineSegment) || !motionPathFinder.yBtEmrR71u(current as SplineSegment, _003Cposition_003E5__2))
						{
							continue;
						}
						SplineSegment splineSegment = current as SplineSegment;
						radian = motionPathFinder.H0aEzu978F(splineSegment, _003Cposition_003E5__2);
					}
					if (Math.Abs(((Radian)(radian.Value - _003Ctheata_003E5__3)).Value) <= motionPathFinder.Diff.Value && Math.Abs(current.DistanceFrom(new Point(posture.X, posture.Y))) <= motionPathFinder.Distance)
					{
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap3 = null;
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<ISegment> IEnumerable<ISegment>.GetEnumerator()
		{
			_003CFindDirectionalPosition_003Ed__14 _003CFindDirectionalPosition_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CFindDirectionalPosition_003Ed__ = this;
			}
			else
			{
				_003CFindDirectionalPosition_003Ed__ = new _003CFindDirectionalPosition_003Ed__14(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CFindDirectionalPosition_003Ed__.posture = _003C_003E3__posture;
			_003CFindDirectionalPosition_003Ed__.directional_segments = _003C_003E3__directional_segments;
			return _003CFindDirectionalPosition_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ISegment>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private Radian jyXlJio3Sp;

	[CompilerGenerated]
	private double MOoldrLmCJ;

	private double af4lEoyGkn;

	public Radian Diff
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return jyXlJio3Sp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			jyXlJio3Sp = value;
		}
	}

	public double Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return MOoldrLmCJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			MOoldrLmCJ = value;
		}
	}

	public double Allowance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return af4lEoyGkn;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (af4lEoyGkn >= 0.0)
			{
				af4lEoyGkn = value;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MotionPathFinder(double distance, Radian diff)
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		af4lEoyGkn = 0.2;
		base._002Ector();
		if (distance < 0.0)
		{
			throw new ArgumentException("distance must bigger then 0");
		}
		if (diff.Value < 0.0)
		{
			throw new ArgumentException("diff must bigger then 0");
		}
		Diff = diff;
		Distance = distance;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MotionPathFinder()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		this._002Ector(0.3, new Radian(0.4));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<ISegment> FindDirectionalPosition(Posture posture, IList<ISegment> directional_segments)
	{
		return new _003CFindDirectionalPosition_003Ed__14(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__posture = posture,
			_003C_003E3__directional_segments = directional_segments
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool BaQE4UqdmG(ArcSegment P_0, Point P_1)
	{
		Vector vector = P_0.Start - P_0.Center;
		Vector vector2 = P_0.End - P_0.Center;
		Vector vector3 = P_1 - P_0.Center;
		double num = Vector.RadianBetween(vector, vector3);
		double num2 = Vector.RadianBetween(vector3, vector2);
		double num3 = Vector.RadianBetween(vector, vector2);
		double num4 = Allowance / P_0.Radius;
		if (!(num < num4))
		{
			return Math.Abs(num3 - num - num2) < 1E-05;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool yBtEmrR71u(SplineSegment P_0, Point P_1)
	{
		Point point = P_0.Start - new Vector(1.0, P_0.StartDirection) * Allowance;
		if (Math.Abs(((P_1 - point).Radian - P_0.StartDirection).Value) > Math.PI / 2.0)
		{
			return false;
		}
		if (Math.Abs(((P_1 - P_0.End).Radian - P_0.EndDirection).Value) < Math.PI / 2.0)
		{
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool xiGEZjSF8h(LineSegment P_0, Point P_1)
	{
		Point point = P_0.Start - new Vector(1.0, P_0.StartDirection) * Allowance;
		if ((P_1 - point) * (P_0.End - point) >= 0.0)
		{
			return (P_1 - P_0.End) * (point - P_0.End) >= 0.0;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Radian eSiEV0Ju9m(LineSegment P_0, Point P_1)
	{
		return P_0.EndDirection;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Radian IA4ELu6mYM(ArcSegment P_0, Point P_1)
	{
		return (P_1 - P_0.Center).Radian + Math.PI / 2.0 * (double)(P_0.Counterclockwise ? 1 : (-1));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Radian H0aEzu978F(SplineSegment P_0, Point P_1)
	{
		return (Radian)P_0.ReferenceOrientation(P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CloseDirectionalEnd(Posture posture, IList<ISegment> directional_segments)
	{
		Point end = directional_segments.Last().End;
		return new Point(posture.X, posture.Y).DistanceFrom(end) < Distance;
	}
}
