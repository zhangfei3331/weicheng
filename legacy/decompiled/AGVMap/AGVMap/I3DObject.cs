using HelixToolkit.Wpf.SharpDX;

namespace AGVMap;

public interface I3DObject
{
	Element3D UIelement3d { get; set; }

	Element3D CreateShape3D(IMap map);

	Element3D CreateSelectedShape3D(IMap map);
}
