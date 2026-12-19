using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace AGV.Database;

public static class IDatabaseObjectExtensions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void FulshDirtyObjects(this IEnumerable<IDatabaseObject> databaseObjects, IDBEngine dbEngine)
	{
		gfbTyNbgu(databaseObjects, dbEngine, _0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void FulshAll(this IEnumerable<IDatabaseObject> databaseObjects, IDBEngine dbEngine)
	{
		gfbTyNbgu(databaseObjects, dbEngine, _0020: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void gfbTyNbgu(IEnumerable<IDatabaseObject> P_0, IDBEngine P_1, bool P_2)
	{
		List<SqlAndParameters> list = new List<SqlAndParameters>();
		List<IDatabaseObject> list2 = new List<IDatabaseObject>();
		foreach (IDatabaseObject item in P_0)
		{
			if (P_2 || item.IsDirty)
			{
				list.Add(item.GetUpdateSql());
				item.ClearDirty();
				list2.Add(item);
			}
		}
		if (!list.Any() || P_1.ExeSqls(list))
		{
			return;
		}
		foreach (IDatabaseObject item2 in list2)
		{
			item2.MarkDirty();
		}
	}
}
