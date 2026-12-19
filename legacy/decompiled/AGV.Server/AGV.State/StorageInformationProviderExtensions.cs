using System.Collections.Generic;

namespace AGV.State;

public static class StorageInformationProviderExtensions
{
	public static IEnumerable<ParkState> GetStorageBins(this IStorageInformationProvider provider, IEnumerable<string> parkIds)
	{
		foreach (string item in parkIds)
		{
			ParkState value = provider.GetStorageBin(item);
			if (value != null)
			{
				yield return value;
			}
		}
	}

	public static IEnumerable<ParkState> GetStorageBins(this IStorageInformationProvider provider, IEnumerable<string> parkIds, StateType stateType)
	{
		foreach (string item in parkIds)
		{
			ParkState value = provider.GetStorageBin(item);
			if (value != null && value.StateType == stateType)
			{
				yield return value;
			}
		}
	}

	public static ParkState GetFirstStorageBin(this IStorageInformationProvider provider, IEnumerable<string> parkIds, StateType stateType)
	{
		foreach (string parkId in parkIds)
		{
			ParkState storageBin = provider.GetStorageBin(parkId);
			if (storageBin != null && storageBin.StateType == stateType)
			{
				return storageBin;
			}
		}
		return null;
	}
}
