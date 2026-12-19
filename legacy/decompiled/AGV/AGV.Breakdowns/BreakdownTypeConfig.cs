using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns;

public class BreakdownTypeConfig
{
	[XmlArray("Breakdowns")]
	[XmlArrayItem("Breakdown", typeof(BreakdownTypeConfigItem))]
	public List<BreakdownTypeConfigItem> BreakdownsList;

	private static readonly string VtJQmk1Fl2;

	private Dictionary<string, BreakdownTypeInformations> B71QQ5LE4G;

	public ICollection<string> Keys
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return B71QQ5LE4G.Keys;
		}
	}

	public ICollection<BreakdownTypeInformations> Values
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return B71QQ5LE4G.Values;
		}
	}

	public BreakdownTypeInformations this[string key]
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return B71QQ5LE4G[key];
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			B71QQ5LE4G[key] = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static BreakdownTypeConfig LoadFile()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (!File.Exists(VtJQmk1Fl2))
		{
			return null;
		}
		BreakdownTypeConfig breakdownTypeConfig = XmlUtility.MSxHEX1eKj(new XmlSerializer(typeof(BreakdownTypeConfig)), VtJQmk1Fl2) as BreakdownTypeConfig;
		breakdownTypeConfig.B71QQ5LE4G.Clear();
		foreach (BreakdownTypeConfigItem breakdowns in breakdownTypeConfig.BreakdownsList)
		{
			breakdownTypeConfig.B71QQ5LE4G.Add(breakdowns.TypeName, breakdowns.Informations);
		}
		return breakdownTypeConfig;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Add(string key, BreakdownTypeInformations value)
	{
		B71QQ5LE4G.Add(key, value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ContainsKey(string key)
	{
		return B71QQ5LE4G.ContainsKey(key);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Remove(string key)
	{
		return B71QQ5LE4G.Remove(key);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TryGetValue(string key, out BreakdownTypeInformations value)
	{
		return B71QQ5LE4G.TryGetValue(key, out value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public BreakdownTypeConfig()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		BreakdownsList = new List<BreakdownTypeConfigItem>();
		B71QQ5LE4G = new Dictionary<string, BreakdownTypeInformations>();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static BreakdownTypeConfig()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		VtJQmk1Fl2 = "BreakdownType.Config";
	}
}
