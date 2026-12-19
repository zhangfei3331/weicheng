using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Xml.Serialization;
using AGVMap.MapObject;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class MapConfig
{
	public static readonly int INITIAL_VIEWABLE_AREA;

	[CompilerGenerated]
	private double nisbn7l3sB;

	[CompilerGenerated]
	private double fVubA8GQnQ;

	[CompilerGenerated]
	private double d85bYars7f;

	[CompilerGenerated]
	private double xnvbrdlowb;

	[CompilerGenerated]
	private MapLayer[] xkGbvyXQrE;

	private static XmlSerializer QrgbcU4epf;

	[XmlAttribute]
	public double Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return nisbn7l3sB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			nisbn7l3sB = value;
		}
	}

	[XmlAttribute]
	public double Height
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return fVubA8GQnQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			fVubA8GQnQ = value;
		}
	}

	[XmlAttribute]
	public double X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return d85bYars7f;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			d85bYars7f = value;
		}
	}

	[XmlAttribute]
	public double Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xnvbrdlowb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xnvbrdlowb = value;
		}
	}

	[XmlElement]
	public MapLayer[] Layers
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xkGbvyXQrE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xkGbvyXQrE = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MapConfig LoadFile(string xmlFile)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			using FileStream fileStream = new FileStream(xmlFile, FileMode.Open);
			MapConfig mapConfig = (MapConfig)QrgbcU4epf.Deserialize((Stream)fileStream);
			MapLayer[] layers = mapConfig.Layers;
			for (int i = 0; i < layers.Length; i++)
			{
				foreach (MapObjectBase mapObject in layers[i].MapObjects)
				{
					mapObject.LoadCompleted();
				}
			}
			return mapConfig;
		}
		catch (Exception ex)
		{
			MessageBox.Show("读取档案有错误:" + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ToXml(string xml)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			using (FileStream fileStream = new FileStream(xml, FileMode.Create))
			{
				QrgbcU4epf.Serialize((Stream)fileStream, (object)this);
			}
			return true;
		}
		catch (Exception ex)
		{
			MessageBox.Show("生成档案有错误:" + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MapConfig CreateDefaultMapConfig()
	{
		MapConfig mapConfig = new MapConfig();
		mapConfig.X = (float)INITIAL_VIEWABLE_AREA * 0.5f;
		mapConfig.Y = (float)INITIAL_VIEWABLE_AREA * 0.5f;
		mapConfig.Height = INITIAL_VIEWABLE_AREA;
		mapConfig.Width = INITIAL_VIEWABLE_AREA;
		MapLayer mapLayer = new MapLayer
		{
			Name = "Coordinate",
			Index = 0,
			MapObjects = new List<MapObjectBase>
			{
				new Coordinate
				{
					Points = new ObservableCollection<MapPoint>
					{
						new MapPoint(0.0, 0.0),
						new MapPoint(2.95, 0.0),
						new MapPoint(2.9, 0.05),
						new MapPoint(3.0, 0.0),
						new MapPoint(2.9, -0.05),
						new MapPoint(2.95, 0.0),
						new MapPoint(0.0, 0.0),
						new MapPoint(0.0, 2.95),
						new MapPoint(-0.05, 2.9),
						new MapPoint(0.0, 3.0),
						new MapPoint(0.05, 2.9),
						new MapPoint(0.0, 2.95),
						new MapPoint(0.0, 0.0)
					}
				}
			}
		};
		MapLayer mapLayer2 = new MapLayer
		{
			Name = "Mark",
			Index = 1,
			MapObjects = new List<MapObjectBase>()
		};
		MapLayer mapLayer3 = new MapLayer
		{
			Name = "PathPoint",
			Index = 2,
			MapObjects = new List<MapObjectBase>()
		};
		MapLayer mapLayer4 = new MapLayer
		{
			Name = "Park",
			Index = 3,
			MapObjects = new List<MapObjectBase>()
		};
		MapLayer mapLayer5 = new MapLayer
		{
			Name = "ControlRegion",
			Index = 4,
			MapObjects = new List<MapObjectBase>()
		};
		MapLayer mapLayer6 = new MapLayer
		{
			Name = "Path",
			Index = 5,
			MapObjects = new List<MapObjectBase>()
		};
		MapLayer mapLayer7 = new MapLayer
		{
			Name = "AGVModel",
			Index = 6,
			MapObjects = new List<MapObjectBase>()
		};
		MapLayer mapLayer8 = new MapLayer
		{
			Name = "RunSpace",
			Index = 7,
			MapObjects = new List<MapObjectBase>()
		};
		mapConfig.Layers = new MapLayer[8] { mapLayer, mapLayer2, mapLayer3, mapLayer4, mapLayer5, mapLayer6, mapLayer7, mapLayer8 };
		return mapConfig;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapConfig()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MapConfig()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		INITIAL_VIEWABLE_AREA = 500;
		QrgbcU4epf = new XmlSerializer(typeof(MapConfig), new Type[2]
		{
			typeof(Size),
			typeof(Vector)
		});
	}
}
