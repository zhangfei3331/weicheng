using System.IO;

namespace AGV.CCMessage;

public interface ICCMessage
{
	void Load(byte[] data);

	void WriteTo(Stream stream);

	bool Ckecked();
}
