namespace AGV.State;

public interface IDeviceInformationProvider
{
	DeviceState GetDevice(string id);
}
