using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Pallet;
using MyTLUWUsxXmGnjAX6up;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepDetectPellet : TaskStepForNotMoveBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__17 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepDetectPellet _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__17(int _003C_003E1__state)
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
			TaskStepDetectPellet taskStepDetectPellet = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.xeWJEnaRFh, taskStepDetectPellet.deDWi3NcIc.ToString());
				_003C_003E1__state = 1;
				return true;
			case 1:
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
			_003CGetCompleteInformations_003Ed__17 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__17(0)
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

	private dZYoGQUMWRQX69ajyXf d9QW831yJo;

	private int deDWi3NcIc;

	private int LckWtxk900;

	private bool uauWNjFyoE;

	[CompilerGenerated]
	private int P9RWRAQFFG;

	[CompilerGenerated]
	private float tB8WeGEABX;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public int DcNhd66j31()
	{
		return P9RWRAQFFG;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void ilvhIZLV2j(int P_0)
	{
		P9RWRAQFFG = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public float khAWT1GsST()
	{
		return tB8WeGEABX;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void CFlWUfirnJ(float P_0)
	{
		tB8WeGEABX = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectPellet()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		ilvhIZLV2j(-1);
		CFlWUfirnJ(0.3f);
		d9QW831yJo = LiftPerceptionFunction.LiftPerception;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectPellet";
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
		if (!uauWNjFyoE)
		{
			uauWNjFyoE = App.AGV.MotionControl.PZXVQrqcJZT() < (double)khAWT1GsST();
		}
		if (!uauWNjFyoE)
		{
			return;
		}
		d9QW831yJo.RefreshWithLaserData();
		if (!d9QW831yJo.IsCompleted())
		{
			return;
		}
		deDWi3NcIc = d9QW831yJo.BMXVQS5cPtZ();
		if (deDWi3NcIc > -1)
		{
			UHShoAX75m();
			return;
		}
		LckWtxk900++;
		if (LckWtxk900 > 3)
		{
			UHShoAX75m();
		}
		else
		{
			Reset();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void DKeVVasMPR8()
	{
		base.DKeVVasMPR8();
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DetectPellet.PalletID");
			stringBuilder.Append(deDWi3NcIc);
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__17))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__17(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		d9QW831yJo.Reset();
		d9QW831yJo.ULvVQEo7eHt(DcNhd66j31());
		deDWi3NcIc = -1;
	}
}
