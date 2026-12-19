using System;
using System.Runtime.CompilerServices;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public abstract class DataSensor : SensorBase, ISensor
{
	[CompilerGenerated]
	private int gpL3OXA5vh;

	protected int Offset
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gpL3OXA5vh;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			gpL3OXA5vh = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected DataSensor(int dataLength)
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(dataLength);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual int SetOffset(int offset)
	{
		Offset = offset;
		return base.DataLength;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Refresh(byte[] data, TimeSpan dataSpan)
	{
		Array.Copy(data, Offset, base.Data, 0, base.DataLength);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected int ReadInt32(int offfset = 0)
	{
		return base.ByteData.ReadInt32(offfset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected short ReadInt16(int offset = 0)
	{
		return base.ByteData.ReadInt16(offset);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected int ReadUInt12(int offset = 0)
	{
		return (ushort)base.ByteData.ReadInt16(offset) & 0xFFF;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool GetBitState(int bitIndex)
	{
		if (bitIndex < 0)
		{
			return false;
		}
		int num = bitIndex / 8;
		int num2 = 1 << bitIndex % 8;
		return (base.Data[num] & num2) == num2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static bool GetBitState(byte[] data, int bitIndex)
	{
		if (bitIndex < 0)
		{
			return false;
		}
		int num = bitIndex / 8;
		int num2 = 1 << bitIndex % 8;
		return (data[num] & num2) == num2;
	}
}
