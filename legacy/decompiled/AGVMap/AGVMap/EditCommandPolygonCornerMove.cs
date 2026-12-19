using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using AGVMap.MapObject;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class EditCommandPolygonCornerMove : EditCommandBase
{
	private IList<PolygonObject> dcMm55SZDH;

	private Point biymRLkIMd;

	private IList<int> o6VmggAS1c;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public EditCommandPolygonCornerMove(Point offset, IList<PolygonObject> objects, IList<int> index_list)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		dcMm55SZDH = new List<PolygonObject>(objects);
		biymRLkIMd = offset;
		o6VmggAS1c = index_list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoUndo(IMap map)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Point offset = default(Point);
		((Point)(ref offset))._002Ector(0.0 - ((Point)(ref biymRLkIMd)).X, 0.0 - ((Point)(ref biymRLkIMd)).Y);
		for (int i = 0; i < dcMm55SZDH.Count(); i++)
		{
			dcMm55SZDH[i].PointItemOffset(o6VmggAS1c[i], offset);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool DoRedo(IMap map)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < dcMm55SZDH.Count(); i++)
		{
			dcMm55SZDH[i].PointItemOffset(o6VmggAS1c[i], biymRLkIMd);
		}
		return true;
	}
}
