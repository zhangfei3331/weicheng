using System.Collections.Generic;

namespace AGV.Sensor;

public interface IBitDisplaySensor
{
	IEnumerable<BitDisplay> BitDisplays { get; }
}
