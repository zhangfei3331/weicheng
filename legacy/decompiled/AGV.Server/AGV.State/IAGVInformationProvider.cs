using System;
using System.Collections.Generic;

namespace AGV.State;

public interface IAGVInformationProvider
{
	AGVState GetAGV(string agvID);

	IEnumerable<AGVState> GetAllAGVs();

	DateTime GetLastAutoStateTime(string agvID);
}
