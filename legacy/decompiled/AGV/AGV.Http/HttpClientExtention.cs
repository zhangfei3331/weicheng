using System;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Http;

public static class HttpClientExtention
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public HttpClient httpClient;

		public string requestUri;

		public HttpContent content;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass0_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[AsyncStateMachine(typeof(nFie9dN2HDrCNfAbbyg))]
		internal Task<HttpResponseMessage> _003CRetryPostAsync_003Eb__0()
		{
			HttpClientExtention_nested stateMachine = default(HttpClientExtention_nested);
			stateMachine.ufv10B6wk9 = this;
			stateMachine.RT21xXLrfu = AsyncTaskMethodBuilder<HttpResponseMessage>.Create();
			stateMachine.oqJ1LlRdoG = -1;
			stateMachine.RT21xXLrfu.Start(ref stateMachine);
			return stateMachine.RT21xXLrfu.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRetryPostAsync_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<HttpResponseMessage> _003C_003Et__builder;

		public HttpClient httpClient;

		public string requestUri;

		public HttpContent content;

		public int tryCount;

		public int interval;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HttpResponseMessage result;
			try
			{
				TaskAwaiter<HttpResponseMessage> awaiter;
				if (num != 0)
				{
					awaiter = RetryProvider.Retry(new _003C_003Ec__DisplayClass0_0
					{
						httpClient = httpClient,
						requestUri = requestUri,
						content = content
					}._003CRetryPostAsync_003Eb__0, tryCount, interval).GetAwaiter();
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
					_003C_003Eu__1 = default(TaskAwaiter<HttpResponseMessage>);
					num = (_003C_003E1__state = -1);
				}
				result = awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	[AsyncStateMachine(typeof(_003CRetryPostAsync_003Ed__0))]
	public static Task<HttpResponseMessage> RetryPostAsync(this HttpClient httpClient, string requestUri, HttpContent content, int tryCount, int interval = 0)
	{
		_003CRetryPostAsync_003Ed__0 stateMachine = default(_003CRetryPostAsync_003Ed__0);
		stateMachine.httpClient = httpClient;
		stateMachine.requestUri = requestUri;
		stateMachine.content = content;
		stateMachine.tryCount = tryCount;
		stateMachine.interval = interval;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<HttpResponseMessage>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
