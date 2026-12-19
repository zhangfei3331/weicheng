namespace AGV.Actuator;

public interface ILocalActuator
{
	double AGVLenght { set; }

	double Parameter1 { get; set; }

	double Parameter2 { get; set; }

	robotPos pos_world_odo { set; }

	int Type { get; set; }

	void LoadParam();

	void LoadRecord();

	void ResetLocal();

	void SaveRecord();
}
