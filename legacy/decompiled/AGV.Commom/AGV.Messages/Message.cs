using System;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Messages;

public class Message
{
	[CompilerGenerated]
	private byte[] AGkrPmJmrA;

	[CompilerGenerated]
	private DateTime FYprt9yOVi;

	[CompilerGenerated]
	private object sN7roZc8bB;

	public byte[] Data
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return AGkrPmJmrA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			AGkrPmJmrA = value;
		}
	}

	public DateTime DataTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FYprt9yOVi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			FYprt9yOVi = value;
		}
	}

	public ushort TimeStamp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return (ushort)((Data[Data.Length - 5] << 8) + Data[Data.Length - 4]);
		}
	}

	public object Tag
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return sN7roZc8bB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			sN7roZc8bB = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Message(byte[] data)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		Data = data;
		DataTime = DateTime.Now;
	}
}
