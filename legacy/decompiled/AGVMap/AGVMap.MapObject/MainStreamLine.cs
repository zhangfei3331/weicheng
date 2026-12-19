using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Xml.Serialization;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class MainStreamLine : LineShape
{
	protected new static readonly SolidColorBrush BaseBrush;

	protected new static readonly int BaseThickness;

	protected new static readonly SolidColorBrush SelectedBrush;

	private int JjVmzCPL7C;

	private int Wd8O68GVty;

	[XmlAttribute]
	public int Index1
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return JjVmzCPL7C;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (JjVmzCPL7C != value)
			{
				JjVmzCPL7C = value;
				OnPropertyChanged("Index1", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public int Index2
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Wd8O68GVty;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (Wd8O68GVty != value)
			{
				Wd8O68GVty = value;
				OnPropertyChanged("Index2", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainStreamLine(int id, int index1, int index2, IEnumerable<MapObjectBase> mappObjects, MapLayer mapLayer)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(id);
		JjVmzCPL7C = index1;
		Wd8O68GVty = index2;
		MapPoint position = mappObjects.OfType<MainStreamNode>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode P_0) =>
		{
			return P_0.ObjectId == JjVmzCPL7C;
		}).First()
			.Position;
		MapPoint position2 = mappObjects.OfType<MainStreamNode>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode P_0) =>
		{
			return P_0.ObjectId == Wd8O68GVty;
		}).First()
			.Position;
		SetLineObjectQuirt(position, position2);
		CreateModel(id, mapLayer);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainStreamLine()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainStreamLine(int objectId)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(objectId, ObjectType.主干道线段);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public new FrameworkElement CreateShapeCore(IMap map, SolidColorBrush color, int Thickness)
	{
		return base.CreateShapeCore(map, color, Thickness);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return CreateShapeCore(map, BaseBrush, BaseThickness);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return CreateShapeCore(map, SelectedBrush, BaseThickness * 2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RefreshAsNode()
	{
		_start = (base.Map as Map).Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode P_0) =>
		{
			return P_0.ObjectId == JjVmzCPL7C;
		}).First()
			.Position;
		_end = (base.Map as Map).Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode P_0) =>
		{
			return P_0.ObjectId == Wd8O68GVty;
		}).First()
			.Position;
		OnPropertyChanged("Position", refreshNeeded: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		MainStreamLine mainStreamLine = new MainStreamLine(id);
		mainStreamLine.CopyValueFromOther(this);
		mainStreamLine.JjVmzCPL7C = Index1;
		mainStreamLine.Wd8O68GVty = Index2;
		return mainStreamLine;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MainStreamLine()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Black;
		BaseThickness = 5;
		SelectedBrush = Brushes.Red;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool TPVmIbQyxR(MainStreamNode P_0)
	{
		return P_0.ObjectId == JjVmzCPL7C;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool OQJmeD0TZS(MainStreamNode P_0)
	{
		return P_0.ObjectId == Wd8O68GVty;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool LN3mstPMXl(MainStreamNode P_0)
	{
		return P_0.ObjectId == JjVmzCPL7C;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool rnRmDdlqEZ(MainStreamNode P_0)
	{
		return P_0.ObjectId == Wd8O68GVty;
	}
}
