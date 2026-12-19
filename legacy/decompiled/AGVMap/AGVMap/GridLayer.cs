using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using HelixToolkit.Wpf.SharpDX;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

internal class GridLayer : Canvas
{
	protected static readonly int XT7biuxNPp;

	protected static readonly double IZXbPe4FJs;

	protected static readonly int IRjbaLu5kI;

	private IMap yOYb1ffXUU;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GridLayer(IMap P_0)
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		((Canvas)this)._002Ector();
		yOYb1ffXUU = P_0;
		for (int i = -XT7biuxNPp; i <= XT7biuxNPp; i++)
		{
			((Panel)this).Children.Add((UIElement)(object)rG4bXBStf0(yOYb1ffXUU, new MapPoint(-XT7biuxNPp, i), new MapPoint(XT7biuxNPp, i)));
		}
		for (int j = -XT7biuxNPp; j <= XT7biuxNPp; j++)
		{
			((Panel)this).Children.Add((UIElement)(object)rG4bXBStf0(yOYb1ffXUU, new MapPoint(j, -XT7biuxNPp), new MapPoint(j, XT7biuxNPp)));
		}
		if ((yOYb1ffXUU as Map).IsEnable3DRendering)
		{
			ItemCollection items = ((ItemsControl)(yOYb1ffXUU as Map).view3d).Items;
			LineGeometryModel3D obj = new LineGeometryModel3D
			{
				Geometry = LineBuilder.GenerateGrid(XT7biuxNPp * 2),
				Transform = (Transform3D)new TranslateTransform3D((double)(-XT7biuxNPp), 0.0, (double)(-XT7biuxNPp))
			};
			((FrameworkElement)obj).Name = "Grid";
			obj.Thickness = 0.3;
			items.Add((object)obj);
			(yOYb1ffXUU as Map).view3d.ReAttach();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void mb3bhDbMbl()
	{
		if (!(yOYb1ffXUU as Map).IsEnable3DRendering)
		{
			return;
		}
		ItemCollection items = ((ItemsControl)(yOYb1ffXUU as Map).view3d).Items;
		IEnumerable<object> source = ((IEnumerable)items).Cast<object>().Where([MethodImpl(MethodImplOptions.NoInlining)] (object o) =>
		{
			return o is LineGeometryModel3D && ((FrameworkElement)(o as LineGeometryModel3D)).Name == "Grid";
		});
		if (source.Any())
		{
			items.Remove(source.First());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private FrameworkElement rG4bXBStf0(IMap P_0, MapPoint P_1, MapPoint P_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0095: Expected O, but got Unknown
		Line val = new Line();
		Point val2 = P_0.Map2Windows(P_1);
		val.X1 = ((Point)(ref val2)).X;
		val2 = P_0.Map2Windows(P_1);
		val.Y1 = ((Point)(ref val2)).Y;
		val2 = P_0.Map2Windows(P_2);
		val.X2 = ((Point)(ref val2)).X;
		val2 = P_0.Map2Windows(P_2);
		val.Y2 = ((Point)(ref val2)).Y;
		((Shape)val).Stroke = (Brush)(object)Brushes.Gray;
		((Shape)val).StrokeThickness = IZXbPe4FJs;
		DoubleCollection val3 = new DoubleCollection();
		val3.Add((double)IRjbaLu5kI);
		((Shape)val).StrokeDashArray = val3;
		return (FrameworkElement)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static GridLayer()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		XT7biuxNPp = 30;
		IZXbPe4FJs = 3.0;
		IRjbaLu5kI = 5;
	}
}
