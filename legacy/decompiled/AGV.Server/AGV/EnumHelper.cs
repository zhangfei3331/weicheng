using AGV.State;

namespace AGV;

public static class EnumHelper
{
	public static StateType ParseStateType(string value)
	{
		return value switch
		{
			"StandBy" => StateType.StandBy, 
			"WaitingOut" => StateType.WaitingOut, 
			"Busy" => StateType.Busy, 
			"Error" => StateType.Error, 
			"WaitingIn" => StateType.WaitingIn, 
			"Other" => StateType.Other, 
			"Disable" => StateType.Disable, 
			"Waiting" => StateType.Waiting, 
			_ => StateType.Unknown, 
		};
	}

	public static ObjectType ParseObjectType(string value)
	{
		return value switch
		{
			"AGV" => ObjectType.AGV, 
			"Obstruction" => ObjectType.Obstruction, 
			"Mark" => ObjectType.Mark, 
			"Goods" => ObjectType.Goods, 
			"Park" => ObjectType.Park, 
			"Text" => ObjectType.Text, 
			"ControlRegion" => ObjectType.ControlRegion, 
			"Line" => ObjectType.Line, 
			"StorageLine" => ObjectType.StorageLine, 
			"Product" => ObjectType.Product, 
			"SystemSetting" => ObjectType.SystemSetting, 
			_ => ObjectType.Unknown, 
		};
	}
}
