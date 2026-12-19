using System.Windows;

namespace AGVMap.MapObject;

public interface IMapObject
{
	ObjectType ObjectType { get; }

	FrameworkElement UIElement { get; }

	int ObjectId { get; }
}
