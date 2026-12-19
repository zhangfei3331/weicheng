using System.Windows;
using AGV.Geometry;
using AGVMap.MapObject;

namespace AGVMap;

public interface IMap
{
	Size Size { get; }

	Vector Origin { get; }

	Point Map2Windows(MapPoint map);

	MapPoint Windows2Map(Point windows);

	void Add(MapObjectBase obj);

	void Remove(MapObjectBase obj);

	void AddObjectInMapAndLayer(MapObjectBase obj);

	void DeleteObjectsInMapAndLayer(MapObjectBase obj);
}
