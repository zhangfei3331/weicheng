using System.Collections.Generic;

namespace AGV.Actuator;

public interface IActuator
{
	IEnumerable<OutputType> OutputTypes { get; }

	int DataLength { get; }

	bool Apply(OutputCode outputCode);

	int CopyTo(byte[] data, int offset);

	void Action();

	void Clear();

	void Config();

	void Close();
}
