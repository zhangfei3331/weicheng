using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using AGV.Geometry;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Paths;

public class Path
{
	[CompilerGenerated]
	private sealed class _003CCombins_003Ed__11 : IEnumerable<PathSegment>, IEnumerable, IEnumerator<PathSegment>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private PathSegment _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<Path> paths;

		public IEnumerable<Path> _003C_003E3__paths;

		private IEnumerator<Path> _003C_003E7__wrap1;

		private IEnumerator<PathSegment> _003Cenumerator_003E5__3;

		PathSegment IEnumerator<PathSegment>.Current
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
		public _003CCombins_003Ed__11(int _003C_003E1__state)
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
			if (num == -3 || num == 2)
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
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					Path path = paths.First();
					_003C_003E2__current = path.PathSegments.First();
					_003C_003E1__state = 1;
					return true;
				}
				case 1:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = paths.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_00f1;
				case 2:
					{
						_003C_003E1__state = -3;
						goto IL_00da;
					}
					IL_00f1:
					if (_003C_003E7__wrap1.MoveNext())
					{
						Path current = _003C_003E7__wrap1.Current;
						_003Cenumerator_003E5__3 = current.PathSegments.GetEnumerator();
						_003Cenumerator_003E5__3.MoveNext();
						goto IL_00da;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					return false;
					IL_00da:
					if (_003Cenumerator_003E5__3.MoveNext())
					{
						_003C_003E2__current = _003Cenumerator_003E5__3.Current;
						_003C_003E1__state = 2;
						return true;
					}
					_003Cenumerator_003E5__3 = null;
					goto IL_00f1;
				}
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
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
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
		IEnumerator<PathSegment> IEnumerable<PathSegment>.GetEnumerator()
		{
			_003CCombins_003Ed__11 _003CCombins_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CCombins_003Ed__ = this;
			}
			else
			{
				_003CCombins_003Ed__ = new _003CCombins_003Ed__11(0);
			}
			_003CCombins_003Ed__.paths = _003C_003E3__paths;
			return _003CCombins_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<PathSegment>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetPathSegments_003Ed__12 : IEnumerable<PathSegment>, IEnumerable, IEnumerator<PathSegment>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private PathSegment _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<ISegment> segments;

		public IEnumerable<ISegment> _003C_003E3__segments;

		private IEnumerator<ISegment> _003Cenumerable_003E5__2;

		PathSegment IEnumerator<PathSegment>.Current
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
		public _003CGetPathSegments_003Ed__12(int _003C_003E1__state)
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
			double r;
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cenumerable_003E5__2 = segments.GetEnumerator();
				if (!_003Cenumerable_003E5__2.MoveNext())
				{
					throw new ArgumentException();
				}
				_003C_003E2__current = new PathSegment(_003Cenumerable_003E5__2.Current.Start.X, _003Cenumerable_003E5__2.Current.Start.Y, 0.0);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00af;
			case 2:
				_003C_003E1__state = -1;
				goto IL_0186;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_0186;
				}
				IL_0186:
				if (!_003Cenumerable_003E5__2.MoveNext())
				{
					return false;
				}
				goto IL_00af;
				IL_00af:
				if (!(_003Cenumerable_003E5__2.Current is ArcSegment { Radius: var radius } arcSegment))
				{
					_003C_003E2__current = new PathSegment(_003Cenumerable_003E5__2.Current.End.X, _003Cenumerable_003E5__2.Current.End.Y, 0.0);
					_003C_003E1__state = 2;
					return true;
				}
				r = radius * (double)(arcSegment.Counterclockwise ? 1 : (-1));
				_003C_003E2__current = new PathSegment(_003Cenumerable_003E5__2.Current.End.X, _003Cenumerable_003E5__2.Current.End.Y, r);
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
		IEnumerator<PathSegment> IEnumerable<PathSegment>.GetEnumerator()
		{
			_003CGetPathSegments_003Ed__12 _003CGetPathSegments_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetPathSegments_003Ed__ = this;
			}
			else
			{
				_003CGetPathSegments_003Ed__ = new _003CGetPathSegments_003Ed__12(0);
			}
			_003CGetPathSegments_003Ed__.segments = _003C_003E3__segments;
			return _003CGetPathSegments_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<PathSegment>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private bool CvPlrjMYf;

	[CompilerGenerated]
	private IList<PathSegment> woS19qp0B;

	private IList<ISegment> j3bTQiiKq;

	public bool Forward
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return CvPlrjMYf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			CvPlrjMYf = value;
		}
	}

	public IList<PathSegment> PathSegments
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return woS19qp0B;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			woS19qp0B = value;
		}
	}

	public double Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Segments.Sum([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
			{
				return item.Length;
			});
		}
	}

	public IList<ISegment> Segments
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (j3bTQiiKq == null)
			{
				j3bTQiiKq = GetSegments();
			}
			return j3bTQiiKq;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Path(bool forward, IEnumerable<PathSegment> pathSegments)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		Forward = forward;
		PathSegments = Array.AsReadOnly(pathSegments.ToArray());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Path(IEnumerable<Path> paths)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector(paths.First().Forward, tBrkTwrBF(paths));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Path(bool forward, IEnumerable<ISegment> segments)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector(forward, SbfmYhvIk(segments));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IEnumerable<PathSegment> tBrkTwrBF(IEnumerable<Path> P_0)
	{
		return new _003CCombins_003Ed__11(-2)
		{
			_003C_003E3__paths = P_0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IEnumerable<PathSegment> SbfmYhvIk(IEnumerable<ISegment> P_0)
	{
		return new _003CGetPathSegments_003Ed__12(-2)
		{
			_003C_003E3__segments = P_0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path Parse(string value)
	{
		string[] array = value.Split(new char[1] { ';' });
		if (string.IsNullOrEmpty(array[0]) || (array[0] != "B" && array[0] != "F"))
		{
			throw new FormatException("Path.Forward must be F or B");
		}
		bool forward = array[0] == "F";
		List<PathSegment> list = new List<PathSegment>();
		foreach (string item in array.Skip(1))
		{
			list.Add(PathSegment.Parse(item));
		}
		return new Path(forward, list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool TryParse(string value, out Path path)
	{
		try
		{
			path = Parse(value);
			return true;
		}
		catch
		{
			path = null;
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static double mw6vfDXcA(PathSegment P_0, double P_1, double P_2)
	{
		return (P_0.X - P_1) * (P_0.X - P_1) + (P_0.Y - P_2) * (P_0.Y - P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IList<ISegment> GetSegments()
	{
		List<ISegment> list = new List<ISegment>();
		for (int i = 1; i < PathSegments.Count; i++)
		{
			if (PathSegments[i].R == 0.0)
			{
				list.Add(new LineSegment(PathSegments[i - 1].GetPoint(), PathSegments[i].GetPoint()));
			}
			else
			{
				list.Add(new ArcSegment(PathSegments[i - 1].GetPoint(), PathSegments[i].GetPoint(), PathSegments[i].R));
			}
		}
		return list.AsReadOnly();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Forward ? "F" : "B");
		foreach (PathSegment pathSegment in PathSegments)
		{
			stringBuilder.Append(";");
			stringBuilder.Append(pathSegment.ToString());
		}
		return stringBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CheckLengthOfLastLinesOfBackwardPath(double length)
	{
		if (Forward)
		{
			throw new NotSupportedException("无法处理前进路径");
		}
		if (!(Segments.Last() is LineSegment))
		{
			throw new NotSupportedException("路径最后一段非直线");
		}
		if (GetMergedPath().Segments.Last().Length < length)
		{
			throw new NotSupportedException("路径最后直线过短");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path CutLastLineOfBackwardPath(Path path, double length)
	{
		if (path.Forward)
		{
			throw new NotSupportedException("无法处理前进路径");
		}
		if (!(path.Segments.Last() is LineSegment))
		{
			throw new NotSupportedException("路径最后一段非直线");
		}
		path = path.GetMergedPath();
		ISegment segment = path.Segments.Last();
		double num = segment.Length - length;
		if (num < 0.0)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (num == 0.0)
		{
			List<ISegment> list = new List<ISegment>();
			list.AddRange(path.Segments.Take(path.Segments.Count - 1));
			return new Path(forward: false, list);
		}
		Vector vector = (segment.End - segment.Start) / segment.Length * num;
		Point end = segment.Start + vector;
		ISegment item = new LineSegment(segment.Start, end);
		List<ISegment> list2 = new List<ISegment>();
		list2.AddRange(path.Segments.Take(path.Segments.Count - 1));
		list2.Add(item);
		return new Path(forward: false, list2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Path GetMergedPath()
	{
		List<ISegment> list = new List<ISegment>(Segments);
		while (ty0GyYLQa(list))
		{
		}
		return new Path(Forward, list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool ty0GyYLQa(List<ISegment> P_0)
	{
		for (int i = 1; i < P_0.Count; i++)
		{
			LineSegment lineSegment = P_0[i - 1] as LineSegment;
			LineSegment lineSegment2 = P_0[i] as LineSegment;
			if (lineSegment != null && lineSegment2 != null && lineSegment.EndDirection.CloseWith(lineSegment2.StartDirection, 0.01))
			{
				LineSegment value = new LineSegment(lineSegment.Start, lineSegment2.End);
				P_0[i - 1] = value;
				P_0.RemoveAt(i);
				return true;
			}
		}
		return false;
	}
}
