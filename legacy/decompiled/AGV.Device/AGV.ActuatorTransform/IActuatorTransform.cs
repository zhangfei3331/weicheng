using System.Collections.Generic;
using AGV.Actuator;

namespace AGV.ActuatorTransform;

public interface IActuatorTransform
{
	bool CanTransform(OutputCode outputCode);

	IEnumerable<OutputCode> Transform(OutputCode outputCode);

	void Config();

	void Close();

	void Refresh();
}
