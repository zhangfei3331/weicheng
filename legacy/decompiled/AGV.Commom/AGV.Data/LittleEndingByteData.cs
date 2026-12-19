using System;
using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public class LittleEndingByteData : ByteDataBase
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public LittleEndingByteData(byte[] data)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector(data, isLittleEndian: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override float ReadSingle(int offset)
	{
		return BitConverter.ToSingle(base.Data, offset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override double ReadDouble(int offset)
	{
		return BitConverter.ToDouble(base.Data, offset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override long ReadInt64(int offset)
	{
		return BitConverter.ToInt64(base.Data, offset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int ReadInt32(int offset)
	{
		return BitConverter.ToInt32(base.Data, offset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override short ReadInt16(int offset)
	{
		return BitConverter.ToInt16(base.Data, offset);
	}
}
