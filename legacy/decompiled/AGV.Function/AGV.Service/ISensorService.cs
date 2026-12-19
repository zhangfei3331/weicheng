using System.Collections.Generic;
using AGV.Model;

namespace AGV.Service;

public interface ISensorService
{
	List<IItemsDisplay> GetSensors();

	List<ChekedBitDisplay> GetBitSensors();

	List<IItemsDisplay> GetActuators();

	List<ChekedBitDisplay> GetBitActuators();
}
