using System.Collections.Generic;
using AGV.Data;

namespace AGV.PathCorrecter;

internal static class AGVDefine
{
	private class LiftConfigurable : Configurable
	{
		public override void LoadConfig(IDictionary<string, string> configs)
		{
			base.LoadConfig(configs);
			LengthOfShelf = double.Parse(configs["LengthOfShelf"]);
			BatteryToWheel = double.Parse(configs["BatteryToWheel"]);
		}
	}

	public static double LengthOfShelf { get; set; }

	public static double BatteryToWheel { get; set; }

	static AGVDefine()
	{
		new LiftConfigurable().LoadConfigFile("Lift.config");
	}
}
