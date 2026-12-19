namespace AGV.State;

public interface IGoodsInformationProvider
{
	float GetHeight(string goodsId);

	float GetBaseHeight(string goodsId);

	GoodsState GetGoods(string id);

	GoodsState GetOrAddGoods(string id);
}
