using System.Collections.Generic;
using System.Linq;

namespace AGV.State;

public abstract class StorageLine
{
	public string Name { get; private set; }

	protected ParkState[] StorageBinsCore { get; private set; }

	public IEnumerable<ParkState> StorageBins
	{
		get
		{
			ParkState[] storageBinsCore = StorageBinsCore;
			for (int i = 0; i < storageBinsCore.Length; i++)
			{
				yield return storageBinsCore[i];
			}
		}
	}

	public int Count => StorageBinsCore.Length;

	public abstract int FreeCount { get; }

	protected StorageLine(string name, IEnumerable<ParkState> bins)
	{
		Name = name;
		bins = bins.ToArray();
		foreach (ParkState bin in bins)
		{
			bin.ParentLine = this;
		}
		StorageBinsCore = bins.ToArray();
	}

	public bool IsFree()
	{
		ParkState[] storageBinsCore = StorageBinsCore;
		foreach (ParkState parkState in storageBinsCore)
		{
			if (parkState.StateType != StateType.StandBy)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsPlaned()
	{
		ParkState[] storageBinsCore = StorageBinsCore;
		foreach (ParkState parkState in storageBinsCore)
		{
			if (parkState.StateType == StateType.WaitingIn || parkState.StateType == StateType.WaitingOut)
			{
				return true;
			}
		}
		return false;
	}

	public int GetBusyCount()
	{
		int result = 0;
		ParkState[] storageBinsCore = StorageBinsCore;
		foreach (ParkState parkState in storageBinsCore)
		{
			if (parkState.StateType == StateType.Busy)
			{
				result++;
			}
		}
		return result;
	}

	public virtual ParkState GetParkStateForPut()
	{
		return GetAllStorageBinsPut().FirstOrDefault();
	}

	public abstract IEnumerable<ParkState> GetAllStorageBinsPut();

	public virtual ParkState GetParkStateForGet()
	{
		return GetAllStorageBinsGet().FirstOrDefault();
	}

	public abstract IEnumerable<ParkState> GetAllStorageBinsGet();

	public bool CheckGoods(string goods)
	{
		if (IsFree() || string.IsNullOrWhiteSpace(goods))
		{
			return false;
		}
		foreach (ParkState item in StorageBinsCore.Where((ParkState item) => item.StateType == StateType.Busy || item.StateType == StateType.WaitingOut))
		{
			if (item.CheckGoods(goods))
			{
				return true;
			}
		}
		foreach (ParkState item2 in StorageBinsCore.Where((ParkState item) => item.StateType == StateType.WaitingIn))
		{
			if (item2.CheckWaitingInGoods(goods))
			{
				return true;
			}
		}
		return false;
	}

	public static Dictionary<string, StorageLine> BuildStorageLines(IEnumerable<ParkState> bins)
	{
		Dictionary<string, StorageLine> dictionary = new Dictionary<string, StorageLine>();
		foreach (StorageLine item in StackStorageLine.BuildStackStorageLines(bins))
		{
			dictionary.Add(item.Name, item);
		}
		return dictionary;
	}

	public abstract int GetIndex(ParkState storageBin);
}
