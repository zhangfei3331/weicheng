using System.Windows;

namespace AGVMap.MapObject;

public interface IDrawObject
{
	bool IsSelected { get; }

	bool ObjectinRect(Rect rect);

	void Move(Point offset);

	IDrawObject Clone(int id);
}
