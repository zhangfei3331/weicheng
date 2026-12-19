using System;
using System.Collections.Generic;

namespace Susi4.Libraries;

public class IniSection : Dictionary<string, string>
{
	public void Add(string line)
	{
		if (line.Length != 0)
		{
			int num = line.IndexOf('=');
			if (num == -1)
			{
				throw new Exception("Keys must have an equal sign.");
			}
			Add(line.Substring(0, num), line.Substring(num + 1, line.Length - num - 1));
		}
	}

	public string ToString(string key)
	{
		return key + "=" + base[key];
	}

	public string[] GetKeys()
	{
		string[] array = new string[base.Count];
		int num = 0;
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			array[num] = enumerator.Current.Key;
			num++;
		}
		return array;
	}

	public bool HasKey(string key)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Key == key)
				{
					return true;
				}
			}
		}
		return false;
	}
}
