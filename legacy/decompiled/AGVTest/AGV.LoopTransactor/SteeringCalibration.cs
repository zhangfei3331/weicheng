using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Actuator;
using AGV.Sensor;
using ExdH0YjEWlhtWMuY6m;

namespace AGV.LoopTransactor;

public class SteeringCalibration : ILoopTransactor
{
	[CompilerGenerated]
	private sealed class _003CTransact_003Ed__7 : IEnumerable<OutputCode>, IEnumerable, IEnumerator<OutputCode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputCode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public SteeringCalibration _003C_003E4__this;

		OutputCode IEnumerator<OutputCode>.Current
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
		public _003CTransact_003Ed__7(int _003C_003E1__state)
		{
			K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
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
			SteeringCalibration steeringCalibration = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (steeringCalibration.State != TransactorState.Runsing)
				{
					break;
				}
				int kxetR8RdrL = steeringCalibration.KxetR8RdrL;
				steeringCalibration.KRitJtTADy++;
				if (steeringCalibration.KRitJtTADy > 200)
				{
					steeringCalibration.KRitJtTADy = 0;
					if (kxetR8RdrL != 0)
					{
						steeringCalibration.c1htiTLkSL(steeringCalibration.XudtbQAulp[kxetR8RdrL]);
					}
					steeringCalibration.KxetR8RdrL++;
					if (kxetR8RdrL >= steeringCalibration.XudtbQAulp.Count)
					{
						steeringCalibration.State = TransactorState.Completed;
					}
				}
				_003C_003E2__current = new OutputCode
				{
					OutputType = OutputType.SteeringDA,
					Value = steeringCalibration.XudtbQAulp[kxetR8RdrL]
				};
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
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
		IEnumerator<OutputCode> IEnumerable<OutputCode>.GetEnumerator()
		{
			_003CTransact_003Ed__7 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CTransact_003Ed__7(0)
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
			return ((IEnumerable<OutputCode>)this).GetEnumerator();
		}
	}

	private int KRitJtTADy;

	private int KxetR8RdrL;

	private SteeringDevice YxZtdnPQKk;

	private List<int> XudtbQAulp;

	[CompilerGenerated]
	private IAGVParameter JjNtebPO6M;

	[CompilerGenerated]
	private TransactorState iTctjU6pYa;

	public IAGVParameter AGV
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return JjNtebPO6M;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			JjNtebPO6M = value;
		}
	}

	public TransactorState State
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iTctjU6pYa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			iTctjU6pYa = value;
		}
	}

	public bool Enable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return true;
		}
	}

	public string Text
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "转向自动标定";
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SteeringCalibration()
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		XudtbQAulp = new List<int>();
		base._002Ector();
		YxZtdnPQKk = ActuatorManager.Manager.Devices.OfType<SteeringDevice>().First();
		List<int> list = new List<int>();
		int i = YxZtdnPQKk.MinControl;
		list.Add(YxZtdnPQKk.MinControl);
		for (; i <= YxZtdnPQKk.MaxControl; i += 10)
		{
			list.Add(i);
		}
		list.Add(YxZtdnPQKk.MaxControl);
		XudtbQAulp.AddRange(list);
		list.Reverse();
		XudtbQAulp.AddRange(list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CTransact_003Ed__7))]
	public IEnumerable<OutputCode> Transact()
	{
		return new _003CTransact_003Ed__7(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Start()
	{
		if (State != TransactorState.Runsing)
		{
			Reset();
			State = TransactorState.Runsing;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Stop()
	{
		State = TransactorState.Unstarted;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		KRitJtTADy = 0;
		KxetR8RdrL = 0;
		State = TransactorState.Unstarted;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void c1htiTLkSL(int P_0)
	{
		ISteeringCoder steeringCoder = global::AGV.Sensor.SencerManager.Manager.Devices.OfType<ISteeringCoder>().First();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(P_0.ToString());
		stringBuilder.Append(":");
		stringBuilder.Append(steeringCoder.Value.ToString());
		stringBuilder.AppendLine();
		File.AppendAllText("steering.txt", stringBuilder.ToString());
	}
}
