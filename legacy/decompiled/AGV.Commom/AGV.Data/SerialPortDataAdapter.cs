using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Threading;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public sealed class SerialPortDataAdapter : DataAdapterBase
{
	public static readonly int DefaultBaud;

	private SerialPort wixekGecEx;

	public override bool IsOpened
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return wixekGecEx.IsOpen;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SerialPortDataAdapter(string config)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector(SaaeI61kvh(config), H8JewU6s6c(config));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SerialPortDataAdapter(string port, int baud)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		wixekGecEx = new SerialPort(port, baud);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override bool WriteCore(byte[] buffer, int offset, int count)
	{
		try
		{
			if (!wixekGecEx.IsOpen)
			{
				Open();
			}
			wixekGecEx.Write(buffer, offset, count);
			return true;
		}
		catch
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int Read(byte[] buffer, int offset, int count)
	{
		try
		{
			if (SpinWait.SpinUntil(YxhenoSu0r, 1))
			{
				return wixekGecEx.Read(buffer, offset, count);
			}
		}
		catch
		{
		}
		return 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool YxhenoSu0r()
	{
		return wixekGecEx.BytesToRead > 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		wixekGecEx.Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Open()
	{
		try
		{
			wixekGecEx.Open();
			wixekGecEx.DiscardInBuffer();
			wixekGecEx.DiscardOutBuffer();
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string SaaeI61kvh(string P_0)
	{
		return P_0.Split(new char[1] { '@' })[0];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int H8JewU6s6c(string P_0)
	{
		string[] array = P_0.Split(new char[1] { '@' });
		if (array.Length > 1 && int.TryParse(array[1], out var result))
		{
			return result;
		}
		return DefaultBaud;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SerialPortDataAdapter()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		DefaultBaud = 56000;
	}
}
