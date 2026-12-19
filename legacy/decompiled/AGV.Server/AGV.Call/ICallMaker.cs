namespace AGV.Call;

public interface ICallMaker
{
	string ClientType { get; set; }

	string UserID { get; set; }

	void Start();

	bool MakeCall(RequestBase request, out string message);

	bool MakeCall(RequestBase request, out Answer answer);

	void Close();
}
