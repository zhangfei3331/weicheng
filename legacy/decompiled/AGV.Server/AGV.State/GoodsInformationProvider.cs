using System.Collections.Generic;
using System.Linq;

namespace AGV.State;

public static class GoodsInformationProvider
{
	public static float GetGoodsHeight(this IGoodsInformationProvider provider, ParkState park, int count)
	{
		if (string.IsNullOrWhiteSpace(park.Goods))
		{
			return 0f;
		}
		string[] array = park.Goods.Split(new char[1] { ';' });
		IEnumerable<string> enumerable = null;
		enumerable = ((count == 0) ? array : ((count <= 0) ? array.Reverse().Skip(count * -1) : array.Take(count)));
		return enumerable.Sum((string item) => provider.GetHeight(item));
	}
}
