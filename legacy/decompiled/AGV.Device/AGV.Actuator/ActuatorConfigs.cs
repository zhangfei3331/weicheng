using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.ActuatorTransform;
using AGV.Device;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class ActuatorConfigs
{
	[CompilerGenerated]
	private ActuatorBase[] yihQrCXqZ2;

	[CompilerGenerated]
	private List<ActuatorTransformBase> KbJQRraPUA;

	[CompilerGenerated]
	private int FNLQKSZsGD;

	[CompilerGenerated]
	private int nTyQbOjQZb;

	[CompilerGenerated]
	private bool x1bQvfAue8;

	[CompilerGenerated]
	private string Jw0QW0jehr;

	private static readonly Lazy<XmlSerializer> wneQ0WSTHO;

	public ActuatorBase[] Devices
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return yihQrCXqZ2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			yihQrCXqZ2 = value;
		}
	}

	public List<ActuatorTransformBase> Transforms
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KbJQRraPUA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			KbJQRraPUA = value;
		}
	}

	[XmlAttribute]
	public int TransformsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FNLQKSZsGD;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FNLQKSZsGD = value;
		}
	}

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return nTyQbOjQZb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			nTyQbOjQZb = value;
		}
	}

	[XmlAttribute]
	public bool LittleEndian
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return x1bQvfAue8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			x1bQvfAue8 = value;
		}
	}

	[XmlAttribute]
	public string BoardName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Jw0QW0jehr;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Jw0QW0jehr = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ActuatorConfigs()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SaveToFile(string xmlFile)
	{
		using FileStream fileStream = new FileStream(xmlFile, FileMode.OpenOrCreate);
		wneQ0WSTHO.Value.Serialize((Stream)fileStream, (object)this);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ActuatorConfigs LoadFile(string xmlFile)
	{
		return (ActuatorConfigs)wneQ0WSTHO.Value.VMQhTDuqx(xmlFile);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static XmlSerializer GAoQfjkpBq()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		XmlAttributes val = new XmlAttributes();
		val.nljAG5kT9(Assembly.GetExecutingAssembly(), typeof(ActuatorBase));
		XmlAttributes val2 = new XmlAttributes();
		val2.nljAG5kT9(Assembly.GetExecutingAssembly(), typeof(ActuatorTransformBase));
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AGV.DeviceTest.dll");
		if (File.Exists(path))
		{
			Assembly assembly = Assembly.LoadFile(path);
			val.nljAG5kT9(assembly, typeof(ActuatorBase));
			val2.nljAG5kT9(assembly, typeof(ActuatorTransformBase));
		}
		XmlAttributeOverrides val3 = new XmlAttributeOverrides();
		val3.Add(typeof(ActuatorConfigs), "Devices", val);
		val3.Add(typeof(ActuatorConfigs), "Transforms", val2);
		return new XmlSerializer(typeof(ActuatorConfigs), val3);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ActuatorConfigs()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		wneQ0WSTHO = new Lazy<XmlSerializer>((Func<XmlSerializer>)([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			return GAoQfjkpBq();
		}));
	}
}
