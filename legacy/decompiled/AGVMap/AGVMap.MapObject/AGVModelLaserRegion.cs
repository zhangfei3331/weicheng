using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Xml.Serialization;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class AGVModelLaserRegion : SpecialRegion
{
	public new static readonly SolidColorBrush BaseBrush;

	protected new static readonly SolidColorBrush SelectedBrush;

	private string SBcm9Rd67f;

	private bool X9KmL1TcR0;

	private bool MGDmhpQjd2;

	[XmlElement]
	public string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return SBcm9Rd67f;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (SBcm9Rd67f != value)
			{
				SBcm9Rd67f = value;
				OnPropertyChanged("Name", refreshNeeded: false);
			}
		}
	}

	[XmlAttribute]
	public bool IsRunSpace
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return X9KmL1TcR0;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (X9KmL1TcR0 != value)
			{
				X9KmL1TcR0 = value;
				OnPropertyChanged("IsRunSpace", refreshNeeded: true);
			}
		}
	}

	[XmlAttribute]
	public bool IsTouchDetect
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return MGDmhpQjd2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (MGDmhpQjd2 != value)
			{
				MGDmhpQjd2 = value;
				OnPropertyChanged("IsTouchDetect", refreshNeeded: true);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVModelLaserRegion()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVModelLaserRegion(int id)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(id, SpecialRegionType.激光防护区域);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel(int id, string name, int border, ObservableCollection<MapPoint> points, bool IsInRun, bool IsInCrash, MapLayer mapLayer)
	{
		IsRunSpace = IsInRun;
		IsTouchDetect = IsInCrash;
		CreateModel(id, border, 0u, points, mapLayer);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CreateModel2(int id, string name, int border, bool IsInRun, bool IsInCrash, MapLayer mapLayer)
	{
		IsRunSpace = IsInRun;
		IsTouchDetect = IsInCrash;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateShape(IMap map)
	{
		return CreateShapeCore(map, BaseBrush, IsEditMode: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override FrameworkElement CreateSelectedShape(IMap map)
	{
		return CreateShapeCore(map, SelectedBrush, IsEditMode: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static AGVModelLaserRegion()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		BaseBrush = Brushes.Red;
		SelectedBrush = Brushes.Purple;
	}
}
