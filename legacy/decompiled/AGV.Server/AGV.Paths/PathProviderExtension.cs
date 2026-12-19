using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace AGV.Paths;

public static class PathProviderExtension
{
	[DebuggerStepThrough]
	public static List<PathInfo> GetPaths(this IPathProvider pathProvider, IEnumerable<int> pathNOs)
	{
		List<PathInfo> list = new List<PathInfo>();
		List<PathInfo> list2 = new List<PathInfo>();
		foreach (int pathNO in pathNOs)
		{
			PathInfo pathInfo = pathProvider.GetPathInfo(pathNO.ToString());
			if (list2.Count == 0)
			{
				list2.Add(pathInfo);
				continue;
			}
			if (list2.First().Forword == pathInfo.Forword)
			{
				list2.Add(pathInfo);
				continue;
			}
			list.Add(new PathInfo(list2));
			List<PathInfo> list3 = new List<PathInfo>();
			list3.Add(pathInfo);
			list2 = list3;
		}
		if (list2.Count > 0)
		{
			list.Add(new PathInfo(list2));
		}
		return list;
	}

	private static bool SameDistrict(string district1, string district2)
	{
		return district1 == district2 || (string.IsNullOrEmpty(district2) && string.IsNullOrEmpty(district1));
	}

	public static List<PathInfo> GetPaths(this IPathProvider pathProvider, Posture sourcePosture, string sourceDistrict, bool? sourceForward, Posture targetPosture, string targetDistrict, bool? targetForward)
	{
		if (SameDistrict(sourceDistrict, targetDistrict))
		{
			List<PathInfo> paths = pathProvider.GetPaths(sourcePosture, sourceForward, targetPosture, targetForward, sourceDistrict);
			if (paths != null)
			{
				return paths;
			}
		}
		else
		{
			IEnumerable<List<PathInfo>> waysBetweenDistrict = pathProvider.GetWaysBetweenDistrict(sourcePosture, sourceDistrict, targetDistrict);
			foreach (List<PathInfo> item in waysBetweenDistrict)
			{
				Posture end = item.Last().End;
				List<PathInfo> paths2 = pathProvider.GetPaths(end, null, targetPosture, targetForward, targetDistrict);
				if (paths2 != null)
				{
					List<PathInfo> list = new List<PathInfo>();
					list.AddRange(item);
					list.AddRange(paths2);
					return list;
				}
			}
		}
		return null;
	}
}
