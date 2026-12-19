using System.Diagnostics;
using System.Xml;
using AGV.State;

namespace AGV.Call;

[DebuggerDisplay("{ObjectId}@{ObjectType}({StateType})")]
public class CallObjectState : ICallObject, ICallObjectState
{
	public ObjectType ObjectType { get; private set; }

	public string ObjectId { get; private set; }

	public StateType StateType { get; private set; }

	private CallObjectState()
	{
	}

	internal static CallObjectState ParseXml(XmlNode node)
	{
		XmlElement val = (XmlElement)(object)((node is XmlElement) ? node : null);
		string attribute = val.GetAttribute("ObjectType");
		string attribute2 = val.GetAttribute("ObjectId");
		string attribute3 = val.GetAttribute("StateType");
		CallObjectState callObjectState = new CallObjectState();
		callObjectState.ObjectType = EnumHelper.ParseObjectType(attribute);
		callObjectState.ObjectId = attribute2;
		callObjectState.StateType = EnumHelper.ParseStateType(attribute3);
		return callObjectState;
	}
}
