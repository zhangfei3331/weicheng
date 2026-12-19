using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AGV;

public class JsonPropertyProvider : IPropertyProvider, IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	private ReaderWriterLockSlim _locker = new ReaderWriterLockSlim();

	private JObject _values;

	public bool IsEmpty => _values.Count == 0;

	public event PropertyChangedEventHandler PropertyChanged;

	public JsonPropertyProvider()
	{
		_values = new JObject();
	}

	public bool GetBoolean(string property, bool defaultValue)
	{
		JToken jToken = QueryDictionary(property);
		if (jToken == null)
		{
			return defaultValue;
		}
		return (bool)jToken;
	}

	public string GetString(string property, string defaultValue)
	{
		JToken jToken = QueryDictionary(property);
		if (jToken == null)
		{
			return defaultValue;
		}
		return (string)jToken;
	}

	public double GetDoulbe(string property, double defaultValue)
	{
		JToken jToken = QueryDictionary(property);
		if (jToken == null)
		{
			return defaultValue;
		}
		return (double)jToken;
	}

	public void SetBoolean(string property, bool value)
	{
		UpdateJson(property, value);
	}

	public void SetString(string property, string value)
	{
		UpdateJson(property, value);
	}

	public void SetDoulbe(string property, double value)
	{
		if (double.IsNaN(value))
		{
			ClearProperty(property);
		}
		else
		{
			UpdateJson(property, value);
		}
	}

	private void UpdateJson(string property, JToken newValue)
	{
		if (string.IsNullOrEmpty(property) || property.Contains("."))
		{
			throw new NotSupportedException(property);
		}
		_locker.EnterWriteLock();
		try
		{
			_values[property] = newValue;
		}
		finally
		{
			_locker.ExitWriteLock();
		}
		OnPropertyChanged(property);
	}

	public void ClearProperty(string property)
	{
		_locker.EnterWriteLock();
		try
		{
			_values.Remove(property);
		}
		finally
		{
			_locker.ExitWriteLock();
		}
		OnPropertyChanged(property);
	}

	private JToken QueryDictionary(string property)
	{
		_locker.EnterReadLock();
		try
		{
			return QueryDictionary(property, _values);
		}
		finally
		{
			_locker.ExitReadLock();
		}
	}

	private static JToken QueryDictionary(string property, JToken value)
	{
		if (property.StartsWith("."))
		{
			throw new NotSupportedException(property);
		}
		if (property.Contains("."))
		{
			string propertyName = property.Substring(0, property.IndexOf("."));
			JToken value2 = (value as JObject).GetValue(propertyName);
			if (value2 != null)
			{
				string property2 = property.Substring(property.IndexOf(".") + 1);
				return QueryDictionary(property2, value2);
			}
			return null;
		}
		if ((value as JObject).TryGetValue(property, out var value3))
		{
			return value3;
		}
		return null;
	}

	protected void OnPropertyChanged(string property)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}

	public string GetDescrption()
	{
		_locker.EnterReadLock();
		try
		{
			return _values.ToString(Formatting.None);
		}
		finally
		{
			_locker.ExitReadLock();
		}
	}

	public override string ToString()
	{
		return GetDescrption();
	}

	public void LoadProperties(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		_locker.EnterWriteLock();
		try
		{
			_values = JObject.Parse(value);
		}
		finally
		{
			_locker.ExitWriteLock();
		}
	}

	public void ClearAll()
	{
		_locker.EnterWriteLock();
		try
		{
			_values.RemoveAll();
		}
		finally
		{
			_locker.ExitWriteLock();
		}
		OnPropertyChanged("*");
	}

	public int GetInteger(string property, int defaultValue)
	{
		JToken jToken = QueryDictionary(property);
		if (jToken == null)
		{
			return defaultValue;
		}
		return (int)jToken;
	}

	public bool[] GetBooleanArray(string property, bool[] defaultValue)
	{
		JToken jToken = QueryDictionary(property);
		if (jToken == null)
		{
			return defaultValue;
		}
		JArray jArray = JArray.Parse(jToken.ToString());
		bool[] array = new bool[jArray.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (bool)jArray[i];
		}
		return array;
	}

	public double[] GetDoulbeArray(string property, double[] defaultValue)
	{
		JToken jToken = QueryDictionary(property);
		if (jToken == null)
		{
			return defaultValue;
		}
		JArray jArray = JArray.Parse(jToken.ToString());
		double[] array = new double[jArray.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (double)jArray[i];
		}
		return array;
	}

	public string[] GetStringArray(string property, string[] defaultValue)
	{
		JToken jToken = QueryDictionary(property);
		if (jToken == null)
		{
			return defaultValue;
		}
		JArray jArray = JArray.Parse(jToken.ToString());
		string[] array = new string[jArray.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (string)jArray[i];
		}
		return array;
	}

	public int[] GetIntegerArray(string property, int[] defaultValue)
	{
		JToken jToken = QueryDictionary(property);
		if (jToken == null)
		{
			return defaultValue;
		}
		JArray jArray = JArray.Parse(jToken.ToString());
		int[] array = new int[jArray.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (int)jArray[i];
		}
		return array;
	}

	public void SetInteger(string property, int value)
	{
		UpdateJson(property, value);
	}

	public void SetIntegerArray(string property, int[] value)
	{
		SetArray(property, value);
	}

	public void SetBooleanArray(string property, bool[] value)
	{
		SetArray(property, value);
	}

	public void SetDoulbeArray(string property, double[] value)
	{
		SetArray(property, value);
	}

	public void SetStringArray(string property, string[] value)
	{
		SetArray(property, value);
	}

	private void SetArray(string property, Array value)
	{
		if (value == null)
		{
			ClearProperty(property);
			return;
		}
		JArray jArray = new JArray();
		for (int i = 0; i < value.Length; i++)
		{
			jArray.Add(value.GetValue(i));
		}
		UpdateJson(property, jArray);
	}

	public IEnumerable<string> GetAllProperties()
	{
		_locker.EnterReadLock();
		try
		{
			return ((IDictionary<string, JToken>)_values).Keys.ToArray();
		}
		finally
		{
			_locker.ExitReadLock();
		}
	}

	public IPropertyProvider GetObject(string property)
	{
		if (QueryDictionary(property) is JObject values)
		{
			JsonPropertyProvider jsonPropertyProvider = new JsonPropertyProvider();
			jsonPropertyProvider._values = values;
			return jsonPropertyProvider;
		}
		return null;
	}

	public void SetObject(string property, IPropertyProvider value)
	{
		UpdateJson(property, (value as JsonPropertyProvider)._values);
	}

	public void Load(IPropertyProvider value)
	{
		_locker.EnterWriteLock();
		try
		{
			_values = (value as JsonPropertyProvider)._values.DeepClone() as JObject;
		}
		finally
		{
			_locker.ExitWriteLock();
		}
		OnPropertyChanged("");
	}

	public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
	{
		foreach (KeyValuePair<string, JToken> item in _values)
		{
			yield return new KeyValuePair<string, string>(item.Key, item.Value.ToString());
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public object GetEnum(Type type, string property, object defaultValue)
	{
		JToken jToken = QueryDictionary(property);
		if (jToken == null)
		{
			return defaultValue;
		}
		return Enum.Parse(type, jToken.ToString());
	}

	public void SetEnum(string property, object value)
	{
		SetString(property, value.ToString());
	}
}
