using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using cJxwT5Abi5ieaPFhYb;
using log4net;

namespace AGV.Motion;

public class Logger
{
	[CompilerGenerated]
	private sealed class _003CLogStrings_003Ed__6 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private List<LogData> data;

		public List<LogData> _003C_003E3__data;

		private List<LogData>.Enumerator _003C_003E7__wrap1;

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
		public _003CLogStrings_003Ed__6(int _003C_003E1__state)
		{
			VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Thread.CurrentThread.ManagedThreadId;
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
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = data.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					LogData current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = current.ToString();
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = default(List<LogData>.Enumerator);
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
			((IDisposable)_003C_003E7__wrap1/*cast due to .constrained prefix*/).Dispose();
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
			_003CLogStrings_003Ed__6 _003CLogStrings_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CLogStrings_003Ed__ = this;
			}
			else
			{
				_003CLogStrings_003Ed__ = new _003CLogStrings_003Ed__6(0);
			}
			_003CLogStrings_003Ed__.data = _003C_003E3__data;
			return _003CLogStrings_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	private static List<LogData> rpdJ5FteH7;

	private static bool KT8JAEffeK;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Logger()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void LogAGVInformation(params object[] args)
	{
		rpdJ5FteH7.Add(new LogData(DateTime.Now, args));
		if (rpdJ5FteH7.Count > 10000)
		{
			rpdJ5FteH7.Add(new LogData(DateTime.Now, "", "日志累计多于", 10000.ToString(), "条"));
			rpdJ5FteH7.RemoveRange(0, rpdJ5FteH7.Count - 10000 + 100);
		}
		if (rpdJ5FteH7.Count > 200 && !KT8JAEffeK)
		{
			KT8JAEffeK = true;
			List<LogData> state = Interlocked.Exchange(ref rpdJ5FteH7, new List<LogData>());
			ThreadPool.QueueUserWorkItem(LGFJonRkyC, state);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void LGFJonRkyC(object P_0)
	{
		List<LogData> list = P_0 as List<LogData>;
		ILog logger = LogManager.GetLogger("Motion");
		if (logger.IsDebugEnabled)
		{
			foreach (LogData item in list)
			{
				logger.Debug(item);
			}
		}
		KT8JAEffeK = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IEnumerable<string> piZJrFJGHB(List<LogData> P_0)
	{
		return new _003CLogStrings_003Ed__6(-2)
		{
			_003C_003E3__data = P_0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Logger()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		rpdJ5FteH7 = new List<LogData>();
	}
}
