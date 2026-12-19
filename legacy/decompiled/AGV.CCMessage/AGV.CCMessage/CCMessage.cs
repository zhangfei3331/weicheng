using System;
using System.IO;
using Google.Protobuf;

namespace AGV.CCMessage;

public abstract class CCMessage : ICCMessage
{
	private bool _checked;

	private byte[] data = new byte[4096];

	public bool Ckecked()
	{
		return _checked;
	}

	public void Load(byte[] data)
	{
		if (data != null && data.Length > 6)
		{
			ushort num = BitConverter.ToUInt16(data, 0);
			if (data.Length >= num + 6 && CRC32.Compute(data, 2, num) == BitConverter.ToUInt32(data, 2 + num))
			{
				try
				{
					Transact(data, 2, num);
					_checked = true;
					return;
				}
				catch
				{
				}
			}
		}
		_checked = false;
	}

	protected abstract void Transact(byte[] data, int offset, int length);

	public void WriteTo(Stream stream)
	{
		IMessage message = GetMessage();
		ushort num = (ushort)message.CalculateSize();
		BinaryWriter binaryWriter = new BinaryWriter(stream);
		binaryWriter.Write(num);
		using (MemoryStream output = new MemoryStream(data))
		{
			message.WriteTo(output);
		}
		binaryWriter.Write(data, 0, num);
		uint value = CRC32.Compute(data, 0, num);
		binaryWriter.Write(value);
	}

	protected abstract IMessage GetMessage();
}
