using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepStackConfirm : TaskStepBase
{
	[CompilerGenerated]
	private EventHandler zwVLPWbNJE;

	[CompilerGenerated]
	private EventHandler z1tL9mnK9t;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void dqTLkEfqSr(EventHandler P_0)
	{
		EventHandler eventHandler = zwVLPWbNJE;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref zwVLPWbNJE, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void q3uLqVEvmv(EventHandler P_0)
	{
		EventHandler eventHandler = zwVLPWbNJE;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref zwVLPWbNJE, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void qngL5sqH6o(EventHandler P_0)
	{
		EventHandler eventHandler = z1tL9mnK9t;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref z1tL9mnK9t, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void al5LJ8PiyY(EventHandler P_0)
	{
		EventHandler eventHandler = z1tL9mnK9t;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref z1tL9mnK9t, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepStackConfirm()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepStackConfirm";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		new System.Threading.Tasks.Task([MethodImpl(MethodImplOptions.NoInlining)] [AsyncStateMachine(typeof(_003C_003COnTaskStepStart_003Eb__10_0_003Ed))] () =>
		{
			_003C_003COnTaskStepStart_003Eb__10_0_003Ed stateMachine = default(_003C_003COnTaskStepStart_003Eb__10_0_003Ed);
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		}).Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	[AsyncStateMachine(typeof(_003C_003COnTaskStepStart_003Eb__10_0_003Ed))]
	private void CHALOm86v3()
	{
		_003C_003COnTaskStepStart_003Eb__10_0_003Ed stateMachine = default(_003C_003COnTaskStepStart_003Eb__10_0_003Ed);
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}
}
