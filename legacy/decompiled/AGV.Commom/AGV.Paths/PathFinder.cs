using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Geometry;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Paths;

public class PathFinder
{
	[CompilerGenerated]
	private sealed class _003CFindPosition_003Ed__14 : IEnumerable<ISegment>, IEnumerable, IEnumerator<ISegment>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private ISegment _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Posture posture;

		public Posture _003C_003E3__posture;

		private Path path;

		public Path _003C_003E3__path;

		private double length;

		public double _003C_003E3__length;

		public PathFinder _003C_003E4__this;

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
		public _003CFindPosition_003Ed__14(int _003C_003E1__state)
		{
			KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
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
				PathFinder pathFinder = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003Cposition_003E5__2 = new Point(posture.X, posture.Y);
					_003Ctheata_003E5__3 = posture.Theata;
					_003C_003E7__wrap3 = path.Segments.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap3.MoveNext())
				{
					ISegment current = _003C_003E7__wrap3.Current;
					ISegment equivalenceSegment = current.GetEquivalenceSegment(length);
					Radian radian;
					if (equivalenceSegment is LineSegment)
					{
						if (!pathFinder.stvWld2k2(equivalenceSegment as LineSegment, _003Cposition_003E5__2))
						{
							continue;
						}
						radian = pathFinder.E5q9nUeZU(equivalenceSegment as LineSegment, _003Cposition_003E5__2);
					}
					else
					{
						if (!pathFinder.pOiBFQadY(equivalenceSegment as ArcSegment, _003Cposition_003E5__2))
						{
							continue;
						}
						ArcSegment arcSegment = equivalenceSegment as ArcSegment;
						radian = pathFinder.jmfH04wJI(arcSegment, _003Cposition_003E5__2) - Math.Sinh(length / arcSegment.SignedRadius);
					}
					if (Math.Abs(((Radian)(radian.Value - _003Ctheata_003E5__3)).Value) <= pathFinder.Diff.Value && equivalenceSegment.DistanceFrom(new Point(posture.X, posture.Y)) <= pathFinder.Distance)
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
			_003CFindPosition_003Ed__14 _003CFindPosition_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CFindPosition_003Ed__ = this;
			}
			else
			{
				_003CFindPosition_003Ed__ = new _003CFindPosition_003Ed__14(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CFindPosition_003Ed__.posture = _003C_003E3__posture;
			_003CFindPosition_003Ed__.length = _003C_003E3__length;
			_003CFindPosition_003Ed__.path = _003C_003E3__path;
			return _003CFindPosition_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ISegment>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private Radian KDRrr8bJwx;

	[CompilerGenerated]
	private double yZgreENHxd;

	private double h9rrNDVt0Q;

	public Radian Diff
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KDRrr8bJwx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			KDRrr8bJwx = value;
		}
	}

	public double Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return yZgreENHxd;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			yZgreENHxd = value;
		}
	}

	public double Allowance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return h9rrNDVt0Q;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (value >= 0.0)
			{
				h9rrNDVt0Q = value;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PathFinder(double distance, Radian diff)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		h9rrNDVt0Q = 0.2;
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
	public PathFinder()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector(0.3, new Radian(0.4));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<ISegment> FindPosition(Posture posture, double length, Path path)
	{
		return new _003CFindPosition_003Ed__14(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__posture = posture,
			_003C_003E3__length = length,
			_003C_003E3__path = path
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Radian jmfH04wJI(ArcSegment P_0, Point P_1)
	{
		return (P_1 - P_0.Center).Radian + Math.PI / 2.0 * (double)(P_0.Counterclockwise ? 1 : (-1));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool pOiBFQadY(ArcSegment P_0, Point P_1)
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
	private bool stvWld2k2(LineSegment P_0, Point P_1)
	{
		Point point = P_0.Start - new Vector(1.0, P_0.StartDirection) * Allowance;
		if ((P_1 - point) * (P_0.End - point) >= 0.0)
		{
			return (P_1 - P_0.End) * (point - P_0.End) >= 0.0;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Radian E5q9nUeZU(LineSegment P_0, Point P_1)
	{
		return P_0.EndDirection;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CloseEnd(Posture posture, double length, Path path)
	{
		ISegment equivalenceSegment = path.Segments.Last().GetEquivalenceSegment(length);
		Point end = equivalenceSegment.End;
		if (new Point(posture.X, posture.Y).DistanceFrom(end) < Distance)
		{
			return Math.Abs(((Radian)posture.Theata - equivalenceSegment.EndDirection).Value) < Diff.Value;
		}
		return false;
	}
}
