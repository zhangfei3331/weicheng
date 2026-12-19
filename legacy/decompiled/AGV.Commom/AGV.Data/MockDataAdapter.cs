using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public class MockDataAdapter : DataAdapterBase
{
	[CompilerGenerated]
	private byte[] xE4e2SmgCP;

	[CompilerGenerated]
	private TimeSpan V9Oe89ysKb;

	public byte[] PredineData
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xE4e2SmgCP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xE4e2SmgCP = value;
		}
	}

	public TimeSpan DataInterval
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return V9Oe89ysKb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			V9Oe89ysKb = value;
		}
	}

	public override bool IsOpened
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockDataAdapter()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		DataInterval = TimeSpan.FromMilliseconds(10.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockDataAdapter(string message)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector();
		PredineData = GetDataFormString(message);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Open()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Read(byte[] buffer, int offset, int count)
	{
		SpinWait.SpinUntil([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			return false;
		}, DataInterval);
		Array.Copy(PredineData, 0, buffer, offset, PredineData.Length);
		return PredineData.Length;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override bool WriteCore(byte[] buffer, int offset, int count)
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] GetDataFormString(string message)
	{
		string[] array = message.Split(new char[1] { '-' });
		byte[] array2 = new byte[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = byte.Parse(array[i], NumberStyles.HexNumber);
		}
		return null;
	}
}
