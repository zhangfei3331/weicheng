using System.Linq;

namespace AGV.State;

public static class StorageBinExtensions
{
	public static bool CheckWaitingInGoods(this ParkState storageBin, string goods)
	{
		return GoodsContainerState.GetGoodsList(storageBin.WaitingInGoods).Contains(goods);
	}

	public static void ClearStatus(this ParkState storageBin)
	{
		storageBin.StateType = StateType.StandBy;
		storageBin.Goods = "";
		storageBin.RunStatus.ClearAll();
	}
}
