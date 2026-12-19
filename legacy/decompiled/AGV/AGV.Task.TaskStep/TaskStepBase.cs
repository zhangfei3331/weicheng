using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Actuator;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;
using log4net;
using zyHgnYiSJR2i5pIXZtp;

namespace AGV.Task.TaskStep;

internal abstract class TaskStepBase : PYmFpJiVRBDqNAbpKkO
{
	[CompilerGenerated]
	private sealed class _003Cget_CompleteInformations_003Ed__23 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepBase _003C_003E4__this;

		private IEnumerator<KeyValuePair<string, string>> _003C_003E7__wrap1;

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
		public _003Cget_CompleteInformations_003Ed__23(int _003C_003E1__state)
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
				TaskStepBase taskStepBase = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = taskStepBase.cQ0VV717J8W().GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					KeyValuePair<string, string> current = _003C_003E7__wrap1.Current;
					if (taskStepBase.u4QhfrbsAL() != null && taskStepBase.u4QhfrbsAL().Contains(current.Key))
					{
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = null;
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
		IEnumerator<KeyValuePair<string, string>> IEnumerable<KeyValuePair<string, string>>.GetEnumerator()
		{
			_003Cget_CompleteInformations_003Ed__23 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_CompleteInformations_003Ed__23(0)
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

	protected static ILog JsGhcje9vS;

	protected static IEnumerable<OutputCode> lD5hKZR44E;

	[CompilerGenerated]
	private IEnumerable<string> bdRhVKFQ84;

	[CompilerGenerated]
	private EventHandler h22hSBdwB8;

	[CompilerGenerated]
	private EventHandler d8HhF8aKr0;

	protected SwitchSencer JRghnmSg8D;

	[CompilerGenerated]
	private string GVHh7Tq7CF;

	[CompilerGenerated]
	private TaskStatus tT2hZ5e0FL;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IEnumerable<string> u4QhfrbsAL()
	{
		return bdRhVKFQ84;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void aUHhaEU3Z7(IEnumerable<string> P_0)
	{
		bdRhVKFQ84 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void k1BhMnLump(EventHandler P_0)
	{
		EventHandler eventHandler = h22hSBdwB8;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref h22hSBdwB8, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void atChsS8vJQ(EventHandler P_0)
	{
		EventHandler eventHandler = h22hSBdwB8;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref h22hSBdwB8, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void eAihEAgpT8(EventHandler P_0)
	{
		EventHandler eventHandler = d8HhF8aKr0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref d8HhF8aKr0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void WG9hC6lvUv(EventHandler P_0)
	{
		EventHandler eventHandler = d8HhF8aKr0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, P_0);
			eventHandler = Interlocked.CompareExchange(ref d8HhF8aKr0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected TaskStepBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		JtBhv91H1X(TaskStatus.Prepared);
		YyshQW7bWH("");
		JRghnmSg8D = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void Hb5hrWG8Mh(OutputCode P_0)
	{
		List<OutputCode> list = new List<OutputCode>();
		list.Add(P_0);
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public string l55VVfuJMi6()
	{
		if (string.IsNullOrEmpty(U1chmgF4sg()))
		{
			return aihVVYwKnKx();
		}
		return aihVVYwKnKx() + U1chmgF4sg();
	}

	public abstract string aihVVYwKnKx();

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public string U1chmgF4sg()
	{
		return GVHh7Tq7CF;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void YyshQW7bWH(string P_0)
	{
		GVHh7Tq7CF = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[IteratorStateMachine(typeof(_003Cget_CompleteInformations_003Ed__23))]
	public IEnumerable<KeyValuePair<string, string>> OWXVVPLDayc()
	{
		return new _003Cget_CompleteInformations_003Ed__23(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal virtual IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return Enumerable.Empty<KeyValuePair<string, string>>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public TaskStatus aYeVVnH1LAd()
	{
		return tT2hZ5e0FL;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void JtBhv91H1X(TaskStatus P_0)
	{
		tT2hZ5e0FL = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void s1MVV62bqXN()
	{
		if (aYeVVnH1LAd() == TaskStatus.Prepared)
		{
			qfsVVXRdiXv();
			if (JsGhcje9vS.IsDebugEnabled)
			{
				JsGhcje9vS.Debug(l55VVfuJMi6() + " inialized.");
			}
		}
		if (aYeVVnH1LAd() == TaskStatus.Suspended)
		{
			uQOVVuMQ97h();
			if (JsGhcje9vS.IsDebugEnabled)
			{
				JsGhcje9vS.Debug(l55VVfuJMi6() + " resumed.");
			}
		}
		if (aYeVVnH1LAd() == TaskStatus.Prepared || aYeVVnH1LAd() == TaskStatus.Suspended)
		{
			FjmVVkkAG4J();
		}
		if (aYeVVnH1LAd() != TaskStatus.Completed)
		{
			JtBhv91H1X(TaskStatus.Transacting);
			qKrVVDyemOG();
			if (d8HhF8aKr0 != null)
			{
				d8HhF8aKr0(this, EventArgs.Empty);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void FePVVrEPgoo()
	{
		tJVVVym4Zwj();
		JtBhv91H1X(TaskStatus.Suspended);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void tJVVVym4Zwj()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void qfsVVXRdiXv()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void FjmVVkkAG4J()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void uQOVVuMQ97h()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void qKrVVDyemOG()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void UHShoAX75m()
	{
		if (pb7VVKybbEi() && aYeVVnH1LAd() != TaskStatus.Completed)
		{
			JtBhv91H1X(TaskStatus.Completed);
			if (JsGhcje9vS.IsDebugEnabled)
			{
				JsGhcje9vS.Debug(l55VVfuJMi6() + " completed.");
			}
			DKeVVasMPR8();
			if (h22hSBdwB8 != null)
			{
				h22hSBdwB8(this, EventArgs.Empty);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual bool pb7VVKybbEi()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void DKeVVasMPR8()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double yGehDWkxFI(double P_0)
	{
		return IbshgYkXBA(P_0, Predefine.NH9eMEIqNh().MinLiftX, Predefine.NH9eMEIqNh().MaxLiftX);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double C00h4nx7Rq(double P_0)
	{
		return IbshgYkXBA(P_0, Predefine.NH9eMEIqNh().MinLiftY, Predefine.NH9eMEIqNh().MaxLiftY);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double zQqhhCojpk(double P_0)
	{
		return IbshgYkXBA(P_0, Predefine.NH9eMEIqNh().MinLiftZ, Predefine.NH9eMEIqNh().MaxLiftZ);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double bEMhW2vSGM(double P_0)
	{
		return IbshgYkXBA(P_0, Predefine.NH9eMEIqNh().MinLiftP, Predefine.NH9eMEIqNh().MaxLiftP);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected double jjRhYr04qn(double P_0)
	{
		return IbshgYkXBA(P_0, Predefine.NH9eMEIqNh().MinLiftC, Predefine.NH9eMEIqNh().MaxLiftC);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double IbshgYkXBA(double P_0, double P_1, double P_2)
	{
		if (double.IsNaN(P_1) || double.IsNaN(P_2))
		{
			return double.NaN;
		}
		if (P_0 > P_2)
		{
			return P_2;
		}
		if (P_0 < P_1)
		{
			return P_1;
		}
		return P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TaskStepBase()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		JsGhcje9vS = LogManager.GetLogger("AGV");
		lD5hKZR44E = Enumerable.Empty<OutputCode>();
	}
}
