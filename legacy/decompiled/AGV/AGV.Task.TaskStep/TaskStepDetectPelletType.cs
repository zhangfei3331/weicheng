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

internal class TaskStepDetectPelletType : TaskStepForNotMoveBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__28 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepDetectPelletType _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__28(int _003C_003E1__state)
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
			TaskStepDetectPelletType taskStepDetectPelletType = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.qrXJMyieaJ, taskStepDetectPelletType.EWjrWujcfG.ToString());
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.qysJu14AEL, taskStepDetectPelletType.EWjrWujcfG.ToString());
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.ooxJCL3CcA, (taskStepDetectPelletType.EWjrWujcfG > -1).ToString());
				_003C_003E1__state = 3;
				return true;
			case 3:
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
			_003CGetCompleteInformations_003Ed__28 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__28(0)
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

	private dZYoGQUMWRQX69ajyXf OCBrhMjSlQ;

	private int EWjrWujcfG;

	private int iPmrY2S3O6;

	[CompilerGenerated]
	private bool oLSrgF7sVJ;

	[CompilerGenerated]
	private int KrnrfYl48h;

	[CompilerGenerated]
	private DateTime EnAraqpEmr;

	[CompilerGenerated]
	private double M5mrp3ra9A;

	[CompilerGenerated]
	private float g0trm1JYW7;

	public double MaxDetectionTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return M5mrp3ra9A;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			M5mrp3ra9A = m5mrp3ra9A;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool jFir5VF5KV()
	{
		return oLSrgF7sVJ;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void IIErJCXoQf(bool P_0)
	{
		oLSrgF7sVJ = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public int KKcrPPNBAe()
	{
		return KrnrfYl48h;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void plEr9MfJJ3(int P_0)
	{
		KrnrfYl48h = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private DateTime ii8r6wWZL6()
	{
		return EnAraqpEmr;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void iisrL0wCLK(DateTime P_0)
	{
		EnAraqpEmr = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public float lTfroGqGQM()
	{
		return g0trm1JYW7;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void jhirDelkOb(float P_0)
	{
		g0trm1JYW7 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepDetectPelletType()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		plEr9MfJJ3(-1);
		jhirDelkOb(0.3f);
		OCBrhMjSlQ = LiftPerceptionFunction.LiftPerception;
		MaxDetectionTime = Predefine.KxHeEslDxB().MaxDetectionTime;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepDetectPelletType";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Reset();
		iisrL0wCLK(DateTime.Now);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if ((DateTime.Now - ii8r6wWZL6()).TotalSeconds > MaxDetectionTime)
		{
			UHShoAX75m();
		}
		if (!jFir5VF5KV())
		{
			IIErJCXoQf(App.AGV.MotionControl.PZXVQrqcJZT() < (double)lTfroGqGQM());
		}
		if (!jFir5VF5KV())
		{
			return;
		}
		OCBrhMjSlQ.RefreshWithLaserData();
		if (!OCBrhMjSlQ.IsCompleted())
		{
			return;
		}
		EWjrWujcfG = OCBrhMjSlQ.BMXVQS5cPtZ();
		if (EWjrWujcfG > -1)
		{
			UHShoAX75m();
			return;
		}
		iPmrY2S3O6++;
		if (iPmrY2S3O6 > 3)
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
			stringBuilder.Append(EWjrWujcfG);
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__28))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__28(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		OCBrhMjSlQ.Reset();
		OCBrhMjSlQ.ULvVQEo7eHt(KKcrPPNBAe());
		EWjrWujcfG = -1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int NLLrlB7BhC()
	{
		return EWjrWujcfG;
	}
}
