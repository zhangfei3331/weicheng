using System.Collections.Generic;
using AGV.Messages;

namespace AGV.Actuator;

public interface IActuatorManager
{
	IEnumerable<IActuator> Devices { get; }

	int FrameLength { get; }

	string BoardName { get; }

	IEnumerable<OutputCode> LastOutputCodes { get; }

	IMessageHelper MessageHelper { get; set; }

	void Initialize();

	void MakeOutput(IEnumerable<OutputCode> outputCodes);

	void Action();

	void Close();
}
