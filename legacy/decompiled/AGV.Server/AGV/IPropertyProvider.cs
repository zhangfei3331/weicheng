using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace AGV;

public interface IPropertyProvider : IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	bool IsEmpty { get; }

	event PropertyChangedEventHandler PropertyChanged;

	bool GetBoolean(string property, bool defaultValue);

	bool[] GetBooleanArray(string property, bool[] defaultValue);

	double GetDoulbe(string property, double defaultValue);

	double[] GetDoulbeArray(string property, double[] defaultValue);

	string GetString(string property, string defaultValue);

	string[] GetStringArray(string property, string[] defaultValue);

	int GetInteger(string property, int defaultValue);

	int[] GetIntegerArray(string property, int[] defaultValue);

	object GetEnum(Type type, string property, object defaultValue);

	IPropertyProvider GetObject(string property);

	string GetDescrption();

	void LoadProperties(string values);

	void SetBoolean(string property, bool value);

	void SetBooleanArray(string property, bool[] value);

	void SetDoulbe(string property, double value);

	void SetDoulbeArray(string property, double[] value);

	void SetInteger(string property, int value);

	void SetIntegerArray(string property, int[] value);

	void SetEnum(string property, object value);

	void SetString(string property, string value);

	void SetStringArray(string property, string[] value);

	void SetObject(string property, IPropertyProvider value);

	void ClearProperty(string property);

	void Load(IPropertyProvider value);

	void ClearAll();

	IEnumerable<string> GetAllProperties();
}
