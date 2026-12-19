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

public class PathFinder2
{
	[CompilerGenerated]
	private sealed class _003CFindPosition_003Ed__11 : IEnumerable<ISegment>, IEnumerable, IEnumerator<ISegment>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private ISegment _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Posture posture;

		public Posture _003C_003E3__posture;

		public PathFinder2 _003C_003E4__this;

		private bool forward;

		public bool _003C_003E3__forward;

		private IList<ISegment> segments;

		public IList<ISegment> _003C_003E3__segments;

		private Point _003Cpoint_003E5__2;

		private Radian _003Cdirection_003E5__3;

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
		public _003CFindPosition_003Ed__11(int _003C_003E1__state)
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
				PathFinder2 pathFinder = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003Cpoint_003E5__2 = posture.GetPosition();
					_003Cdirection_003E5__3 = pathFinder.G9mr0A8bS4(posture, forward);
					_003C_003E7__wrap3 = segments.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap3.MoveNext())
				{
					ISegment current = _003C_003E7__wrap3.Current;
					if (current.TryGetProjectivePoint(_003Cpoint_003E5__2, out var projectivePoint) && !(projectivePoint.DistanceFrom(_003Cpoint_003E5__2) > pathFinder.Distance) && current.GetDirctionOfPoint(projectivePoint).CloseWith(_003Cdirection_003E5__3, pathFinder.Diff.Value))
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
			_003CFindPosition_003Ed__11 _003CFindPosition_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CFindPosition_003Ed__ = this;
			}
			else
			{
				_003CFindPosition_003Ed__ = new _003CFindPosition_003Ed__11(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CFindPosition_003Ed__.posture = _003C_003E3__posture;
			_003CFindPosition_003Ed__.forward = _003C_003E3__forward;
			_003CFindPosition_003Ed__.segments = _003C_003E3__segments;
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
	private Radian LVDr3TkSed;

	[CompilerGenerated]
	private double w2brUbRuVh;

	public Radian Diff
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LVDr3TkSed;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			LVDr3TkSed = value;
		}
	}

	public double Distance
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return w2brUbRuVh;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			w2brUbRuVh = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PathFinder2(double distance, Radian diff)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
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
	public PathFinder2()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector(0.3, new Radian(0.4));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<ISegment> FindPosition(Posture posture, Path path)
	{
		return FindPosition(posture, path.Forward, path.Segments);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<ISegment> FindPosition(Posture posture, bool forward, IList<ISegment> segments)
	{
		return new _003CFindPosition_003Ed__11(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__posture = posture,
			_003C_003E3__forward = forward,
			_003C_003E3__segments = segments
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CloseToStart(Posture posture, Path path)
	{
		return CloseToStart(posture, path.Forward, path.Segments);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CloseToStart(Posture posture, bool forward, IList<ISegment> segments)
	{
		ISegment segment = segments.First();
		Point start = segment.Start;
		if (new Point(posture.X, posture.Y).DistanceFrom(start) < Distance)
		{
			return Radian.IsClosed(G9mr0A8bS4(posture, forward), segment.StartDirection, Diff.Value);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CloseToEnd(Posture posture, Path path)
	{
		return CloseToEnd(posture, path.Forward, path.Segments);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CloseToEnd(Posture posture, bool forward, IList<ISegment> segments)
	{
		ISegment segment = segments.Last();
		if (new Point(posture.X, posture.Y).DistanceFrom(segment.End) < Distance)
		{
			return Radian.IsClosed(G9mr0A8bS4(posture, forward), segment.EndDirection, Diff.Value);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Radian G9mr0A8bS4(Posture P_0, bool P_1)
	{
		return (Radian)P_0.Theata + (P_1 ? 0.0 : Math.PI);
	}
}
