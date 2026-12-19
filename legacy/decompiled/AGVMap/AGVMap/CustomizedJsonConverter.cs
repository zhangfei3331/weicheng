using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class CustomizedJsonConverter : JsonConverter
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		if (!(value.GetType() == typeof(List<int>)))
		{
			return;
		}
		List<int> list = value as List<int>;
		writer.WriteStartArray();
		string text = "";
		for (int i = 0; i < list.Count; i++)
		{
			text += list[i];
			if (i != list.Count - 1)
			{
				text += ",";
			}
		}
		writer.WriteRawValue(text);
		writer.WriteEndArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		throw new NotImplementedException();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool CanConvert(Type objectType)
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CustomizedJsonConverter()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}
}
