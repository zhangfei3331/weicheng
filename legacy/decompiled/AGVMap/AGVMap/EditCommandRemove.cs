using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGVMap.MapObject;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class EditCommandRemove : EditCommandBase
{
	private IEnumerable<MapObjectBase> C76m3y5u8W;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EditCommandRemove(IEnumerable<MapObjectBase> objects)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		C76m3y5u8W = new List<MapObjectBase>(objects);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoUndo(IMap map)
	{
		foreach (MapObjectBase item in C76m3y5u8W)
		{
			map.AddObjectInMapAndLayer(item);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoRedo(IMap map)
	{
		foreach (MapObjectBase item in C76m3y5u8W)
		{
			map.DeleteObjectsInMapAndLayer(item);
		}
		return true;
	}
}
