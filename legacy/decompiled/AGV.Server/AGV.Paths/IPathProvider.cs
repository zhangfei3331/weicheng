using System;
using System.Collections.Generic;

namespace AGV.Paths;

public interface IPathProvider : ICloneable
{
	ICollection<int> Forbidden { get; set; }

	List<PathInfo> GetPaths(Posture source, bool? sourceForward, Posture target, bool? targetForward, string district);

	bool TryGetForwardPath(Posture source, string district, double length, out PathInfo pathInfo, out string message);

	IEnumerable<PathInfo> GetPathsBackToStorageBin(string parkId, string function);

	bool OnPath(Path path, string pathDistrict, Posture source, string district);

	PathInfo GetPathInfo(string pathNo);

	IEnumerable<PathInfo> GetPaths(Posture posture, string district);

	IEnumerable<List<PathInfo>> GetWaysBetweenDistrict(Posture sourcePosture, string sourceDistrict, string targetDistrict);

	string GetPortDeviceId(string sourceDistrict, string targetDistrict, Posture posture);

	IEnumerable<PathInfo> GetAllPaths();
}
