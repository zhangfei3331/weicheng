using System.ServiceModel;

namespace AGV.Wcf;

[ServiceContract]
public interface ITaskService
{
	[OperationContract]
	string Excute(string taskJson);

	[OperationContract]
	string GetPosture();

	[OperationContract]
	string GetRunError();

	[OperationContract]
	string Reset();

	[OperationContract]
	string ReStart();

	[OperationContract]
	string KillTask();

	[OperationContract]
	string ShutDown();

	[OperationContract]
	string PauseTask();

	[OperationContract]
	string MuteAudio();

	[OperationContract]
	string GetRunStatus();

	[OperationContract]
	string GetDevices();

	[OperationContract]
	string KillAllTasks();

	[OperationContract]
	string GetCurrentTask();

	[OperationContract]
	string GetAgvStatus();

	[OperationContract]
	string GetAgvParam();
}
