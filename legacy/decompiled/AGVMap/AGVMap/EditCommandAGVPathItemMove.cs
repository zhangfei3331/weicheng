using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using AGVMap.MapObject;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class EditCommandAGVPathItemMove : EditCommandBase
{
	private IList<AGVPath> gd4mo5lf7G;

	private Point KI7mdeeXNa;

	private IList<int> rwKmBFSZO0;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EditCommandAGVPathItemMove(Point offset, IList<AGVPath> objects, IList<int> index_list)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		gd4mo5lf7G = new List<AGVPath>(objects);
		KI7mdeeXNa = offset;
		rwKmBFSZO0 = index_list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoUndo(IMap map)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Point offset = default(Point);
		((Point)(ref offset))._002Ector(0.0 - ((Point)(ref KI7mdeeXNa)).X, 0.0 - ((Point)(ref KI7mdeeXNa)).Y);
		for (int i = 0; i < gd4mo5lf7G.Count(); i++)
		{
			gd4mo5lf7G[i].PathItemOffset(rwKmBFSZO0[i], offset);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoRedo(IMap map)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < gd4mo5lf7G.Count(); i++)
		{
			gd4mo5lf7G[i].PathItemOffset(rwKmBFSZO0[i], KI7mdeeXNa);
		}
		return true;
	}
}
