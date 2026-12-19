using System.Runtime.CompilerServices;
using System.Text;
using NJhfDE2ucl6It4Dgia;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication.Link;

public abstract class NetworkBase : CommunicationBase
{
	private string Uj7gCNmRc;

	public bool IsOpened
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (base.LinkStatus != LinkStatus.Unknow && base.LinkStatus != LinkStatus.Closed)
			{
				return base.LinkStatus != LinkStatus.Failure;
			}
			return false;
		}
	}

	public override string Id
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (string.IsNullOrEmpty(Uj7gCNmRc))
			{
				Uj7gCNmRc = GetId();
			}
			return Uj7gCNmRc;
		}
	}

	protected abstract string GetId();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string IPAndPort(string ip, int port)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ip);
		stringBuilder.Append(dtggXFT8lfobaKamqf.HyNWOyy27P(114));
		stringBuilder.Append(port);
		return stringBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected NetworkBase(LinkInfo linkInfo)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector(linkInfo);
	}
}
