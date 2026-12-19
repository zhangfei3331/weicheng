using System.Collections.Generic;
using System.Linq;

namespace AGV.State;

internal class StackStorageLine : StorageLine
{
	public override int FreeCount
	{
		get
		{
			int result = 0;
			ParkState[] storageBinsCore = base.StorageBinsCore;
			foreach (ParkState parkState in storageBinsCore)
			{
				if (parkState.StateType == StateType.StandBy)
				{
					result++;
					continue;
				}
				break;
			}
			return result;
		}
	}

	private StackStorageLine(string name, IEnumerable<ParkState> storagebins)
		: base(name, GetSortedStorageBins(storagebins))
	{
	}

	public override IEnumerable<ParkState> GetAllStorageBinsPut()
	{
		return GetStorageBinsWhichStandby().Reverse();
	}

	private IEnumerable<ParkState> GetStorageBinsWhichStandby()
	{
		ParkState[] storageBinsCore = StorageBinsCore;
		foreach (ParkState item in storageBinsCore)
		{
			if (item.StateType == StateType.StandBy)
			{
				yield return item;
				continue;
			}
			break;
		}
	}

	public override IEnumerable<ParkState> GetAllStorageBinsGet()
	{
		ParkState[] storageBinsCore = StorageBinsCore;
		foreach (ParkState item in storageBinsCore)
		{
			if (item.StateType != StateType.StandBy)
			{
				if (item.StateType != StateType.Busy)
				{
					break;
				}
				yield return item;
			}
		}
	}

	public override int GetIndex(ParkState storageBin)
	{
		return GetIndexOfStorageBin(storageBin);
	}

	private static int GetIndexOfStorageBin(ParkState storageBin)
	{
		if (IsStackStorageLine(storageBin))
		{
			string[] array = storageBin.StorageLine.Split(new char[1] { '#' });
			return int.Parse(array[1]);
		}
		return 0;
	}

	public static bool IsStackStorageLine(ParkState Storagebin)
	{
		return !string.IsNullOrWhiteSpace(Storagebin.StorageLine) && Storagebin.StorageLine.Contains("#");
	}

	private static bool TryGetStackStorageLineName(ParkState Storagebin, out string stackStorageLineName)
	{
		if (IsStackStorageLine(Storagebin))
		{
			string[] array = Storagebin.StorageLine.Split(new char[1] { '#' });
			stackStorageLineName = array[0];
			return true;
		}
		stackStorageLineName = null;
		return false;
	}

	private static IEnumerable<ParkState> GetSortedStorageBins(IEnumerable<ParkState> storagebin)
	{
		return storagebin.OrderBy((ParkState item) => GetIndexOfStorageBin(item));
	}

	public static IEnumerable<StorageLine> BuildStackStorageLines(IEnumerable<ParkState> bins)
	{
		Dictionary<string, List<ParkState>> lines = new Dictionary<string, List<ParkState>>();
		foreach (ParkState item in bins.Distinct())
		{
			if (TryGetStackStorageLineName(item, out var stackStorageLineName))
			{
				if (!lines.ContainsKey(stackStorageLineName))
				{
					lines.Add(stackStorageLineName, new List<ParkState>());
				}
				lines[stackStorageLineName].Add(item);
			}
			stackStorageLineName = null;
		}
		foreach (KeyValuePair<string, List<ParkState>> item2 in lines)
		{
			yield return new StackStorageLine(item2.Key, item2.Value);
		}
	}
}
