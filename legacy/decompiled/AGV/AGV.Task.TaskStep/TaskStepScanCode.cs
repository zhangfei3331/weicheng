using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using AGV.Breakdowns.Tester;
using AGV.Sensor;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task.TaskStep;

internal class TaskStepScanCode : TaskStepForNotMoveBase
{
	[CompilerGenerated]
	private sealed class _003CGetCodes_003Ed__35 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private ICodeScaner scaner;

		public ICodeScaner _003C_003E3__scaner;

		public TaskStepScanCode _003C_003E4__this;

		private IEnumerator<string> _003C_003E7__wrap1;

		private string _003Citem_003E5__3;

		private IEnumerator<string> _003C_003E7__wrap3;

		string IEnumerator<string>.Current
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
		public _003CGetCodes_003Ed__35(int _003C_003E1__state)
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
			if ((uint)(num - -4) > 1u && (uint)(num - 1) > 1u)
			{
				return;
			}
			try
			{
				if (num != -4 && num != 2)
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
				TaskStepScanCode taskStepScanCode = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = scaner.Codes.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0133;
				case 1:
					_003C_003E1__state = -3;
					goto IL_012c;
				case 2:
					{
						_003C_003E1__state = -4;
						goto IL_010f;
					}
					IL_0133:
					if (_003C_003E7__wrap1.MoveNext())
					{
						_003Citem_003E5__3 = _003C_003E7__wrap1.Current;
						if (taskStepScanCode.eMILu1qUvD() == null || !taskStepScanCode.eMILu1qUvD().Any())
						{
							_003C_003E2__current = _003Citem_003E5__3;
							_003C_003E1__state = 1;
							return true;
						}
						_003C_003E7__wrap3 = taskStepScanCode.eMILu1qUvD().GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_010f;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					return false;
					IL_010f:
					while (_003C_003E7__wrap3.MoveNext())
					{
						string current = _003C_003E7__wrap3.Current;
						if (Regex.IsMatch(_003Citem_003E5__3, current))
						{
							_003C_003E2__current = _003Citem_003E5__3;
							_003C_003E1__state = 2;
							return true;
						}
					}
					_003C_003Em__Finally2();
					_003C_003E7__wrap3 = null;
					goto IL_012c;
					IL_012c:
					_003Citem_003E5__3 = null;
					goto IL_0133;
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
		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -3;
			if (_003C_003E7__wrap3 != null)
			{
				_003C_003E7__wrap3.Dispose();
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
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CGetCodes_003Ed__35 _003CGetCodes_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetCodes_003Ed__ = this;
			}
			else
			{
				_003CGetCodes_003Ed__ = new _003CGetCodes_003Ed__35(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CGetCodes_003Ed__.scaner = _003C_003E3__scaner;
			return _003CGetCodes_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetCompleteInformations_003Ed__36 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public TaskStepScanCode _003C_003E4__this;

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
		public _003CGetCompleteInformations_003Ed__36(int _003C_003E1__state)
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
			TaskStepScanCode taskStepScanCode = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (taskStepScanCode.l9tLSdfjWe.Any())
				{
					JArray jArray = new JArray(taskStepScanCode.l9tLSdfjWe);
					_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.pRwJSgnVCC, jArray.ToString(Formatting.None));
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = new KeyValuePair<string, string>(CompletedInformationTags.pRwJSgnVCC, "[\"CODE_NULL\"]");
				_003C_003E1__state = 2;
				return true;
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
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
			_003CGetCompleteInformations_003Ed__36 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetCompleteInformations_003Ed__36(0)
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

	private ICodeScaner kdQLVGg6OS;

	private IEnumerable<string> l9tLSdfjWe;

	private int ouWLFjnshM;

	private bool qReLnnUw0F;

	[CompilerGenerated]
	private float YX9L7vHjv4;

	[CompilerGenerated]
	private bool pXiLZCd9gE;

	[CompilerGenerated]
	private int loqLdB5wUj;

	[CompilerGenerated]
	private bool sfmLI5AT7l;

	[CompilerGenerated]
	private List<string> RSDLzbjn6Z;

	[CompilerGenerated]
	private IEnumerable<string> Uc8xTeqRJQ;

	public int CountOfCode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return loqLdB5wUj;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			loqLdB5wUj = num;
		}
	}

	public List<string> TargetCodes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return RSDLzbjn6Z;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			RSDLzbjn6Z = rSDLzbjn6Z;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public float W8QLgh98Z0()
	{
		return YX9L7vHjv4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void EjuLf7QxV0(float P_0)
	{
		YX9L7vHjv4 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool kZALpPyuO7()
	{
		return pXiLZCd9gE;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void OOMLmjt6gX(bool P_0)
	{
		pXiLZCd9gE = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool pTPLME4YXx()
	{
		return sfmLI5AT7l;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void DoTLs1Das5(bool P_0)
	{
		sfmLI5AT7l = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IEnumerable<string> eMILu1qUvD()
	{
		return Uc8xTeqRJQ;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void MWfLcbWPm7(IEnumerable<string> P_0)
	{
		Uc8xTeqRJQ = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskStepScanCode()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		kdQLVGg6OS = AGV.Sensor.SencerManager.Manager.Devices.OfType<ICodeScaner>().First();
		TargetCodes = new List<string>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string aihVVYwKnKx()
	{
		return "TaskStepScanCode";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Cl6LWJh43N()
	{
		qReLnnUw0F = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void FjmVVkkAG4J()
	{
		base.FjmVVkkAG4J();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void uQOVVuMQ97h()
	{
		base.uQOVVuMQ97h();
		ouWLFjnshM = 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void qKrVVDyemOG()
	{
		base.qKrVVDyemOG();
		if (!qReLnnUw0F)
		{
			qReLnnUw0F = App.AGV.MotionControl.PZXVQrqcJZT() < (double)W8QLgh98Z0();
		}
		if (!qReLnnUw0F)
		{
			return;
		}
		if (!kdQLVGg6OS.Started)
		{
			kdQLVGg6OS.StartScan();
		}
		if (!kdQLVGg6OS.ScannedCompleted)
		{
			return;
		}
		l9tLSdfjWe = UKuLYk5yC5(kdQLVGg6OS).ToArray();
		if (l9tLSdfjWe.Any())
		{
			UHShoAX75m();
			return;
		}
		ouWLFjnshM++;
		if (ouWLFjnshM > 5)
		{
			UHShoAX75m();
		}
		else
		{
			Reset();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool pb7VVKybbEi()
	{
		if (pTPLME4YXx() && !l9tLSdfjWe.Any([MethodImpl(MethodImplOptions.NoInlining)] (string o) =>
		{
			return o != "NoRead";
		}) && ScanNoneBreakdownTester.RuntimeTest())
		{
			return false;
		}
		if (TargetCodes.Any())
		{
			bool flag = false;
			foreach (string item in l9tLSdfjWe)
			{
				if (TargetCodes.Contains(item))
				{
					flag = true;
					break;
				}
			}
			if (!flag && ScanNoneTargetTester.RuntimeTest())
			{
				return false;
			}
		}
		return base.pb7VVKybbEi();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCodes_003Ed__35))]
	private IEnumerable<string> UKuLYk5yC5(ICodeScaner P_0)
	{
		return new _003CGetCodes_003Ed__35(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__scaner = P_0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetCompleteInformations_003Ed__36))]
	internal override IEnumerable<KeyValuePair<string, string>> cQ0VV717J8W()
	{
		return new _003CGetCompleteInformations_003Ed__36(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void DKeVVasMPR8()
	{
		base.DKeVVasMPR8();
		kdQLVGg6OS.StopScan();
		if (TaskStepBase.JsGhcje9vS.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CodeScaned=");
			stringBuilder.Append(string.Join(",", l9tLSdfjWe));
			TaskStepBase.JsGhcje9vS.Debug(stringBuilder.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Reset()
	{
		l9tLSdfjWe = Enumerable.Empty<string>();
		kdQLVGg6OS.Reset();
		qReLnnUw0F = false;
	}
}
