using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Common;
using System.Runtime.CompilerServices;
using Devart.Common;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

public static class DBEngineFactory
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public string connectionString;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass5_0()
		{
			P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal string _003CRegister_003Eb__0(string _1, string _2)
		{
			return connectionString;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public Func<IDBEngine> connectionFactory;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass6_0()
		{
			P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal Func<IDBEngine> _003CRegister_003Eb__0(string _1, Func<IDBEngine> _2)
		{
			return connectionFactory;
		}
	}

	private static readonly Dictionary<string, Func<string, DatabaseBase>> MjgeJGmr5;

	private static readonly ConcurrentDictionary<string, string> hCcAcdGyi;

	private static readonly ConcurrentDictionary<string, Func<IDBEngine>> sDt2foVEp;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DatabaseBase Create(string connectionString)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		DbConnectionStringBuilder val = new DbConnectionStringBuilder();
		((DbConnectionStringBuilder)(object)val).ConnectionString = connectionString;
		if (((DbConnectionStringBuilder)(object)val).TryGetValue("connection type", out object value))
		{
			string text = value.ToString().ToLower();
			if (MjgeJGmr5.TryGetValue(text, out var value2))
			{
				((DbConnectionStringBuilder)(object)val).Remove("connection type");
				return value2(((DbConnectionStringBuilder)(object)val).ConnectionString);
			}
			throw new ArgumentException("connectionString", "invalid connection type:" + text);
		}
		throw new ArgumentException("connectionString", "missing connection type config");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Register(string name, string connectionString)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals3.connectionString = connectionString;
		hCcAcdGyi.AddOrUpdate(name, CS_0024_003C_003E8__locals3.connectionString, [MethodImpl(MethodImplOptions.NoInlining)] (string _1, string _2) =>
		{
			return CS_0024_003C_003E8__locals3.connectionString;
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Register(string name, Func<IDBEngine> connectionFactory)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals3.connectionFactory = connectionFactory;
		sDt2foVEp.AddOrUpdate(name, CS_0024_003C_003E8__locals3.connectionFactory, [MethodImpl(MethodImplOptions.NoInlining)] (string _1, Func<IDBEngine> _2) =>
		{
			return CS_0024_003C_003E8__locals3.connectionFactory;
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IDBEngine CreateByName(string name)
	{
		if (sDt2foVEp.TryGetValue(name, out var value))
		{
			return value();
		}
		if (hCcAcdGyi.TryGetValue(name, out var value2))
		{
			return Create(value2);
		}
		throw new KeyNotFoundException("未注册的数据库连接名称");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static DBEngineFactory()
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		MjgeJGmr5 = new Dictionary<string, Func<string, DatabaseBase>>
		{
			{
				"MySql".ToLower(),
				[MethodImpl(MethodImplOptions.NoInlining)] (string cs) =>
				{
					return new MySql(cs);
				}
			},
			{
				"PostgreSql".ToLower(),
				[MethodImpl(MethodImplOptions.NoInlining)] (string cs) =>
				{
					return new PostgreSql(cs);
				}
			}
		};
		hCcAcdGyi = new ConcurrentDictionary<string, string>();
		sDt2foVEp = new ConcurrentDictionary<string, Func<IDBEngine>>();
	}
}
