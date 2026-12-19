using System.Collections.Generic;

namespace AGV.Paths;

public interface IPathPlanner
{
	void Load(string file);

	bool TryGetPath(Posture source, Posture target, bool? startForward, bool? endForward, IEnumerable<int> forbidden, out IEnumerable<int> pathNos, out double cost);

	bool TryGetPath(Posture source, double length, IEnumerable<int> forbidden, out IEnumerable<int> pathNos);
}
