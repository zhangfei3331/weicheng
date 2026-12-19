using System.Net.Http;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Http;

public class JsonRpcHttpClient
{
	private static HttpClient C8SpS8uNEu;

	private static readonly object G3NpFeqJcT;

	public static HttpClient Client
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (C8SpS8uNEu == null)
			{
				lock (G3NpFeqJcT)
				{
					if (C8SpS8uNEu == null)
					{
						C8SpS8uNEu = new HttpClient();
					}
				}
			}
			return C8SpS8uNEu;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private JsonRpcHttpClient()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static JsonRpcHttpClient()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		G3NpFeqJcT = new object();
	}
}
