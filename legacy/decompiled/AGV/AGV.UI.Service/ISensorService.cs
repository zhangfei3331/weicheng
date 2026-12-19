using System.Collections.Generic;
using AGV.UI.Model;

namespace AGV.UI.Service;

public interface ISensorService
{
	List<IItemsDisplay> GetSensors();

	List<ChekedBitDisplay> GetBitSensors();

	List<IItemsDisplay> GetActuators();

	List<ChekedBitDisplay> GetBitActuators();
}
