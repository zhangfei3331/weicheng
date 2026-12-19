namespace AGV.Motion;

public enum ErrorCode
{
	Undefined = 0,
	Success = 1,
	UnknownBug = 104857860,
	OffPath = 103809282,
	InvalidPath = 103809283,
	IsSettingPath = 102760709,
	AdaptiveInvalidPath = 104859906,
	AdaptiveErrorOverLimited = 104859907,
	AdaptiveXErrorOverLimited = 104859908,
	AdaptiveYErrorOverLimited = 104859909,
	AdaptiveThetaErrorOverLimited = 104859910
}
