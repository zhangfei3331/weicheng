using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.Pallet;
using F9KB2NUSoVWOhWQ1qTU;
using W6PRBNUpnyZqijG0HwO;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectForGet : TaskStepBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__18 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepDetectForGet _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__18(int _003C_003E1__state)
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
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			TaskStepDetectForGet taskStepDetectForGet = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.JFSJGHm2xC, taskStepDetectForGet.ogZWGyQOnC.HasFlag((ggjFDfUVdG53gBm95wm)1).ToString());
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.NXiJv49LlY, taskStepDetectForGet.ogZWGyQOnC.HasFlag((ggjFDfUVdG53gBm95wm)2).ToString());
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				return false;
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
		IEnumerator<KeyValuePair<string, string>> IEnumerable<KeyValuePair<string, string>>.GetEnumerator()
		{
			_003CGetCompleteInformations_003Ed__18 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__18(0)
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

	private LElDxDUat41b1jx5Tp4 q8lWQZqtEo;

	private ggjFDfUVdG53gBm95wm ogZWGyQOnC;

	[CompilerGenerated]
	private int j08WvgkYE1;

	private DateTime kg8WMSthXV;

	[CompilerGenerated]
	private double xKsWsKG27t;

	private Posture fikW1gdYNd;

	private double KnUWEMS36s;

	private int fXuWCA8Bes;

	public int PalletTypeID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return j08WvgkYE1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			j08WvgkYE1 = num;
		}
	}

	public double MaxDetectionTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xKsWsKG27t;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xKsWsKG27t = num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectForGet(Posture P_0, double P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		PalletTypeID = -1;
		fikW1gdYNd = P_0;
		KnUWEMS36s = P_1;
		q8lWQZqtEo = LiftPerceptionFunction.LiftPerception;
		MaxDetectionTime = Predefine.KxHeEslDxB().MaxDetectionTime;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectForGet";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Reset();
		fXuWCA8Bes = 0;
		kg8WMSthXV = DateTime.Now;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if ((DateTime.Now - kg8WMSthXV).TotalSeconds > MaxDetectionTime)
		{
			if (Predefine.KxHeEslDxB().BreakdownIfNoPalletDetected)
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748775, Emergency.Unrecoverable));
			}
			else
			{
				UHShoAX75m();
			}
		}
		q8lWQZqtEo.RefreshWithLaserData();
		if (!q8lWQZqtEo.IsCompleted())
		{
			return;
		}
		ogZWGyQOnC = q8lWQZqtEo.ugCVQdNIV7Q();
		if (ogZWGyQOnC.HasFlag((ggjFDfUVdG53gBm95wm)1) && ogZWGyQOnC.HasFlag((ggjFDfUVdG53gBm95wm)2))
		{
			UHShoAX75m();
		}
		else if (fXuWCA8Bes < 10)
		{
			fXuWCA8Bes++;
			Reset();
		}
		else if (Predefine.KxHeEslDxB().BreakdownIfNoPalletDetected)
		{
			if (!ogZWGyQOnC.HasFlag((ggjFDfUVdG53gBm95wm)1))
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748774, Emergency.Unrecoverable));
			}
			if (!ogZWGyQOnC.HasFlag((ggjFDfUVdG53gBm95wm)2))
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37748775, Emergency.Unrecoverable));
			}
		}
		else
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__18))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__18(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture N2PWgW2GIF()
	{
		return q8lWQZqtEo.enHVQlWK6HA();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		q8lWQZqtEo.Reset();
		q8lWQZqtEo.gbbVQJOsgjt(fikW1gdYNd, KnUWEMS36s, PalletTypeID);
	}
}
