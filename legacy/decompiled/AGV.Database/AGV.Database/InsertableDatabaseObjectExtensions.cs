using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace AGV.Database;

public static class InsertableDatabaseObjectExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void FlushChanged<T>(this IEnumerable<T> databaseObjects, IDBEngine dbEngine) where T : InsertableDatabaseObject
	{
		bsQZYYaO0(databaseObjects, dbEngine, _0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void FlushAll<T>(this IEnumerable<T> databaseObjects, IDBEngine dbEngine) where T : InsertableDatabaseObject
	{
		bsQZYYaO0(databaseObjects, dbEngine, _0020: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void bsQZYYaO0<PBxYUnc1KDPFm1OjgJ>(IEnumerable<PBxYUnc1KDPFm1OjgJ> P_0, IDBEngine P_1, bool P_2) where PBxYUnc1KDPFm1OjgJ : InsertableDatabaseObject
	{
		List<SqlAndParameters> list = new List<SqlAndParameters>();
		List<InsertableDatabaseObject> list2 = new List<InsertableDatabaseObject>();
		foreach (PBxYUnc1KDPFm1OjgJ item in P_0)
		{
			if (item.InsertNecessary)
			{
				list.Add(item.GetInsertSql());
			}
			else if (P_2 || item.IsDirty)
			{
				list.Add(item.GetUpdateSql());
			}
			item.ClearDirty();
			list2.Add(item);
		}
		if (!list.Any())
		{
			return;
		}
		if (P_1.ExeSqls(list))
		{
			foreach (InsertableDatabaseObject item2 in list2)
			{
				if (item2.InsertNecessary)
				{
					item2.MarkInserted();
				}
			}
			return;
		}
		foreach (InsertableDatabaseObject item3 in list2)
		{
			item3.MarkDirty();
		}
	}
}
