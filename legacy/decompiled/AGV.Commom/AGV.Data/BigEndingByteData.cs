using System;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public class BigEndingByteData : ByteDataBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public BigEndingByteData(byte[] data)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector(data, isLittleEndian: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override float ReadSingle(int offset)
	{
		byte[] array = new byte[4];
		Array.Copy(base.Data, offset, array, 0, array.Length);
		Array.Reverse((Array)array);
		return BitConverter.ToSingle(array, 0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double ReadDouble(int offset)
	{
		byte[] array = new byte[8];
		Array.Copy(base.Data, offset, array, 0, array.Length);
		Array.Reverse((Array)array);
		return BitConverter.ToDouble(array, 0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override long ReadInt64(int offset)
	{
		byte[] array = new byte[8];
		Array.Copy(base.Data, offset, array, 0, array.Length);
		Array.Reverse((Array)array);
		return BitConverter.ToInt64(array, 0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int ReadInt32(int offset)
	{
		byte[] array = new byte[4];
		Array.Copy(base.Data, offset, array, 0, array.Length);
		Array.Reverse((Array)array);
		return BitConverter.ToInt32(array, 0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override short ReadInt16(int offset)
	{
		byte[] array = new byte[2];
		Array.Copy(base.Data, offset, array, 0, array.Length);
		Array.Reverse((Array)array);
		return BitConverter.ToInt16(array, 0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public short ReadUInt12(int offset)
	{
		return (short)(ReadInt16(offset) & 0xFFF);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteUInt12(int offset, ushort value)
	{
		if (value > 4095)
		{
			throw new ArgumentException("value must smaller than 4095");
		}
		Write(offset, (short)value);
	}
}
