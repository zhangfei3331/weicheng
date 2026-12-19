using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using AGVMap.MapObject;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class EditCommandMove : EditCommandBase
{
	private IEnumerable<IDrawObject> rGfmVWwp18;

	private Point Ktwm2wkGVM;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EditCommandMove(Point offset, IEnumerable<IDrawObject> objects)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		rGfmVWwp18 = new List<IDrawObject>(objects);
		Ktwm2wkGVM = offset;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoUndo(IMap map)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Point offset = default(Point);
		((Point)(ref offset))._002Ector(0.0 - ((Point)(ref Ktwm2wkGVM)).X, 0.0 - ((Point)(ref Ktwm2wkGVM)).Y);
		foreach (IDrawObject item in rGfmVWwp18)
		{
			item.Move(offset);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoRedo(IMap map)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		foreach (IDrawObject item in rGfmVWwp18)
		{
			item.Move(Ktwm2wkGVM);
		}
		return true;
	}
}
