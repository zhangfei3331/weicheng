using System;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AGV.Breakdowns;
using Newtonsoft.Json;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Http;

public class JsonRpcServer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetStackingOrderAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<RpcResponse> _003C_003Et__builder;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		private TaskAwaiter<string> _003C_003Eu__2;

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void MoveNext()
		{
			int num = _003C_003E1__state;
			RpcResponse result;
			try
			{
				HttpContent httpContent = default(HttpContent);
				if ((uint)num > 1u)
				{
					httpContent = new StringContent(JsonConvert.SerializeObject(new RpcRequest
					{
						Id = 1,
						Method = "GetStackingOrder",
						Version = "2.0"
					}));
					httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				}
				try
				{
					TaskAwaiter<string> awaiter;
					TaskAwaiter<HttpResponseMessage> awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(TaskAwaiter<string>);
							num = (_003C_003E1__state = -1);
							goto IL_0139;
						}
						awaiter2 = JsonRpcHttpClient.Client.RetryPostAsync("http://localhost:8484/jsonrpc", httpContent, 2, 10).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<HttpResponseMessage>);
						num = (_003C_003E1__state = -1);
					}
					awaiter = awaiter2.GetResult().Content.ReadAsStringAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0139;
					IL_0139:
					result = JsonConvert.DeserializeObject<RpcResponse>(awaiter.GetResult());
				}
				catch (HttpRequestException)
				{
					BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(35652113, Emergency.Warning));
					result = null;
				}
				catch (Exception)
				{
					BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37749265, Emergency.Unrecoverable));
					result = null;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPostTakeAPhotoAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<RpcResponse> _003C_003Et__builder;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		private TaskAwaiter<string> _003C_003Eu__2;

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void MoveNext()
		{
			int num = _003C_003E1__state;
			RpcResponse result;
			try
			{
				HttpContent httpContent = default(HttpContent);
				if ((uint)num > 1u)
				{
					httpContent = new StringContent(JsonConvert.SerializeObject(new RpcRequest
					{
						Id = 2,
						Method = "TakeAPhoto",
						Version = "2.0"
					}));
					httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
				}
				try
				{
					TaskAwaiter<string> awaiter;
					TaskAwaiter<HttpResponseMessage> awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(TaskAwaiter<string>);
							num = (_003C_003E1__state = -1);
							goto IL_0138;
						}
						awaiter2 = JsonRpcHttpClient.Client.RetryPostAsync("http://localhost:8484/jsonrpc", httpContent, 2, 5).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<HttpResponseMessage>);
						num = (_003C_003E1__state = -1);
					}
					awaiter = awaiter2.GetResult().Content.ReadAsStringAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0138;
					IL_0138:
					result = JsonConvert.DeserializeObject<RpcResponse>(awaiter.GetResult());
				}
				catch (HttpRequestException)
				{
					BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(35652113, Emergency.Warning));
					result = null;
				}
				catch (Exception)
				{
					BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(new Breakdown(37749265, Emergency.Unrecoverable));
					result = null;
				}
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
	[AsyncStateMachine(typeof(_003CGetStackingOrderAsync_003Ed__3))]
	public static Task<RpcResponse> GetStackingOrderAsync()
	{
		_003CGetStackingOrderAsync_003Ed__3 stateMachine = default(_003CGetStackingOrderAsync_003Ed__3);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<RpcResponse>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CPostTakeAPhotoAsync_003Ed__4))]
	public static Task<RpcResponse> PostTakeAPhotoAsync()
	{
		_003CPostTakeAPhotoAsync_003Ed__4 stateMachine = default(_003CPostTakeAPhotoAsync_003Ed__4);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<RpcResponse>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public JsonRpcServer()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
