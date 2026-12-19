using System;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Http;

public class RetryProvider
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRetry_003Ed__0<T> : IAsyncStateMachine where T : HttpResponseMessage
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

		public Func<Task<T>> method;

		public int retryCount;

		public int interval;

		private T _003Cresult_003E5__2;

		private ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private int _003Ci_003E5__3;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void MoveNext()
		{
			int num = _003C_003E1__state;
			T result2;
			try
			{
				if (num != 0)
				{
					if ((uint)(num - 1) <= 1u)
					{
						goto IL_00f2;
					}
					_003Cresult_003E5__2 = null;
				}
				try
				{
					ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = method().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					T result = awaiter.GetResult();
					_003Cresult_003E5__2 = result;
					if (!_003Cresult_003E5__2.IsSuccessStatusCode)
					{
						goto end_IL_0031;
					}
					result2 = _003Cresult_003E5__2;
					goto end_IL_0015;
					end_IL_0031:;
				}
				catch
				{
					if (retryCount == 0)
					{
						throw;
					}
				}
				_003Ci_003E5__3 = 1;
				goto IL_022f;
				IL_022f:
				if (_003Ci_003E5__3 <= retryCount)
				{
					goto IL_00f2;
				}
				goto IL_0240;
				IL_00f2:
				try
				{
					ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter awaiter;
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
					if (num != 1)
					{
						if (num == 2)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_01d6;
						}
						awaiter2 = System.Threading.Tasks.Task.Delay(interval).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					awaiter2.GetResult();
					awaiter = method().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01d6;
					IL_01d6:
					T result = awaiter.GetResult();
					_003Cresult_003E5__2 = result;
					if (_003Cresult_003E5__2.IsSuccessStatusCode)
					{
						goto IL_0240;
					}
				}
				catch
				{
					if (_003Ci_003E5__3 == retryCount)
					{
						throw;
					}
				}
				_003Ci_003E5__3++;
				goto IL_022f;
				IL_0240:
				result2 = _003Cresult_003E5__2;
				end_IL_0015:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresult_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresult_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CRetry_003Ed__0<>))]
	public static Task<T> Retry<T>(Func<Task<T>> method, int retryCount, int interval) where T : HttpResponseMessage
	{
		_003CRetry_003Ed__0<T> stateMachine = default(_003CRetry_003Ed__0<T>);
		stateMachine.method = method;
		stateMachine.retryCount = retryCount;
		stateMachine.interval = interval;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<T>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public RetryProvider()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
