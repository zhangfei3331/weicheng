using System.Data;
using System.Runtime.CompilerServices;

namespace AGV.Database;

public static class IDBEngineExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool ExeSql(this IDBEngine dbEngine, string sql)
	{
		return dbEngine.ExeSql(new SqlAndParameters(sql));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static object GetResult(this IDBEngine dbEngine, string sql)
	{
		return dbEngine.GetResult(new SqlAndParameters(sql));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DataTable GetTable(this IDBEngine dbEngine, string sql)
	{
		return dbEngine.GetTable(new SqlAndParameters(sql));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool ExeSqlThriceIfNecessary(this IDBEngine database, SqlAndParameters sqlAndParameters)
	{
		for (int i = 0; i < 3; i++)
		{
			if (database.ExeSql(sqlAndParameters))
			{
				return true;
			}
		}
		return false;
	}
}
