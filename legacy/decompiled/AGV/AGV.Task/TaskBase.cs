using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using AGV.Geometry;
using AGV.Paths;
using AGV.Settings;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using hNVhfoNY7cpAMwaF6Si;
using log4net;
using qTUR0vAZBCpqMbKDM97;
using zyHgnYiSJR2i5pIXZtp;

namespace AGV.Task;

[DebuggerDisplay("{TaskId}({TaskType})")]
internal abstract class TaskBase : z3BhX8A7cWWMh32cd5Y
{
	[CompilerGenerated]
	private sealed class _003Cget_CompleteInformations_003Ed__39 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskBase _003C_003E4__this;

		private List<PYmFpJiVRBDqNAbpKkO>.Enumerator _003C_003E7__wrap1;

		private IEnumerator<KeyValuePair<string, string>> _003C_003E7__wrap2;

		KeyValuePair<string, string> IEnumerator<KeyValuePair<string, string>>.Current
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
		public _003Cget_CompleteInformations_003Ed__39(int _003C_003E1__state)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if ((uint)(num - -4) > 1u && num != 1)
			{
				return;
			}
			try
			{
				if (num != -4 && num != 1)
				{
					return;
				}
				try
				{
				}
				finally
				{
					_003C_003Em__Finally2();
				}
			}
			finally
			{
				_003C_003Em__Finally1();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				TaskBase taskBase = _003C_003E4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -4;
					goto IL_00aa;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = taskBase.Pt92gPTDCy.GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_00c7;
				IL_00aa:
				if (_003C_003E7__wrap2.MoveNext())
				{
					KeyValuePair<string, string> current = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally2();
				_003C_003E7__wrap2 = null;
				goto IL_00c7;
				IL_00c7:
				if (_003C_003E7__wrap1.MoveNext())
				{
					PYmFpJiVRBDqNAbpKkO current2 = _003C_003E7__wrap1.Current;
					_003C_003E7__wrap2 = current2.OWXVVPLDayc().GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_00aa;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = default(List<PYmFpJiVRBDqNAbpKkO>.Enumerator);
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
			((IDisposable)_003C_003E7__wrap1/*cast due to .constrained prefix*/).Dispose();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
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
		IEnumerator<KeyValuePair<string, string>> IEnumerable<KeyValuePair<string, string>>.GetEnumerator()
		{
			_003Cget_CompleteInformations_003Ed__39 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_CompleteInformations_003Ed__39(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, string>>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public List<LineSegment> lastLines;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass53_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetPathForPerception_003Eb__2(ISegment item)
		{
			return !lastLines.Contains(item);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass57_0
	{
		public List<LineSegment> lastLines;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass57_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003COffsetPathEnd_003Eb__2(ISegment item)
		{
			return !lastLines.Contains(item);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass58_0
	{
		public ISegment first;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass58_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003COffsetPathStart_003Eb__0(LineSegment item)
		{
			return Math.Abs((item.EndDirection - first.EndDirection).Value) > Math.PI / 4.0;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_0
	{
		public ISegment first;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass62_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003COffsetPathStartY_003Eb__0(LineSegment item)
		{
			return Math.Abs((item.EndDirection - first.EndDirection).Value) > Math.PI / 4.0;
		}
	}

	public static long dHS2ZIv3tl;

	[CompilerGenerated]
	private static EventHandler xcK2dSiIpE;

	public static PostureRegionConfigs<SafetyLaserSetting> qSQ2IPDZl3;

	[CompilerGenerated]
	private List<PYmFpJiVRBDqNAbpKkO> esX2zWfdhr;

	[CompilerGenerated]
	private SpacialInformationReader rCePTA0YEM;

	private int UnfPUCuuVk;

	[CompilerGenerated]
	private bool V6OPAybTWj;

	[CompilerGenerated]
	private bool xA6P8ONa0Y;

	[CompilerGenerated]
	private long rdPPihBeF8;

	private TaskStatus eOjPtnqSPW;

	[CompilerGenerated]
	private bool v5WPNvgDhp;

	private bool NqWPRdUIA2;

	protected static readonly ILog U4yPe6NiYr;

	[JsonIgnore]
	protected List<PYmFpJiVRBDqNAbpKkO> Pt92gPTDCy
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return esX2zWfdhr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			esX2zWfdhr = list;
		}
	}

	public bool Cancelable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return V6OPAybTWj;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			V6OPAybTWj = v6OPAybTWj;
		}
	}

	public long TaskId
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rdPPihBeF8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			rdPPihBeF8 = num;
		}
	}

	[JsonIgnore]
	public IEnumerable<KeyValuePair<string, string>> PNd2KBoNb8
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[IteratorStateMachine(typeof(_003Cget_CompleteInformations_003Ed__39))]
		get
		{
			return new _003Cget_CompleteInformations_003Ed__39(-2)
			{
				_003C_003E4__this = this
			};
		}
	}

	[JsonIgnore]
	public PYmFpJiVRBDqNAbpKkO pZ12SxJGeN
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			int unfPUCuuVk = UnfPUCuuVk;
			if (unfPUCuuVk >= 0 && unfPUCuuVk < Pt92gPTDCy.Count)
			{
				return Pt92gPTDCy[unfPUCuuVk];
			}
			return null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static void oc72FW9kOC(EventHandler P_0)
	{
		EventHandler eventHandler = xcK2dSiIpE;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref xcK2dSiIpE, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static void Ql32nEcTi3(EventHandler P_0)
	{
		EventHandler eventHandler = xcK2dSiIpE;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref xcK2dSiIpE, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public SpacialInformationReader Y9O2fELnNY()
	{
		return rCePTA0YEM;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void Fca2aO1hfw(SpacialInformationReader P_0)
	{
		rCePTA0YEM = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected TaskBase(long P_0, IDictionary<string, string> P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		UnfPUCuuVk = -1;
		base._002Ector();
		TaskId = P_0;
		Fca2aO1hfw(new SpacialInformationReader(P_1));
		Pt92gPTDCy = new List<PYmFpJiVRBDqNAbpKkO>();
		eOjPtnqSPW = TaskStatus.Prepared;
		if (P_0 == dHS2ZIv3tl)
		{
			Cancelable = true;
		}
		else
		{
			Cancelable = Y9O2fELnNY().mcuJgMavr8("Cancelable", _0020: false);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string SPl2lJ2DZ1()
	{
		JObject jObject = new JObject();
		if (TaskId != 0L)
		{
			jObject["TaskId"] = TaskId;
		}
		jObject["Name"] = yErVQzwu9ji();
		foreach (KeyValuePair<string, string> item in Y9O2fELnNY())
		{
			jObject[item.Key] = item.Value;
		}
		return jObject.ToString(Formatting.None);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual string yErVQzwu9ji()
	{
		return "";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool adU2GG0Fps()
	{
		return xA6P8ONa0Y;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void jhO2vaQtjk(bool P_0)
	{
		xA6P8ONa0Y = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public TaskStatus lr9VVvbDeWl()
	{
		return eOjPtnqSPW;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	private void Qlk212bflf(TaskStatus P_0)
	{
		if (eOjPtnqSPW != P_0)
		{
			eOjPtnqSPW = P_0;
			if (!ysG2EHBElG())
			{
				mKA25qDRD7(this);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool ysG2EHBElG()
	{
		return v5WPNvgDhp;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void E8y2ClMNfa(bool P_0)
	{
		v5WPNvgDhp = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void mKA25qDRD7(TaskBase P_0)
	{
		if (xcK2dSiIpE != null)
		{
			xcK2dSiIpE(P_0, EventArgs.Empty);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void s1MVV62bqXN()
	{
		if (UnfPUCuuVk == -1)
		{
			if (U4yPe6NiYr.IsInfoEnabled)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Task ");
				stringBuilder.Append(SPl2lJ2DZ1());
				stringBuilder.Append(" Start.");
				U4yPe6NiYr.Info(stringBuilder.ToString());
			}
			UnfPUCuuVk = 0;
			EHFVVOv3FsG();
		}
		if (NqWPRdUIA2)
		{
			UnfPUCuuVk = Pt92gPTDCy.Count;
		}
		if (UnfPUCuuVk >= Pt92gPTDCy.Count)
		{
			Qlk212bflf(TaskStatus.Completed);
		}
		else if (adU2GG0Fps())
		{
			if (U4yPe6NiYr.IsInfoEnabled)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("Task ");
				stringBuilder2.Append(SPl2lJ2DZ1());
				stringBuilder2.Append(" Cancled.");
				U4yPe6NiYr.Info(stringBuilder2.ToString());
			}
			pZ12SxJGeN.FePVVrEPgoo();
			Qlk212bflf(TaskStatus.Cancled);
			return;
		}
		if (lr9VVvbDeWl() == TaskStatus.Completed)
		{
			GCMVVc4j3oP();
			return;
		}
		Qlk212bflf(TaskStatus.Transacting);
		pZ12SxJGeN.s1MVV62bqXN();
		if (pZ12SxJGeN.aYeVVnH1LAd() == TaskStatus.Completed)
		{
			UnfPUCuuVk++;
			EHFVVOv3FsG();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected bool LOV2JSumtu(out string P_0)
	{
		if (NqWPRdUIA2)
		{
			P_0 = "任务已标记完成,请恢复任务";
			return false;
		}
		P_0 = null;
		NqWPRdUIA2 = true;
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void EHFVVOv3FsG()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void GCMVVc4j3oP()
	{
		if (!U4yPe6NiYr.IsInfoEnabled)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TaskID:");
		stringBuilder.Append(TaskId);
		stringBuilder.Append("{");
		foreach (KeyValuePair<string, string> item in PNd2KBoNb8)
		{
			stringBuilder.Append(item.Key);
			stringBuilder.Append(",");
			stringBuilder.Append(item.Value);
			stringBuilder.Append(";");
		}
		stringBuilder.Append("}");
		U4yPe6NiYr.Info(stringBuilder.ToString());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual bool FePVVrEPgoo()
	{
		Qlk212bflf(TaskStatus.Suspended);
		pZ12SxJGeN?.FePVVrEPgoo();
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Cancel()
	{
		jhO2vaQtjk(_0020: true);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void vkF22g9bTi(PYmFpJiVRBDqNAbpKkO P_0)
	{
		Pt92gPTDCy.Add(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void roP2PdmKad(string P_0)
	{
		if (U4yPe6NiYr.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(P_0);
			U4yPe6NiYr.Info(stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void uWG29E6mC8(string P_0)
	{
		if (U4yPe6NiYr.IsDebugEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(P_0);
			U4yPe6NiYr.Debug(stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Path uKE2XVNGBH(Path P_0, double P_1, double P_2, out double P_3)
	{
		_003C_003Ec__DisplayClass53_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass53_0();
		if (P_0.Forward)
		{
			throw new ArgumentOutOfRangeException("感知路径必须是倒车路径");
		}
		if (!(P_0.Segments.Last() is LineSegment))
		{
			throw new ArgumentOutOfRangeException("感知路径最后一段必须是直线路径");
		}
		CS_0024_003C_003E8__locals4.lastLines = P_0.Segments.Reverse().TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return item is LineSegment;
		}).Reverse()
			.OfType<LineSegment>()
			.ToList();
		double num = CS_0024_003C_003E8__locals4.lastLines.Sum([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
		{
			return item.Length;
		});
		double num2 = num - P_1;
		if (num2 < 0.0)
		{
			num2 = P_2;
		}
		P_3 = num - num2;
		Queue<LineSegment> queue = new Queue<LineSegment>(CS_0024_003C_003E8__locals4.lastLines);
		List<ISegment> list = P_0.Segments.TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return !CS_0024_003C_003E8__locals4.lastLines.Contains(item);
		}).ToList();
		while (num2 > 0.0)
		{
			LineSegment lineSegment = queue.Dequeue();
			if (num2 > lineSegment.Length)
			{
				num2 -= lineSegment.Length;
				list.Add(lineSegment);
				continue;
			}
			Point end = lineSegment.Start + new Vector(num2, lineSegment.EndDirection);
			list.Add(new LineSegment(lineSegment.Start, end));
			break;
		}
		return new Path(forward: false, list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static bool xlI26Rcgh3(Path P_0, double P_1)
	{
		if (P_0.Forward)
		{
			throw new ArgumentOutOfRangeException("路径必须是倒车路径");
		}
		if (!(P_0.Segments.Last() is LineSegment))
		{
			throw new ArgumentOutOfRangeException("路径最后一段必须是直线路径");
		}
		return P_0.Segments.Reverse().TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
		{
			return item is LineSegment;
		}).Reverse()
			.OfType<LineSegment>()
			.ToList()
			.Sum([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
			{
				return item.Length;
			}) >= P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static Path M3b2LdPDbX(Path P_0, double P_1, double P_2)
	{
		if (P_0.Segments.Count != 0)
		{
			Vector vector = new Vector(P_1, P_2);
			if (vector.Length > 1.0)
			{
				throw new ArgumentException("路径平移量过大");
			}
			Vector vector2 = new Vector(1.0, P_0.Segments.Last().EndDirection);
			double num = vector.X * vector2.X + vector.Y * vector2.Y;
			if (Math.Abs(num) < 0.001)
			{
				return P_0;
			}
			if (num < 0.0)
			{
				_003C_003Ec__DisplayClass57_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass57_0();
				CS_0024_003C_003E8__locals4.lastLines = P_0.Segments.Reverse().TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
				{
					return item is LineSegment;
				}).Reverse()
					.OfType<LineSegment>()
					.ToList();
				double num2 = CS_0024_003C_003E8__locals4.lastLines.Sum([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
				{
					return item.Length;
				}) + num;
				if (num2 < 0.0)
				{
					throw new ArgumentOutOfRangeException("最后的直线路径过短");
				}
				Queue<LineSegment> queue = new Queue<LineSegment>(CS_0024_003C_003E8__locals4.lastLines);
				List<ISegment> list = P_0.Segments.TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (ISegment item) =>
				{
					return !CS_0024_003C_003E8__locals4.lastLines.Contains(item);
				}).ToList();
				while (num2 > 0.0)
				{
					LineSegment lineSegment = queue.Dequeue();
					if (num2 > lineSegment.Length)
					{
						num2 -= lineSegment.Length;
						list.Add(lineSegment);
						continue;
					}
					Point end = lineSegment.Start + new Vector(num2, lineSegment.EndDirection);
					list.Add(new LineSegment(lineSegment.Start, end));
					break;
				}
				return new Path(P_0.Forward, list);
			}
			List<ISegment> list2 = new List<ISegment>();
			list2.AddRange(P_0.Segments);
			Point end2 = P_0.Segments.Last().End;
			list2.Add(new LineSegment(end2, end2 + num * vector2));
			return new Path(P_0.Forward, list2);
		}
		throw new ArgumentOutOfRangeException("无效的路径");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static Path ov02xAKaRX(Path P_0, double P_1, double P_2)
	{
		_003C_003Ec__DisplayClass58_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass58_0();
		if (Math.Abs(P_1) < 0.001 && Math.Abs(P_2) < 0.001)
		{
			return P_0;
		}
		Vector vector = new Vector(P_1, P_2);
		if (vector.Length > 1.0)
		{
			throw new ArgumentException("路径平移量过大");
		}
		if (!(P_0.Segments.FirstOrDefault() is LineSegment))
		{
			throw new ArgumentException("路径起点必须是直线");
		}
		CS_0024_003C_003E8__locals3.first = P_0.Segments.First();
		LineSegment lineSegment = P_0.Segments.OfType<LineSegment>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
		{
			return Math.Abs((item.EndDirection - CS_0024_003C_003E8__locals3.first.EndDirection).Value) > Math.PI / 4.0;
		});
		if (lineSegment == null)
		{
			throw new ArgumentException("无法进行路径分解");
		}
		Vector vector2 = h2S2rhMVpx(vector, CS_0024_003C_003E8__locals3.first.EndDirection, lineSegment.EndDirection);
		P_0 = WVP2oUXD3M(P_0, vector2.X);
		return Mbf2DruqU7(P_0, vector2.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static double P4y20o6hpD(Vector P_0)
	{
		return Math.Sqrt(P_0.X * P_0.X + P_0.Y * P_0.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Vector h2S2rhMVpx(Vector P_0, Radian P_1, Radian P_2)
	{
		double x = P4y20o6hpD(P_0) * Math.Sin((P_0.Radian - P_2).Value) / Math.Sin((P_1 - P_2).Value);
		double y = P4y20o6hpD(P_0) * Math.Sin((P_0.Radian - P_1).Value) / Math.Sin((P_2 - P_1).Value);
		return new Vector(x, y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Path WVP2oUXD3M(Path P_0, double P_1)
	{
		ISegment segment = P_0.Segments.First();
		if (Math.Abs(P_1) < 0.001)
		{
			return P_0;
		}
		if (P_1 < 0.0)
		{
			Point start = segment.Start + new Vector(P_1, segment.StartDirection);
			Point start2 = segment.Start;
			List<ISegment> list = new List<ISegment>();
			list.Add(new LineSegment(start, start2));
			list.AddRange(P_0.Segments);
			return new Path(P_0.Forward, list);
		}
		return P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Path Mbf2DruqU7(Path P_0, double P_1)
	{
		_003C_003Ec__DisplayClass62_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass62_0();
		CS_0024_003C_003E8__locals2.first = P_0.Segments.First();
		LineSegment lineSegment = P_0.Segments.OfType<LineSegment>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
		{
			return Math.Abs((item.EndDirection - CS_0024_003C_003E8__locals2.first.EndDirection).Value) > Math.PI / 4.0;
		});
		if (P_1 != 0.0)
		{
			bool flag = false;
			List<ISegment> list = new List<ISegment>();
			List<LineSegment> list2 = new List<LineSegment>();
			bool flag2 = true;
			List<ISegment> list3 = new List<ISegment>();
			foreach (ISegment segment in P_0.Segments)
			{
				if (!flag && segment != lineSegment)
				{
					list.Add(segment);
					continue;
				}
				flag = true;
				if (segment is LineSegment && segment.Length != 0.0 && flag2)
				{
					list2.Add(segment as LineSegment);
					continue;
				}
				flag2 = false;
				list3.Add(segment);
			}
			List<ISegment> list4 = new List<ISegment>();
			Vector vector = new Vector(P_1, lineSegment.EndDirection);
			Transform2D transform2D = new Transform2D(vector.X, vector.Y, 0.0);
			foreach (ISegment item in list)
			{
				list4.Add(transform2D.Transform(item));
			}
			if (P_1 < 0.0)
			{
				Point end = list4.Last().End;
				Point end2 = list2.First().End;
				list4.Add(new LineSegment(end, end2));
				list4.AddRange(list3);
				return new Path(P_0.Forward, list4);
			}
			double num = list2.Sum([MethodImpl(MethodImplOptions.NoInlining)] (LineSegment item) =>
			{
				return item.Length;
			});
			if (P_1 > num)
			{
				throw new ArgumentException("无法进行路径分解,第二部分路径过短");
			}
			double num2 = P_1;
			foreach (LineSegment item2 in list2)
			{
				if (num2 <= 0.0)
				{
					list4.Add(item2);
				}
				else if (num2 < item2.Length)
				{
					Point start = item2.Start + new Vector(num2, item2.EndDirection);
					list4.Add(new LineSegment(start, item2.End));
				}
				num2 -= item2.Length;
			}
			list4.AddRange(list3);
			return new Path(P_0.Forward, list4);
		}
		return P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected Path hSt244Xq06(Path P_0)
	{
		List<ISegment> list = new List<ISegment>();
		foreach (ISegment segment in P_0.Segments)
		{
			if (segment.Length != 0.0)
			{
				list.Add(segment);
			}
		}
		return new Path(P_0.Forward, list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected Path vPV2hQrLnY(Path P_0, double P_1, double P_2)
	{
		if (P_0.Segments.Count != 0)
		{
			Vector vector = new Vector(P_1, P_2);
			if (vector.Length > 1.0)
			{
				throw new ArgumentException("路径平移量过大");
			}
			Vector vector2 = new Vector(1.0, P_0.Segments.First().StartDirection);
			double num = vector.X * vector2.X + vector.Y * vector2.Y;
			vector2 *= num;
			Path path = new Transform2D(vector2.X, vector2.Y, 0.0).Transform(P_0);
			if (Math.Abs(num) < 0.001)
			{
				return path;
			}
			if (num > 0.0)
			{
				List<ISegment> list = new List<ISegment>();
				LineSegment item = new LineSegment(P_0.Segments.First().Start, path.Segments.First().Start);
				list.Add(item);
				list.AddRange(path.Segments);
				return new Path(path.Forward, list);
			}
			return path;
		}
		throw new ArgumentException("无效的路径");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TaskBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		dHS2ZIv3tl = 0L;
		qSQ2IPDZl3 = new PostureRegionConfigs<SafetyLaserSetting>("config\\SafetyLaser.config");
		U4yPe6NiYr = LogManager.GetLogger("AGV");
	}
}
