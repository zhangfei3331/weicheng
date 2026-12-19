using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AGV.Pallet;
using MyTLUWUsxXmGnjAX6up;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectStorage : TaskStepForNotMoveBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__12 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepDetectStorage _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__12(int _003C_003E1__state)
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
			TaskStepDetectStorage taskStepDetectStorage = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (taskStepDetectStorage.zpt0WNbN1k > -1)
				{
					_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.ooxJCL3CcA, "true");
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.ooxJCL3CcA, "false");
				_003C_003E1__state = 3;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.qysJu14AEL, "0");
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.qysJu14AEL, "-1");
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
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
		IEnumerator<KeyValuePair<string, string>> IEnumerable<KeyValuePair<string, string>>.GetEnumerator()
		{
			_003CGetCompleteInformations_003Ed__12 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__12(0)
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

	private dZYoGQUMWRQX69ajyXf yaQ0hbWDmD;

	private int zpt0WNbN1k;

	private int f2E0YEFaoR;

	[CompilerGenerated]
	private int uuU0g2se2V;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public int BHa0oNsAnN()
	{
		return uuU0g2se2V;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void m040DhblHl(int P_0)
	{
		uuU0g2se2V = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectStorage()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		yaQ0hbWDmD = LiftPerceptionFunction.LiftPerception;
		m040DhblHl(-1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectRackExist";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		yaQ0hbWDmD.RefreshWithLaserData();
		if (!yaQ0hbWDmD.IsCompleted())
		{
			return;
		}
		zpt0WNbN1k = yaQ0hbWDmD.BMXVQS5cPtZ();
		if (zpt0WNbN1k > -1)
		{
			UHShoAX75m();
			return;
		}
		f2E0YEFaoR++;
		if (f2E0YEFaoR > 3)
		{
			UHShoAX75m();
		}
		else
		{
			Reset();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		yaQ0hbWDmD.Reset();
		yaQ0hbWDmD.ULvVQEo7eHt(BHa0oNsAnN());
		zpt0WNbN1k = -1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__12))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__12(-2)
		{
			_003C_003E4__this = this
		};
	}
}
