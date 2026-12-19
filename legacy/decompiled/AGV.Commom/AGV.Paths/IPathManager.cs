using System.Collections.Generic;

namespace AGV.Paths;

public interface IPathManager
{
	Path Build(IEnumerable<int> pathNos);

	bool Check(IEnumerable<int> pathNos);

	bool Contains(int pathNo);

	Path Find(int pathNo);

	void Load(string file);

	void Load(IEnumerable<string> files);
}
