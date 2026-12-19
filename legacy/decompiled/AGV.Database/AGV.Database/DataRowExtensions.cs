using System;
using System.Data;
using System.Runtime.CompilerServices;

namespace AGV.Database;

public static class DataRowExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GetInt32(this DataRow dr, string columnName)
	{
		return (dr[columnName] as IConvertible).ToInt32(null);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static long GetInt64(this DataRow dr, string columnName)
	{
		return (dr[columnName] as IConvertible).ToInt64(null);
	}
}
