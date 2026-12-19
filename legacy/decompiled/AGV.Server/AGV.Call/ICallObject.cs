namespace AGV.Call;

public interface ICallObject
{
	ObjectType ObjectType { get; }

	string ObjectId { get; }
}
