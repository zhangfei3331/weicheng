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

public class PostureSeeker
{
	[CompilerGenerated]
	private sealed class _003CGetPosturesByDistance_003Ed__5 : IEnumerable<Posture>, IEnumerable, IEnumerator<Posture>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private Posture _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Path path;

		public Path _003C_003E3__path;

		private ISegment segment;

		public ISegment _003C_003E3__segment;

		private double step;

		public double _003C_003E3__step;

		private double maxDistance;

		public double _003C_003E3__maxDistance;

		public PostureSeeker _003C_003E4__this;

		private Point point;

		public Point _003C_003E3__point;

		private IList<ISegment> _003Csegments_003E5__2;

		private ISegment _003Cnext_003E5__3;

		private Posture _003Cposture_003E5__4;

		private double _003CtotalMoved_003E5__5;

		private double _003Cmoved_003E5__6;

		private double _003Cdistance_003E5__7;

		Posture IEnumerator<Posture>.Current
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
		public _003CGetPosturesByDistance_003Ed__5(int _003C_003E1__state)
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
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PostureSeeker postureSeeker = _003C_003E4__this;
			ISegment segment;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Csegments_003E5__2 = path.Segments;
				segment = this.segment;
				_003Csegments_003E5__2.IndexOf(segment);
				_003CtotalMoved_003E5__5 = 0.0;
				goto IL_018e;
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				{
					_003C_003E1__state = -1;
					if (_003Cmoved_003E5__6 < _003Cdistance_003E5__7)
					{
						break;
					}
					point = _003Cposture_003E5__4.GetPosition();
					_003CtotalMoved_003E5__5 += _003Cmoved_003E5__6;
					segment = _003Cnext_003E5__3;
					goto IL_018e;
				}
				IL_018e:
				if (_003CtotalMoved_003E5__5 < maxDistance)
				{
					if (_003CtotalMoved_003E5__5 + step > maxDistance)
					{
						_003Cdistance_003E5__7 = maxDistance - _003CtotalMoved_003E5__5;
						_003Cposture_003E5__4 = postureSeeker.kRxr6n1Udw(_003Csegments_003E5__2, segment, point, _003Cdistance_003E5__7, out _003Cnext_003E5__3, out _003Cmoved_003E5__6);
						_003C_003E2__current = postureSeeker.mXerLXisIV(path, _003Cposture_003E5__4);
						_003C_003E1__state = 1;
						return true;
					}
					_003Cdistance_003E5__7 = step;
					_003Cposture_003E5__4 = postureSeeker.kRxr6n1Udw(_003Csegments_003E5__2, segment, point, _003Cdistance_003E5__7, out _003Cnext_003E5__3, out _003Cmoved_003E5__6);
					_003C_003E2__current = postureSeeker.mXerLXisIV(path, _003Cposture_003E5__4);
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			return false;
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
		IEnumerator<Posture> IEnumerable<Posture>.GetEnumerator()
		{
			_003CGetPosturesByDistance_003Ed__5 _003CGetPosturesByDistance_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetPosturesByDistance_003Ed__ = this;
			}
			else
			{
				_003CGetPosturesByDistance_003Ed__ = new _003CGetPosturesByDistance_003Ed__5(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CGetPosturesByDistance_003Ed__.path = _003C_003E3__path;
			_003CGetPosturesByDistance_003Ed__.segment = _003C_003E3__segment;
			_003CGetPosturesByDistance_003Ed__.point = _003C_003E3__point;
			_003CGetPosturesByDistance_003Ed__.maxDistance = _003C_003E3__maxDistance;
			_003CGetPosturesByDistance_003Ed__.step = _003C_003E3__step;
			return _003CGetPosturesByDistance_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Posture>)this).GetEnumerator();
		}
	}

	private PathFinder2 jafrXSnFJ9;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PostureSeeker(double distance, double radian)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		jafrXSnFJ9 = new PathFinder2(distance, (Radian)radian);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetProjectivePoint(Path path, Posture posture, out ISegment segment, out Point point)
	{
		segment = jafrXSnFJ9.FindPosition(posture, path).LastOrDefault();
		if (segment == null)
		{
			if (jafrXSnFJ9.CloseToStart(posture, path))
			{
				point = (segment = path.Segments.First()).Start;
				return true;
			}
			if (jafrXSnFJ9.CloseToEnd(posture, path))
			{
				point = (segment = path.Segments.Last()).End;
				return true;
			}
			point = default(Point);
			return false;
		}
		return segment.TryGetProjectivePoint(posture.GetPosition(), out point);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void GetPostureByDistance(Path path, ISegment segment, Point point, double distance, out Posture furherrPostrue, out double moved)
	{
		ISegment segment2;
		Posture posture = kRxr6n1Udw(path.Segments, segment, point, distance, out segment2, out moved);
		if (!path.Forward)
		{
			posture = posture.Negative();
		}
		furherrPostrue = posture;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Posture kRxr6n1Udw(IList<ISegment> P_0, ISegment P_1, Point P_2, double P_3, out ISegment P_4, out double P_5)
	{
		double lengthBetween = P_1.GetLengthBetween(P_2, P_1.End);
		if (lengthBetween < P_3)
		{
			if (P_0.Last() == P_1)
			{
				P_5 = lengthBetween;
				P_4 = P_1;
				return new Posture(P_1.End.X, P_1.End.Y, P_1.EndDirection.Value);
			}
			int index = P_0.IndexOf(P_1) + 1;
			ISegment segment = P_0[index];
			double num;
			Posture result = kRxr6n1Udw(P_0, segment, segment.Start, P_3 - lengthBetween, out P_4, out num);
			P_5 = lengthBetween + num;
			return result;
		}
		P_5 = P_3;
		Point pointOnSegment = P_1.SeekPoint(P_2, P_3);
		Radian dirctionOfPoint = P_1.GetDirctionOfPoint(pointOnSegment);
		P_4 = P_1;
		return new Posture(pointOnSegment.X, pointOnSegment.Y, dirctionOfPoint.Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<Posture> GetPosturesByDistance(Path path, ISegment segment, Point point, double maxDistance, double step)
	{
		return new _003CGetPosturesByDistance_003Ed__5(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__path = path,
			_003C_003E3__segment = segment,
			_003C_003E3__point = point,
			_003C_003E3__maxDistance = maxDistance,
			_003C_003E3__step = step
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Posture mXerLXisIV(Path P_0, Posture P_1)
	{
		if (P_0.Forward)
		{
			return P_1;
		}
		return P_1.Negative();
	}
}
