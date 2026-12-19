using System.Text;

namespace AGV.Call;

public class CallObject : ICallObject
{
	public ObjectType ObjectType { get; set; }

	public string ObjectId { get; set; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ObjectId);
		stringBuilder.Append("@");
		stringBuilder.Append(ObjectType);
		return stringBuilder.ToString();
	}

	public static CallObject Parse(string value)
	{
		string[] array = value.Split(new char[1] { '@' });
		ObjectType objectType = EnumHelper.ParseObjectType(array[1]);
		CallObject callObject = new CallObject();
		callObject.ObjectId = array[0];
		callObject.ObjectType = objectType;
		return callObject;
	}
}
