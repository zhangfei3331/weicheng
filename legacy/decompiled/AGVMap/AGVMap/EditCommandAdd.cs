using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGVMap.MapObject;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class EditCommandAdd : EditCommandBase
{
	private IEnumerable<MapObjectBase> xM1mWf5Clw;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EditCommandAdd(IEnumerable<MapObjectBase> objects)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		xM1mWf5Clw = new List<MapObjectBase>(objects);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoUndo(IMap map)
	{
		foreach (MapObjectBase item in xM1mWf5Clw)
		{
			map.DeleteObjectsInMapAndLayer(item);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoRedo(IMap map)
	{
		foreach (MapObjectBase item in xM1mWf5Clw)
		{
			map.AddObjectInMapAndLayer(item);
		}
		return true;
	}
}
