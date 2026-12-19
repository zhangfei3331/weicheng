using System;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public abstract class ByteDataBase : IByteData
{
	[CompilerGenerated]
	private bool FKmeiYCSUL;

	[CompilerGenerated]
	private byte[] dxoe5nJP4j;

	public bool IsLittleEndian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FKmeiYCSUL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			FKmeiYCSUL = value;
		}
	}

	protected byte[] Data
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dxoe5nJP4j;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			dxoe5nJP4j = value;
		}
	}

	public byte this[int index]
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Data[index];
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			Data[index] = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected ByteDataBase(byte[] data, bool isLittleEndian)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		Data = data;
		IsLittleEndian = isLittleEndian;
	}

	public abstract float ReadSingle(int offset);

	public abstract double ReadDouble(int offset);

	public abstract long ReadInt64(int offset);

	public abstract int ReadInt32(int offset);

	public abstract short ReadInt16(int offset);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] GetBytes(int offset, int length)
	{
		byte[] array = new byte[length];
		Array.Copy(Data, offset, array, 0, length);
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Write(int offset, bool value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		if (!IsLittleEndian)
		{
			Array.Reverse((Array)bytes);
		}
		bytes.CopyTo(Data, offset);
		return offset + bytes.Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Write(int offset, byte value)
	{
		Data[offset] = value;
		return offset + 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Write(int offset, int value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		if (!IsLittleEndian)
		{
			Array.Reverse((Array)bytes);
		}
		bytes.CopyTo(Data, offset);
		return offset + bytes.Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Write(int offset, short value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		if (!IsLittleEndian)
		{
			Array.Reverse((Array)bytes);
		}
		bytes.CopyTo(Data, offset);
		return offset + bytes.Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Write(int offset, long value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		if (!IsLittleEndian)
		{
			Array.Reverse((Array)bytes);
		}
		bytes.CopyTo(Data, offset);
		return offset + bytes.Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Write(int offset, float value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		if (!IsLittleEndian)
		{
			Array.Reverse((Array)bytes);
		}
		bytes.CopyTo(Data, offset);
		return offset + bytes.Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int Write(int offset, double value)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		if (!IsLittleEndian)
		{
			Array.Reverse((Array)bytes);
		}
		bytes.CopyTo(Data, offset);
		return offset + bytes.Length;
	}
}
