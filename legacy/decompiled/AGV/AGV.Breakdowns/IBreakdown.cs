using System;

namespace AGV.Breakdowns;

public interface IBreakdown
{
	int EventCode { get; }

	string Information { get; }

	Emergency Emergency { get; }

	DateTime OccurredTime { get; }

	Action<IBreakdown> Action { get; set; }
}
