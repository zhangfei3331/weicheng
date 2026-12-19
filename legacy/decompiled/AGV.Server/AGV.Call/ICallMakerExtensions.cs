namespace AGV.Call;

public static class ICallMakerExtensions
{
	public static bool MakeCall(this ICallMaker callMaker, RequestBase request)
	{
		string message;
		return callMaker.MakeCall(request, out message);
	}
}
