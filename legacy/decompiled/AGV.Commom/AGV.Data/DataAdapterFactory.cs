using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public static class DataAdapterFactory
{
	private static readonly Dictionary<Regex, Func<string, IDataAdapter>> husetHJi6T;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IDataAdapter Create(string info)
	{
		foreach (KeyValuePair<Regex, Func<string, IDataAdapter>> item in husetHJi6T)
		{
			if (item.Key.IsMatch(info))
			{
				return item.Value(info);
			}
		}
		throw new ArgumentException();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void RegisterType(Regex regex, Func<string, IDataAdapter> factoryMethod)
	{
		husetHJi6T.Add(regex, factoryMethod);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static DataAdapterFactory()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		husetHJi6T = new Dictionary<Regex, Func<string, IDataAdapter>>
		{
			{
				new Regex("^C", RegexOptions.IgnoreCase),
				[MethodImpl(MethodImplOptions.NoInlining)] (string item) =>
				{
					return new SerialPortDataAdapter(item);
				}
			},
			{
				new Regex("^M", RegexOptions.IgnoreCase),
				[MethodImpl(MethodImplOptions.NoInlining)] (string item) =>
				{
					return new MockDataAdapter(item);
				}
			},
			{
				new Regex("\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}\\.\\d{1,3}:\\d{1,5}", RegexOptions.IgnoreCase),
				[MethodImpl(MethodImplOptions.NoInlining)] (string item) =>
				{
					return new NetWorkDataAdpter(item);
				}
			}
		};
	}
}
