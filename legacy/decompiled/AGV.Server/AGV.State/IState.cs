using System;
using AGV.Database;

namespace AGV.State;

public interface IState : IDatabaseObject, IComparable<IState>
{
	ObjectType ObjectType { get; }

	bool CheckGroup(string group);
}
