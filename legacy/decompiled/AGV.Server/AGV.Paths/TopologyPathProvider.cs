using System.Collections.Generic;
using System.IO;
using System.Linq;
using AGV.Geometry;
using QuickGraph;

namespace AGV.Paths;

public class TopologyPathProvider : PathProvider
{
	private Dictionary<string, IPathPlanner> _pathPlanners;

	public TopologyPathProvider()
	{
		_pathPlanners = new Dictionary<string, IPathPlanner>();
	}

	private TopologyPathProvider(TopologyPathProvider provider)
		: base(provider)
	{
		_pathPlanners = provider._pathPlanners;
	}

	public void LoadDistrict(string district, string directory)
	{
		LoadPorts(System.IO.Path.Combine(directory, "Ports.config"));
		LoadRelations(System.IO.Path.Combine(directory, "BackParkTable.config"));
		LoadPaths(district, System.IO.Path.Combine(directory, "Path.config"));
		LoadTopology(district, directory);
	}

	public void LoadTopology(string district, string directory)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		TopographPathPlanner val = new TopographPathPlanner();
		val.Load(directory);
		_pathPlanners.Add(district, (IPathPlanner)val);
	}

	public override List<PathInfo> GetPaths(Posture sourcePosture, bool? sourceForward, Posture targetPosture, bool? targetForward, string district)
	{
		if (_pathPlanners.ContainsKey(district))
		{
			IPathPlanner pathPlanner = _pathPlanners[district];
			if (pathPlanner.TryGetPath(sourcePosture, targetPosture, sourceForward, targetForward, base.Forbidden, out var pathNos, out var _))
			{
				List<PathInfo> paths = this.GetPaths(pathNos);
				if (paths.Count == 1 || (paths.Count == 2 && paths[0].Forword && !paths[1].Forword))
				{
					return paths;
				}
			}
		}
		return new List<PathInfo>();
	}

	public override IEnumerable<List<PathInfo>> GetWaysBetweenDistrict(Posture sourcePosture, string sourceDistrict, string targetDistrict)
	{
		foreach (Port item in Ports)
		{
			if (item.SourceDistrict == sourceDistrict && item.TargetDistrict == targetDistrict)
			{
				List<PathInfo> result = GetPathsToPort(item, sourcePosture);
				if (result != null || result.Count > 0)
				{
					yield return result;
				}
			}
		}
	}

	private List<PathInfo> GetPathsToPort(Port port, Posture sourcePosture)
	{
		if (!_pathPlanners.TryGetValue(port.SourceDistrict, out var _))
		{
			return null;
		}
		int num = port.PostureAndDirectionCollection.Count();
		for (int i = num - 1; i >= 0; i--)
		{
			List<PathInfo> paths = GetPaths(sourcePosture, null, port.PostureAndDirectionCollection[i].Posture, port.PostureAndDirectionCollection[i].Forward, port.SourceDistrict);
			if (paths == null || paths.Count != 1)
			{
				continue;
			}
			List<PathInfo> list = new List<PathInfo>();
			list.AddRange(paths);
			for (int j = i; j < num - 1; j++)
			{
				List<PathInfo> paths2 = GetPaths(port.PostureAndDirectionCollection[i].Posture, null, port.PostureAndDirectionCollection[i + 1].Posture, port.PostureAndDirectionCollection[i + 1].Forward, port.SourceDistrict);
				if (paths2 != null && paths2.Count == 1)
				{
					list.AddRange(paths2);
				}
			}
			if (list.Count == num - i)
			{
				return list;
			}
		}
		return null;
	}

	public override string GetPortDeviceId(string sourceDistrict, string targetDistrict, Posture posture)
	{
		foreach (Port port in base.Ports)
		{
			if (!(port.SourceDistrict == sourceDistrict) || !(port.SourceDistrict == sourceDistrict))
			{
				continue;
			}
			foreach (Port.PostureAndDirection item in port.PostureAndDirectionCollection)
			{
				if (IsClose(item.Posture, posture))
				{
					return port.DeviceId;
				}
			}
		}
		return null;
	}

	public override object Clone()
	{
		return new TopologyPathProvider(this);
	}

	public override bool TryGetForwardPath(Posture source, string district, double length, out PathInfo pathInfo, out string message)
	{
		if (_pathPlanners.ContainsKey(district))
		{
			PathInfo pathInfo2 = (from item in GetPaths(source, district)
				where item.Forword && item.Path.Segments.All((ISegment s) => s.SegmentKind == SegmentKind.Line)
				orderby source.GetPosition().DistanceFrom(item.Start.GetPosition())
				select item).FirstOrDefault();
			if (pathInfo2 == null)
			{
				message = "指定的点不在任何路径上";
				pathInfo = null;
				return false;
			}
			IPathPlanner pathPlanner = _pathPlanners[district];
			if (pathPlanner.TryGetPath(pathInfo2.Start, length, base.Forbidden, out var pathNos))
			{
				List<PathInfo> paths = this.GetPaths(pathNos);
				pathInfo = paths.First();
				message = "";
				return true;
			}
			message = "未找到前进离开路径";
			pathInfo = null;
			return false;
		}
		message = "区域不存在";
		pathInfo = null;
		return false;
	}
}
