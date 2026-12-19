using System;
using AGV.Database;

namespace AGV.State;

public interface IStateWithStateType : IState, IDatabaseObject, IComparable<IState>
{
	StateType StateType { get; set; }

	Posture Posture { get; set; }

	string District { get; }
}
