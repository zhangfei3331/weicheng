using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepWait : TaskStepBase
{
	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__10 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepWait _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__10(int _003C_003E1__state)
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
			TaskStepWait taskStepWait = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.B4WJnHqDEh, taskStepWait.pEVhL76Uml.Retry.ToString());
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
			_003CGetCompleteInformations_003Ed__10 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__10(0)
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

	private SwitchSencer pEVhL76Uml;

	private DateTime vmghx8GBxQ;

	[CompilerGenerated]
	private float zOih0rLlcW;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public float iyqh9CXTNZ()
	{
		return zOih0rLlcW;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void QClhXJhh7x(float P_0)
	{
		zOih0rLlcW = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepWait()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		vmghx8GBxQ = DateTime.MaxValue;
		base._002Ector();
		pEVhL76Uml = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepWait";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if (!pEVhL76Uml.Continue && !pEVhL76Uml.Retry && !(DateTime.Now > vmghx8GBxQ))
		{
			return;
		}
		if (pEVhL76Uml.Continue)
		{
			System.Threading.Tasks.Task.Run([MethodImpl(MethodImplOptions.NoInlining)] [AsyncStateMachine(typeof(_003C_003COnTaskStepTransact_003Eb__8_0_003Ed))] () =>
			{
				_003C_003COnTaskStepTransact_003Eb__8_0_003Ed stateMachine = default(_003C_003COnTaskStepTransact_003Eb__8_0_003Ed);
				stateMachine._003C_003E4__this = this;
				stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
				stateMachine._003C_003E1__state = -1;
				stateMachine._003C_003Et__builder.Start(ref stateMachine);
				return stateMachine._003C_003Et__builder.Task;
			});
		}
		else
		{
			UHShoAX75m();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		if (iyqh9CXTNZ() > 0f)
		{
			vmghx8GBxQ = DateTime.Now.AddSeconds(iyqh9CXTNZ());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__10))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__10(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	[AsyncStateMachine(typeof(_003C_003COnTaskStepTransact_003Eb__8_0_003Ed))]
	private System.Threading.Tasks.Task xkFhPDtLKZ()
	{
		_003C_003COnTaskStepTransact_003Eb__8_0_003Ed stateMachine = default(_003C_003COnTaskStepTransact_003Eb__8_0_003Ed);
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
