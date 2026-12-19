using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace AGV.State;

public abstract class GoodsContainerState : StateBaseWithStateType
{
	private class GoodsContainer
	{
		private List<string> _list = new List<string>();

		public string Goods { get; private set; }

		public int Count => _list.Count;

		public GoodsContainer(string goods)
		{
			_list = GetGoodsList(goods).ToList();
			RefreshGoods();
		}

		public void Append(GoodsContainer other, int count)
		{
			IEnumerable<string> collection = ((count > 0 && other.Count > count) ? other._list.Skip(other._list.Count - count) : other._list);
			_list.AddRange(collection);
			RefreshGoods();
		}

		public void Remove(int count)
		{
			if (count <= 0 || _list.Count <= count)
			{
				_list.Clear();
			}
			else
			{
				_list.RemoveRange(_list.Count - count, count);
			}
			RefreshGoods();
		}

		private void RefreshGoods()
		{
			Goods = string.Join(";", _list);
		}

		public bool Contains(string goods)
		{
			return _list.Contains(goods);
		}
	}

	private GoodsContainer _container = new GoodsContainer("");

	public virtual string Goods
	{
		get
		{
			return _container.Goods;
		}
		set
		{
			if (!string.Equals(value, _container.Goods))
			{
				Interlocked.Exchange(ref _container, new GoodsContainer(value));
				MarkDirty();
			}
		}
	}

	public int GoodsCount => _container.Count;

	public GoodsContainerState(string id, ObjectType objectType)
		: base(id, objectType)
	{
	}

	public bool CheckGoods(string goods)
	{
		return _container.Contains(goods);
	}

	public static IEnumerable<string> GetGoodsList(string source)
	{
		if (string.IsNullOrEmpty(source))
		{
			yield break;
		}
		StringBuilder result = new StringBuilder();
		foreach (char item in source)
		{
			if (item == ';')
			{
				if (result.Length > 0)
				{
					yield return result.ToString();
					result = new StringBuilder();
				}
			}
			else
			{
				result.Append(item);
			}
		}
		if (result.Length > 0)
		{
			yield return result.ToString();
		}
	}

	protected static void TransportGoods(GoodsContainerState source, GoodsContainerState target, int transportCount)
	{
		GoodsContainer goodsContainer = new GoodsContainer(source.Goods);
		GoodsContainer goodsContainer2 = new GoodsContainer(target.Goods);
		goodsContainer2.Append(goodsContainer, transportCount);
		goodsContainer.Remove(transportCount);
		Interlocked.Exchange(ref source._container, goodsContainer);
		Interlocked.Exchange(ref target._container, goodsContainer2);
		if (source.GetType() == typeof(ParkState))
		{
			source.StateType = ((source.GoodsCount == 0) ? StateType.StandBy : StateType.Busy);
		}
		if (target.GetType() == typeof(ParkState))
		{
			target.StateType = StateType.Busy;
		}
		source.MarkDirty();
		target.MarkDirty();
	}
}
