using AGV.Sensor;

namespace AGV.Actuator;

public interface IBitActuator : IBitDisplaySensor
{
	OutputSwitchValue OutputSwitchValue { get; set; }
}
