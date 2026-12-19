using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using System.Xml;
using AGV.State;

namespace AGV.Call;

public static class ICallObjectStateExtensions
{
	private static readonly ConcurrentDictionary<string, Regex> GroupRegexs = new ConcurrentDictionary<string, Regex>();

	internal static XmlElement CreateXmlElement(this ICallObjectState state, XmlDocument xmldoc)
	{
		XmlElement val = xmldoc.CreateElement("State");
		val.SetAttribute("ObjectType", state.ObjectType.ToString());
		val.SetAttribute("ObjectId", state.ObjectId);
		val.SetAttribute("StateType", state.StateType.ToString());
		return val;
	}

	public static bool CheckGroup(this ICallObjectState state, string group)
	{
		Regex orAdd = GroupRegexs.GetOrAdd(group, (string g) => new Regex(g, RegexOptions.Compiled));
		if (state is ParkState parkState && !string.IsNullOrEmpty(parkState.Groups))
		{
			return parkState.CheckGroup(group) || orAdd.IsMatch(parkState.Groups);
		}
		return false;
	}
}
