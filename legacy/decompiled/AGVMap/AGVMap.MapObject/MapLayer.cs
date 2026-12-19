using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Xml.Serialization;
using AGV.Geometry;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class MapLayer
{
	[CompilerGenerated]
	private List<MapObjectBase> aBnOpDyvei;

	[CompilerGenerated]
	private int GuHOtUXijy;

	[CompilerGenerated]
	private string SaFOn3Rlgo;

	private static XmlSerializer xsfOAIrK3g;

	[CompilerGenerated]
	private IMap v1POY7nNB4;

	[XmlElement(ElementName = "ArcShape", Type = typeof(ArcShape), IsNullable = true)]
	[XmlElement(ElementName = "LineShape", Type = typeof(LineShape), IsNullable = true)]
	[XmlElement(ElementName = "VelocityRegion", Type = typeof(VelocityRegion), IsNullable = true)]
	[XmlElement(ElementName = "Obstruction", Type = typeof(Obstruction), IsNullable = true)]
	[XmlElement(ElementName = "AGVPath", Type = typeof(AGVPath), IsNullable = true)]
	[XmlElement(ElementName = "EllipseShape", Type = typeof(EllipseShape), IsNullable = true)]
	[XmlElement(ElementName = "Text", Type = typeof(Text), IsNullable = true)]
	[XmlElement(ElementName = "Park", Type = typeof(Park), IsNullable = true)]
	[XmlElement(ElementName = "PathPoint", Type = typeof(PathPoint), IsNullable = true)]
	[XmlElement(ElementName = "AGVModel", Type = typeof(AGVModel), IsNullable = true)]
	[XmlElement(ElementName = "Mark", Type = typeof(Mark), IsNullable = true)]
	[XmlElement(ElementName = "ControlRegion", Type = typeof(ControlRegion), IsNullable = true)]
	[XmlElement(ElementName = "OutputCodeRegion", Type = typeof(OutputCodeRegion), IsNullable = true)]
	[XmlElement(ElementName = "MainStreamLine", Type = typeof(MainStreamLine), IsNullable = true)]
	[XmlElement(ElementName = "MainStreamNode", Type = typeof(MainStreamNode), IsNullable = true)]
	[XmlElement(ElementName = "Coordinate", Type = typeof(Coordinate), IsNullable = true)]
	[XmlElement(ElementName = "MapBorder", Type = typeof(MapBorder), IsNullable = true)]
	[XmlElement(ElementName = "dxfbox", Type = typeof(dxfbox), IsNullable = true)]
	public List<MapObjectBase> MapObjects
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return aBnOpDyvei;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			aBnOpDyvei = value;
		}
	}

	[XmlAttribute]
	public int Index
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GuHOtUXijy;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GuHOtUXijy = value;
		}
	}

	[XmlAttribute]
	public string Name
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SaFOn3Rlgo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SaFOn3Rlgo = value;
		}
	}

	[XmlIgnore]
	public IMap Map
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return v1POY7nNB4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			v1POY7nNB4 = value;
		}
	}

	public IEnumerable<MapObjectBase> SelectedMapObjects
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return MapObjects.Where([MethodImpl(MethodImplOptions.NoInlining)] (MapObjectBase item) =>
			{
				return item.IsSelected;
			}).ToArray();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MapLayer LoadFile(string xmlFile)
	{
		using FileStream fileStream = new FileStream(xmlFile, FileMode.Open);
		return (MapLayer)xsfOAIrK3g.Deserialize((Stream)fileStream);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ToXml(string xml)
	{
		using FileStream fileStream = new FileStream(xml, FileMode.Create);
		xsfOAIrK3g.Serialize((Stream)fileStream, (object)this);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Refresh(bool isForcedRefresh = false)
	{
		foreach (MapObjectBase mapObject in MapObjects)
		{
			mapObject.MapLayer = this;
			if (isForcedRefresh)
			{
				mapObject.ForcedRefresh();
			}
			else
			{
				mapObject.Refresh();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetVisualable(bool show)
	{
		foreach (MapObjectBase mapObject in MapObjects)
		{
			mapObject.IsVisible = show;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetFreeId(Type type)
	{
		int num = 0;
		foreach (MapObjectBase mapObject in MapObjects)
		{
			if (type.IsInstanceOfType(mapObject) && mapObject.ObjectId > num)
			{
				num = mapObject.ObjectId;
			}
		}
		return num + 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int GetFreeId<T>()
	{
		return GetFreeId(typeof(T));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CheckIdExists(Type type, int id)
	{
		foreach (MapObjectBase mapObject in MapObjects)
		{
			if (type.IsInstanceOfType(mapObject) && mapObject.ObjectId == id)
			{
				return true;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapLayer()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MapLayer()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		xsfOAIrK3g = new XmlSerializer(typeof(MapLayer), new Type[4]
		{
			typeof(Size),
			typeof(Vector),
			typeof(OutputCode),
			typeof(Region)
		});
	}
}
