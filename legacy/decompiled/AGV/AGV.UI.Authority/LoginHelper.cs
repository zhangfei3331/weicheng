using System;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;
using i0FCGwnImE0svxKa7L;
using phfJcBKffc4ElfgoMp;

namespace AGV.UI.Authority;

internal class LoginHelper : ncE5kPFDNtMnb3p6QU
{
	private static readonly Lazy<LoginHelper> IpqHd8yTPb;

	[CompilerGenerated]
	private vYPrTqcMxDSF8G8L16 xNBHIeK3K3;

	[CompilerGenerated]
	private string L7uHz5yq4S;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LoginHelper()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public static LoginHelper pbcHFSlBLN()
	{
		return IpqHd8yTPb.Value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public vYPrTqcMxDSF8G8L16 JaEzBjrb4p()
	{
		return xNBHIeK3K3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void zXYH71uwpH(vYPrTqcMxDSF8G8L16 P_0)
	{
		xNBHIeK3K3 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public string Kn0zW7jISl()
	{
		return L7uHz5yq4S;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void DtpHZwH6RP(string P_0)
	{
		L7uHz5yq4S = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool gIAHS0EZZR(string P_0, string P_1, vYPrTqcMxDSF8G8L16 P_2)
	{
		if (P_2 == vYPrTqcMxDSF8G8L16.Admin)
		{
			if (P_0 == "Admin" && P_1 == "")
			{
				return true;
			}
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Login(string userName, string password)
	{
		return Login(userName, password, vYPrTqcMxDSF8G8L16.Admin);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Login(string userName, string password, vYPrTqcMxDSF8G8L16 authority)
	{
		if (authority == (vYPrTqcMxDSF8G8L16)0)
		{
			return OZIzR0hZuK();
		}
		if (authority == JaEzBjrb4p())
		{
			return true;
		}
		if (gIAHS0EZZR(userName, password, authority))
		{
			zXYH71uwpH(authority);
			DtpHZwH6RP(userName);
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool OZIzR0hZuK()
	{
		zXYH71uwpH((vYPrTqcMxDSF8G8L16)0);
		DtpHZwH6RP("Guest");
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static LoginHelper()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		IpqHd8yTPb = new Lazy<LoginHelper>();
	}
}
