using AGV.State;

namespace AGV.Call;

public interface ICallObjectState : ICallObject
{
	StateType StateType { get; }
}
