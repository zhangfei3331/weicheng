using System.Collections.Generic;
using Google.Protobuf.Collections;

namespace AGV.CCMessage;

internal static class MapFieldExtensions
{
	public static Dictionary<string, string> ToDictionary(this MapField<string, string> mapField)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> item in mapField)
		{
			dictionary.Add(item.Key, item.Value);
		}
		return dictionary;
	}

	public static void LoadDictionary(this MapField<string, string> mapField, IDictionary<string, string> dictionary)
	{
		mapField.Clear();
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			mapField.Add(item.Key, item.Value);
		}
	}
}
