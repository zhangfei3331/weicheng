using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public class Configurable
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IDictionary<string, string> GetConfig(string content)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		XmlDocument val = new XmlDocument
		{
			InnerXml = content
		};
		IdRecWePLJ(val);
		foreach (XmlElement item in ((IEnumerable)((XmlNode)val.DocumentElement).ChildNodes).OfType<XmlElement>())
		{
			dictionary.Add(item.GetAttribute("Type"), item.GetAttribute("Config"));
		}
		return dictionary;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void IdRecWePLJ(XmlDocument P_0)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		byte[] bytes = Encoding.Unicode.GetBytes("VisionNav2018041");
		rijndaelManaged.Key = bytes;
		try
		{
			XmlNode obj = P_0.GetElementsByTagName("EncryptedData")[0];
			XmlElement val = (XmlElement)(object)((obj is XmlElement) ? obj : null);
			if (val != null)
			{
				EncryptedData val2 = new EncryptedData();
				((EncryptedType)val2).LoadXml(val);
				EncryptedXml val3 = new EncryptedXml();
				byte[] array = val3.DecryptData(val2, (SymmetricAlgorithm)rijndaelManaged);
				val3.ReplaceData(val, array);
			}
		}
		finally
		{
			rijndaelManaged?.Clear();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string sX9esUlOhD(string P_0)
	{
		string text = null;
		if (File.Exists(P_0))
		{
			text = File.ReadAllText(P_0);
		}
		else if (File.Exists(Path.Combine("config", P_0)))
		{
			text = File.ReadAllText(Path.Combine("config", P_0));
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new FileNotFoundException(P_0);
		}
		return text;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string SearchConfigFile(string file)
	{
		if (!Enumerable.Contains(file, '.'))
		{
			file += ".config";
		}
		if (File.Exists(file))
		{
			return file;
		}
		if (File.Exists(Path.Combine("config", file)))
		{
			return Path.Combine("config", file);
		}
		return file;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void LoadConfig(string content)
	{
		IDictionary<string, string> config = GetConfig(content);
		LoadConfig(config);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void LoadConfig(IDictionary<string, string> configs)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void LoadConfigFile(string file)
	{
		string content = sX9esUlOhD(file);
		LoadConfig(content);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static double GetDoubleValue(IDictionary<string, string> configs, string config)
	{
		if (configs.TryGetValue(config, out var value))
		{
			if ("NaN" == value)
			{
				return double.NaN;
			}
			return double.Parse(value);
		}
		throw new ArgumentException("Config does not exist:" + config);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static string GetStringValue(IDictionary<string, string> configs, string config)
	{
		if (configs.ContainsKey(config))
		{
			return configs[config];
		}
		throw new ArgumentException("Config does not exist:" + config);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool rWIeP4QIJk(string P_0)
	{
		switch (P_0.ToLower())
		{
		case "true":
		case "是":
		case "1":
			return true;
		case "false":
		case "否":
		case "0":
			return false;
		default:
			throw new NotSupportedException(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static bool GetBooleanValue(IDictionary<string, string> configs, string config)
	{
		if (configs.ContainsKey(config))
		{
			return rWIeP4QIJk(configs[config]);
		}
		throw new ArgumentException("Config does not exist:" + config);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Configurable()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
	}
}
