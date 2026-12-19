using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Device;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class SencerConfigs
{
	[CompilerGenerated]
	private SensorBase[] E2QUZk7JWR;

	[CompilerGenerated]
	private bool E3rU4Q7hqe;

	[CompilerGenerated]
	private int bWfUTklBpF;

	[CompilerGenerated]
	private int OUPUV01bd2;

	[CompilerGenerated]
	private string BjwUD1GHEg;

	[CompilerGenerated]
	private int qQkU9wa8UE;

	[CompilerGenerated]
	private string SVpU2IDoMg;

	public SensorBase[] All
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return E2QUZk7JWR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			E2QUZk7JWR = value;
		}
	}

	[XmlAttribute]
	public bool LittleEndian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return E3rU4Q7hqe;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			E3rU4Q7hqe = value;
		}
	}

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bWfUTklBpF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			bWfUTklBpF = value;
		}
	}

	[XmlAttribute]
	public int Frequency
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OUPUV01bd2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			OUPUV01bd2 = value;
		}
	}

	[XmlAttribute]
	public string BoardName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return BjwUD1GHEg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			BjwUD1GHEg = value;
		}
	}

	[XmlAttribute]
	public int Timeout
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return qQkU9wa8UE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			qQkU9wa8UE = value;
		}
	}

	[XmlAttribute]
	public string DataAdapter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SVpU2IDoMg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SVpU2IDoMg = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SencerConfigs()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		Frequency = 100;
		Timeout = 15;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static SencerConfigs LoadFile(string xmlFile)
	{
		return (SencerConfigs)wheUjliiPo().VMQhTDuqx(xmlFile);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static XmlSerializer wheUjliiPo()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		XmlAttributes val = new XmlAttributes();
		val.nljAG5kT9(Assembly.GetExecutingAssembly(), typeof(SensorBase));
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AGV.DeviceTest.dll");
			if (File.Exists(path))
			{
				Assembly assembly = Assembly.LoadFile(path);
				val.nljAG5kT9(assembly, typeof(SensorBase));
			}
		}
		catch
		{
		}
		XmlAttributeOverrides val2 = new XmlAttributeOverrides();
		val2.Add(typeof(SencerConfigs), "All", val);
		return new XmlSerializer(typeof(SencerConfigs), val2);
	}
}
