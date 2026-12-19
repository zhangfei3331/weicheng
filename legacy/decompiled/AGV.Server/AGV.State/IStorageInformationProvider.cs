using System.Collections.Generic;

namespace AGV.State;

public interface IStorageInformationProvider
{
	ParkState GetStorageBin(string idOrName);

	StorageLine GetStorageLine(string id);

	IEnumerable<StorageLine> GetAllStorageLines();

	IEnumerable<ParkState> GetAllStorageBins();

	bool IsLocked(int lockGroup);
}
