using System.Collections.Generic;

namespace AGV.Call;

public static class CallSettingsExtenstions
{
	public static bool TryGetCallSetting(this IEnumerable<CallSetting> callSettings, string name, out string value)
	{
		foreach (CallSetting callSetting in callSettings)
		{
			if (callSetting.Name == name)
			{
				value = callSetting.Value;
				return true;
			}
		}
		value = "";
		return false;
	}

	public static bool ContainsCallSetting(this IEnumerable<CallSetting> callSettings, string name)
	{
		foreach (CallSetting callSetting in callSettings)
		{
			if (callSetting.Name == name)
			{
				return true;
			}
		}
		return false;
	}
}
