using System.Runtime.CompilerServices;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public abstract class DataAdapterBase : IDataAdapter
{
	public abstract bool IsOpened { get; }

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Write(byte[] buffer)
	{
		return WriteCore(buffer, 0, buffer.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Write(byte[] buffer, int offset, int count)
	{
		return WriteCore(buffer, offset, count);
	}

	public abstract int Read(byte[] buffer, int offset, int count);

	protected abstract bool WriteCore(byte[] buffer, int offset, int count);

	public abstract void Close();

	public abstract void Open();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DataAdapterBase CreateDataAdapter(string info)
	{
		return DataAdapterFactory.Create(info) as DataAdapterBase;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected DataAdapterBase()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
	}
}
