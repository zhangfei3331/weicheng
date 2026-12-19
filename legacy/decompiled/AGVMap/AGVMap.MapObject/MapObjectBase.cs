using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Serialization;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public abstract class MapObjectBase : IMapObject, INotifyPropertyChanged, IDrawObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass56_0
	{
		public FrameworkElement fe;

		public MapObjectBase _003C_003E4__this;

		public ToolTipEventHandler eventHandle;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass56_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CLazyLoadToolTip_003Eb__0(object s, ToolTipEventArgs e)
		{
			if (string.Equals(fe.ToolTip as string, " "))
			{
				fe.ToolTip = _003C_003E4__this.CreateToolTip();
				fe.ToolTipOpening -= eventHandle;
			}
		}
	}

	protected static readonly int DrawCrossThickness;

	[CompilerGenerated]
	private FrameworkElement Yp4jfb3fZO;

	[CompilerGenerated]
	private MapLayer c2MjUye8f5;

	private int hYSjw13mkr;

	private string vQ8j9Mr4aF;

	[CompilerGenerated]
	private ObjectType PMfjLrmr9A;

	private bool MbjjhowmKU;

	[CompilerGenerated]
	private PropertyChangedEventHandler WmrjX2BUCp;

	private bool m25jin06VT;

	private bool VMJjPExfcl;

	[Browsable(false)]
	[XmlIgnore]
	public FrameworkElement UIElement
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Yp4jfb3fZO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			Yp4jfb3fZO = value;
		}
	}

	[XmlIgnore]
	[Browsable(false)]
	public MapLayer MapLayer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return c2MjUye8f5;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			c2MjUye8f5 = value;
		}
	}

	[XmlIgnore]
	[Browsable(false)]
	public IMap Map
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return MapLayer.Map;
		}
	}

	[XmlAttribute]
	public int ObjectId
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return hYSjw13mkr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (hYSjw13mkr != value)
			{
				hYSjw13mkr = value;
				OnPropertyChanged("ObjectId", refreshNeeded: false);
			}
		}
	}

	[XmlAttribute]
	public string Groups
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return vQ8j9Mr4aF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (vQ8j9Mr4aF != value)
			{
				vQ8j9Mr4aF = value;
				OnPropertyChanged("Group", refreshNeeded: false);
			}
		}
	}

	[XmlIgnore]
	[Browsable(false)]
	public ObjectType ObjectType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return PMfjLrmr9A;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			PMfjLrmr9A = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public bool IsVisible
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return m25jin06VT;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (m25jin06VT != value)
			{
				m25jin06VT = value;
				OnPropertyChanged("Visibility", refreshNeeded: true);
			}
		}
	}

	[XmlIgnore]
	[Browsable(false)]
	public bool IsSelected
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return VMJjPExfcl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (VMJjPExfcl != value)
			{
				VMJjPExfcl = value;
				OnPropertyChanged("Selected", refreshNeeded: true);
			}
		}
	}

	public virtual string Description
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = WmrjX2BUCp;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref WmrjX2BUCp, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = WmrjX2BUCp;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref WmrjX2BUCp, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetRefreshNeeded()
	{
		MbjjhowmKU = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected MapObjectBase(int objectId, ObjectType type)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
		hYSjw13mkr = objectId;
		ObjectType = type;
		m25jin06VT = true;
		vQ8j9Mr4aF = "";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetMapObjetQuite(int objectId, MapLayer layer)
	{
		hYSjw13mkr = objectId;
		MapLayer = layer;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void ModifiedObjectId(int id)
	{
		hYSjw13mkr = ObjectId;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ForcedRefresh()
	{
		MbjjhowmKU = true;
		Refresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnPropertyChanged(string propertyName, bool refreshNeeded)
	{
		if (refreshNeeded)
		{
			MbjjhowmKU = true;
		}
		if (WmrjX2BUCp != null)
		{
			WmrjX2BUCp(this, new PropertyChangedEventArgs(propertyName));
		}
		Refresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void OFij83cnPf()
	{
		if (UIElement != null)
		{
			((UIElement)UIElement).Visibility = (Visibility)(!IsVisible);
		}
		if ((Map as Map).IsEnable3DRendering && (this as I3DObject).UIelement3d != null)
		{
			((UIElement)(this as I3DObject).UIelement3d).Visibility = (Visibility)(!IsVisible);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Refresh()
	{
		if (MapLayer == null || Map == null)
		{
			return;
		}
		if (MbjjhowmKU)
		{
			Map.Remove(this);
			UIElement = null;
			if (this is I3DObject)
			{
				(this as I3DObject).UIelement3d = null;
			}
			MbjjhowmKU = false;
		}
		if (UIElement == null)
		{
			if (IsSelected)
			{
				UIElement = CreateSelectedShape(Map);
			}
			else
			{
				UIElement = CreateShape(Map);
			}
			if ((Map as Map).IsEnable3DRendering && (this as I3DObject).UIelement3d == null)
			{
				if (IsSelected)
				{
					(this as I3DObject).UIelement3d = (this as I3DObject).CreateSelectedShape3D(Map);
				}
				else
				{
					(this as I3DObject).UIelement3d = (this as I3DObject).CreateShape3D(Map);
				}
			}
			Map.Add(this);
		}
		OFij83cnPf();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual string CreateToolTip()
	{
		return ToString();
	}

	protected abstract FrameworkElement CreateShape(IMap map);

	protected abstract FrameworkElement CreateSelectedShape(IMap map);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return $"{ObjectId}@{ObjectType}";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MapObjectBase JudgeWhichItemisClicking(MapPoint mapPoint, MapLayer mapLayer)
	{
		foreach (MapObjectBase mapObject in mapLayer.MapObjects)
		{
			if (((UIElement)mapObject.UIElement).IsMouseOver && !(mapObject is MainStreamNode))
			{
				return mapObject;
			}
		}
		return null;
	}

	public abstract bool ObjectinRect(Rect range);

	public abstract void Move(Point offset);

	public abstract IDrawObject Clone(int id);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void CopyValueFromOther(MapObjectBase other)
	{
		MapLayer = other.MapLayer;
		SetRefreshNeeded();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void LoadCompleted()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool CheckIDs(IEnumerable<MapObjectBase> mapObjects, out string message)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (MapObjectBase mapObject in mapObjects)
		{
			if (hashSet.Contains(mapObject.ObjectId))
			{
				message = "ID 重复" + mapObject.ObjectId;
				return false;
			}
			hashSet.Add(mapObject.ObjectId);
		}
		message = "";
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void LazyLoadToolTip(FrameworkElement fe)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		_003C_003Ec__DisplayClass56_0 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass56_0();
		CS_0024_003C_003E8__locals12.fe = fe;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.fe.ToolTip = " ";
		CS_0024_003C_003E8__locals12.eventHandle = null;
		CS_0024_003C_003E8__locals12.eventHandle = (ToolTipEventHandler)([MethodImpl(MethodImplOptions.NoInlining)] (object s, ToolTipEventArgs e) =>
		{
			if (string.Equals(CS_0024_003C_003E8__locals12.fe.ToolTip as string, " "))
			{
				CS_0024_003C_003E8__locals12.fe.ToolTip = CS_0024_003C_003E8__locals12._003C_003E4__this.CreateToolTip();
				CS_0024_003C_003E8__locals12.fe.ToolTipOpening -= CS_0024_003C_003E8__locals12.eventHandle;
			}
		});
		CS_0024_003C_003E8__locals12.fe.ToolTipOpening += CS_0024_003C_003E8__locals12.eventHandle;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MapObjectBase()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		DrawCrossThickness = 8;
	}
}
