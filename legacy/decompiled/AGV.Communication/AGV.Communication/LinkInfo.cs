using System;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NJhfDE2ucl6It4Dgia;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication;

public sealed class LinkInfo
{
	private LinkType d43mMbRm9;

	private string TnBnJVN9W;

	private static readonly Regex N4PD1MkUa;

	public LinkType LinkType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return d43mMbRm9;
		}
	}

	public string Information
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return TnBnJVN9W;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private LinkInfo(LinkType linkType, string information)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector();
		d43mMbRm9 = linkType;
		TnBnJVN9W = information;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal int EGFdbTPFp()
	{
		if (d43mMbRm9 != LinkType.TcpServer)
		{
			throw new NotSupportedException();
		}
		return int.Parse(Information);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal IPEndPoint vXcB7rPcq()
	{
		if (d43mMbRm9 != LinkType.TcpClient)
		{
			throw new NotSupportedException();
		}
		string[] array = Information.Split(new char[1] { ':' });
		IPAddress address = ((!N4PD1MkUa.IsMatch(array[0])) ? Dns.GetHostEntry(array[0]).AddressList[0] : IPAddress.Parse(array[0]));
		return new IPEndPoint(address, int.Parse(array[1]));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static LinkInfo GetTcpServerLink(int localPort)
	{
		return new LinkInfo(LinkType.TcpServer, localPort.ToString());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static LinkInfo GetTcpClientLink(string remoteIP, int remotePort)
	{
		return new LinkInfo(LinkType.TcpClient, string.Format(dtggXFT8lfobaKamqf.HyNWOyy27P(0), remoteIP, remotePort));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static LinkInfo GetLinkInfoAsUdpServerMode(string remoteIP, int remotePort)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static LinkInfo GetLinkInfoAsUdpClientMode(string remoteIP, int remotePort)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static LinkInfo GetLinkInfoByTcpSocketMode(string remoteIP, int remotePort)
	{
		return new LinkInfo(LinkType.TcpClient, string.Format(dtggXFT8lfobaKamqf.HyNWOyy27P(0), remoteIP, remotePort));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static LinkInfo GetLinkInfoAsSerialPort(string portName, int baudRate)
	{
		return new LinkInfo(LinkType.SerialPort, string.Format(dtggXFT8lfobaKamqf.HyNWOyy27P(18), portName, baudRate));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static LinkInfo()
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		N4PD1MkUa = new Regex(dtggXFT8lfobaKamqf.HyNWOyy27P(36));
	}
}
