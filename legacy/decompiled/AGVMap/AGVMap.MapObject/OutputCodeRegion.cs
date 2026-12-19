using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Xml;
using System.Xml.Serialization;
using AGV.Geometry;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class OutputCodeRegion : SpecialRegion
{
	private string vP7mT5V3gb;

	private List<Region> vdpm7lwkBh;

	private BooleanState v2Bmkt0TjT;

	private BooleanState LulmQFVBnZ;

	private BooleanState wn0mCDHjWo;

	private List<OutputCode> Uk2m08OBRB;

	[XmlAttribute]
	public string District
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return vP7mT5V3gb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (vP7mT5V3gb != value)
			{
				vP7mT5V3gb = value;
				OnPropertyChanged("District", refreshNeeded: true);
			}
		}
	}

	[XmlArray("RadianScopes")]
	[XmlArrayItem("RadianScope")]
	public List<Region> RadianScopes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return vdpm7lwkBh;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (vdpm7lwkBh != value)
			{
				vdpm7lwkBh = value;
				OnPropertyChanged("RadianScopes", refreshNeeded: false);
			}
		}
	}

	[XmlAttribute]
	public BooleanState Forward
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return v2Bmkt0TjT;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (v2Bmkt0TjT != value)
			{
				v2Bmkt0TjT = value;
				OnPropertyChanged("Forward", refreshNeeded: false);
			}
		}
	}

	[XmlAttribute]
	public BooleanState LiftButtom
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return LulmQFVBnZ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (LulmQFVBnZ != value)
			{
				LulmQFVBnZ = value;
				OnPropertyChanged("LiftButtom", refreshNeeded: false);
			}
		}
	}

	[XmlAttribute]
	public BooleanState LiftInner
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return wn0mCDHjWo;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (wn0mCDHjWo != value)
			{
				wn0mCDHjWo = value;
				OnPropertyChanged("LiftInner", refreshNeeded: false);
			}
		}
	}

	[XmlArrayItem("OutputCode")]
	[XmlArray("OutputCodes")]
	public List<OutputCode> OutputCodes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Uk2m08OBRB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (Uk2m08OBRB != value)
			{
				Uk2m08OBRB = value;
				OnPropertyChanged("OutputCodes", refreshNeeded: false);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OutputCodeRegion()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OutputCodeRegion(int id)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		vdpm7lwkBh = new List<Region>();
		Uk2m08OBRB = new List<OutputCode>();
		base._002Ector(id, SpecialRegionType.OutputCodes);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		OutputCodeRegion outputCodeRegion = new OutputCodeRegion(id);
		outputCodeRegion.CopyValueFromOther(this);
		return outputCodeRegion;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void OutputToConfig(string file, IEnumerable<ControlRegion> controlRegions)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		XmlDocument val = new XmlDocument();
		XmlElement val2 = val.CreateElement("OutputCodeRegions");
		((XmlNode)val).AppendChild((XmlNode)(object)val2);
		foreach (ControlRegion controlRegion in controlRegions)
		{
			XmlElement val3 = val.CreateElement("OutputCodeRegion");
			if (controlRegion.Points.Count < 3)
			{
				MessageBox.Show($"区域:{controlRegion.ObjectId}数据错误");
				continue;
			}
			string regionString = controlRegion.GetRegionString();
			val3.SetAttribute("Region", regionString);
			if (!string.IsNullOrWhiteSpace(controlRegion.District))
			{
				val3.SetAttribute("District", controlRegion.District);
			}
			((XmlNode)val2).AppendChild((XmlNode)(object)val3);
		}
		val.Save(file);
	}
}
