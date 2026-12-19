using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using NJhfDE2ucl6It4Dgia;
using dtCjvoCGUMc5cFjWcM;

namespace AGV.Communication;

public sealed class CommunicationMessage
{
	[CompilerGenerated]
	private string mH1kMeguf;

	[CompilerGenerated]
	private byte[] wHgcd9H3G;

	[CompilerGenerated]
	private DateTime Egn0jS3yy;

	public string Address
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mH1kMeguf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			mH1kMeguf = value;
		}
	}

	public byte[] Content
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wHgcd9H3G;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wHgcd9H3G = value;
		}
	}

	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Content.Length;
		}
	}

	public DateTime MessageTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Egn0jS3yy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Egn0jS3yy = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CommunicationMessage(string address, IEnumerable<byte> messageContent)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		this._002Ector(address, messageContent.ToArray(), DateTime.Now);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CommunicationMessage(string address, IEnumerable<byte> messageContent, DateTime messageTime)
	{
		SJnoy6xf3b2cCFFQZT.j6Ly7xqzSL2XT();
		base._002Ector();
		Address = address;
		MessageTime = messageTime;
		Content = messageContent.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Address);
		stringBuilder.Append(dtggXFT8lfobaKamqf.HyNWOyy27P(108));
		stringBuilder.Append(BitConverter.ToString(Content));
		return stringBuilder.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object obj)
	{
		if (obj == null || obj.GetType() != GetType())
		{
			return false;
		}
		return Equals(obj as CommunicationMessage);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		return MessageTime.GetHashCode() ^ Address.GetHashCode() ^ Content.Length;
	}
}
