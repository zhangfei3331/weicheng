using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml;
using AGV.Actuator;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV;

internal class AutoActuator
{
	private class AutoActuator_nested : RunStatusCondition
	{
		private static List<OutputType> A9AM8VODkV;

		private List<OutputCode> AQwMirlB8n;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public IEnumerable<OutputCode> yEUMUAwg9y()
		{
			return AQwMirlB8n;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			foreach (XmlElement item in P_0.GetElementsByTagName("OutputCode"))
			{
				XmlElement val = item;
				uN4MATIgkE(val);
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void uN4MATIgkE(XmlElement P_0)
		{
			OutputCode outputCode = new OutputCode();
			outputCode.OutputType = (OutputType)Enum.Parse(typeof(OutputType), P_0.GetAttribute("OutputCodeType"));
			if (P_0.HasAttribute("IsEnabled"))
			{
				outputCode.IsEnabled = bool.Parse(P_0.GetAttribute("IsEnabled"));
			}
			else
			{
				outputCode.Value = double.Parse(P_0.GetAttribute("Value"));
			}
			if (A9AM8VODkV.Contains(outputCode.OutputType))
			{
				AQwMirlB8n.Add(outputCode);
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public AutoActuator_nested()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			AQwMirlB8n = new List<OutputCode>();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static AutoActuator_nested()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			A9AM8VODkV = new List<OutputType>
			{
				OutputType.Horn,
				OutputType.Speaker,
				OutputType.PlaySound,
				OutputType.CameraLedDown,
				OutputType.CameraLedUp,
				OutputType.UpLedBrightness,
				OutputType.SerialData,
				OutputType.LampForTurningLeft,
				OutputType.LampForTurningRight,
				OutputType.Floodlight,
				OutputType.FloodlightQuick,
				OutputType.MuteForkEnd,
				OutputType.RemoteStopDistrictA,
				OutputType.RemoteStopDistrictB
			};
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetOutputCodes_003Ed__4 : IEnumerable<OutputCode>, IEnumerable, IEnumerator<OutputCode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputCode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public AutoActuator _003C_003E4__this;

		private IEnumerator<AutoActuator_nested> _003C_003E7__wrap1;

		private IEnumerator<OutputCode> _003C_003E7__wrap2;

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
		public _003CGetOutputCodes_003Ed__4(int _003C_003E1__state)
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
				AutoActuator autoActuator = _003C_003E4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -4;
					goto IL_00ca;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = autoActuator.QQVewK6hR7.GetValues(App.AGV.PostureAnalyser.ArmPosture, RunStatusCondition.nPDRw8athA).GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_00e7;
				IL_00ca:
				if (_003C_003E7__wrap2.MoveNext())
				{
					OutputCode current = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally2();
				_003C_003E7__wrap2 = null;
				goto IL_00e7;
				IL_00e7:
				if (_003C_003E7__wrap1.MoveNext())
				{
					AutoActuator_nested current2 = _003C_003E7__wrap1.Current;
					_003C_003E7__wrap2 = current2.yEUMUAwg9y().GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_00ca;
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
		IEnumerator<OutputCode> IEnumerable<OutputCode>.GetEnumerator()
		{
			_003CGetOutputCodes_003Ed__4 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003CGetOutputCodes_003Ed__4(0)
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

	private PostureRegionConfigs<AutoActuator_nested> QQVewK6hR7;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AutoActuator()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		QQVewK6hR7 = new PostureRegionConfigs<AutoActuator_nested>("Config\\AutoActuator.config");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetOutputCodes_003Ed__4))]
	public IEnumerable<OutputCode> SoZeBRcN7H()
	{
		return new _003CGetOutputCodes_003Ed__4(-2)
		{
			_003C_003E4__this = this
		};
	}
}
