using System;

namespace AGV;

[Flags]
public enum LaserState
{
	None = 0,
	Close = 1,
	Medium = 2,
	Far = 4,
	Breakdown = 8
}
