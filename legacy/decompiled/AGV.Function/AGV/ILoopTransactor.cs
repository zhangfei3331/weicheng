using System.Collections.Generic;
using AGV.Actuator;

namespace AGV;

public interface ILoopTransactor
{
	IAGVParameter AGV { get; set; }

	TransactorState State { get; }

	bool Enable { get; }

	string Text { get; }

	IEnumerable<OutputCode> Transact();

	void Start();

	void Stop();

	void Reset();
}
