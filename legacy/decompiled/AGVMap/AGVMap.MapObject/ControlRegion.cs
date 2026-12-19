using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Xml;
using System.Xml.Serialization;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.MapObject;

public class ControlRegion : SpecialRegion
{
	public enum SettingName
	{
		Undefined,
		CheckBeforeRevoke,
		ExecuteOnRevoke,
		CheckGrant,
		CheckBeforeGrant,
		CheckPosturesBeforeGrant,
		CheckStorageBinsBeforeGrant,
		ExecuteOnRequired,
		ExecuteOnGrant,
		OneWay,
		Reservation,
		TShaped,
		Union,
		Passage
	}

	public class Setting
	{
		[CompilerGenerated]
		private SettingName gTSSFDqcPl;

		[CompilerGenerated]
		private string I8gSNswUvV;

		public SettingName Name
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return gTSSFDqcPl;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				gTSSFDqcPl = value;
			}
		}

		public string Value
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return I8gSNswUvV;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				I8gSNswUvV = value;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Setting()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}
	}

	private string hDcmE9pe4k;

	[CompilerGenerated]
	private List<Setting> GELmpoQ5hq;

	[XmlAttribute]
	public string District
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return hDcmE9pe4k;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (hDcmE9pe4k != value)
			{
				hDcmE9pe4k = value;
				OnPropertyChanged("District", refreshNeeded: true);
			}
		}
	}

	[XmlElement("Setting")]
	public List<Setting> Settings
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GELmpoQ5hq;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GELmpoQ5hq = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ControlRegion()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		this._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ControlRegion(int id)
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector(id, SpecialRegionType.交通管制区域);
		Settings = new List<Setting>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDrawObject Clone(int id)
	{
		ControlRegion controlRegion = new ControlRegion(id);
		controlRegion.CopyValueFromOther(this);
		return controlRegion;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void OutputToConfig(string file, IEnumerable<ControlRegion> controlRegions)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		val.PreserveWhitespace = true;
		XmlDeclaration val2 = val.CreateXmlDeclaration("1.0", "UTF-8", (string)null);
		((XmlNode)val).AppendChild((XmlNode)(object)val2);
		XmlElement val3 = val.CreateElement("ControlRegions");
		((XmlNode)val).AppendChild((XmlNode)(object)val3);
		foreach (ControlRegion controlRegion in controlRegions)
		{
			XmlElement val4 = val.CreateElement("ControlRegion");
			val4.SetAttribute("Id", controlRegion.ObjectId.ToString());
			if (controlRegion.Points.Count < 3)
			{
				MessageBox.Show($"管制区域:{controlRegion.ObjectId}数据错误");
				continue;
			}
			string regionString = controlRegion.GetRegionString();
			val4.SetAttribute("Region", regionString);
			if (!string.IsNullOrWhiteSpace(controlRegion.District))
			{
				val4.SetAttribute("District", controlRegion.District);
			}
			foreach (Setting setting in controlRegion.Settings)
			{
				XmlElement val5 = val.CreateElement("Setting");
				val5.SetAttribute("Name", setting.Name.ToString());
				val5.SetAttribute("Value", setting.Value);
				((XmlNode)val4).AppendChild((XmlNode)(object)val5);
			}
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
		}
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter val6 = new XmlTextWriter((TextWriter)new StringWriter(stringBuilder));
		try
		{
			val6.Formatting = (Formatting)1;
			val6.Indentation = 1;
			val6.IndentChar = '\t';
			((XmlNode)val).WriteTo((XmlWriter)(object)val6);
			string contents = stringBuilder.ToString();
			File.WriteAllText(file, contents);
		}
		finally
		{
			((IDisposable)val6)?.Dispose();
		}
	}
}
