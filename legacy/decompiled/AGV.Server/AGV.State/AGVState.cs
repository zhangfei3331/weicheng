using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using AGV.Database;
using AGV.Geometry;
using AGV.Paths;
using AGV.RunStatus;
using Newtonsoft.Json.Linq;

namespace AGV.State;

public class AGVState : GoodsContainerState
{
	private float _liftX;

	private float _liftY;

	private float _liftHeight;

	private long _currentTaskID;

	private float _battery;

	private RunStatusType _runStatusType;

	private AGVBorderHelper _herper;

	private StateOfStop _stateOfStop;

	public AGVType AGVType { get; private set; }

	public Size Size { get; set; }

	public float LiftX
	{
		get
		{
			return _liftX;
		}
		set
		{
			if ((double)Math.Abs(_liftX - value) > 0.005)
			{
				_liftX = value;
				MarkDirty();
			}
		}
	}

	public float LiftY
	{
		get
		{
			return _liftY;
		}
		set
		{
			if ((double)Math.Abs(_liftY - value) > 0.005)
			{
				_liftY = value;
				MarkDirty();
			}
		}
	}

	public float LiftHeight
	{
		get
		{
			return _liftHeight;
		}
		set
		{
			if ((double)Math.Abs(_liftHeight - value) > 0.005)
			{
				_liftHeight = value;
				MarkDirty();
			}
		}
	}

	public Point RudderPosition { get; set; }

	public float Velocity { get; set; }

	public float LocationConfidence { get; set; }

	public bool IsLowBattery { get; set; }

	public long CurrentTaskID
	{
		get
		{
			return _currentTaskID;
		}
		set
		{
			if (_currentTaskID != value)
			{
				_currentTaskID = value;
				MarkDirty();
			}
		}
	}

	public bool CarryGoods => base.GoodsCount > 0;

	public float Battery
	{
		get
		{
			return _battery;
		}
		set
		{
			if ((double)Math.Abs(_battery - value) > 0.01 && _runStatusType == RunStatusType.StandBy)
			{
				_battery = value;
				MarkDirty();
			}
		}
	}

	public IPropertyProvider RunStatus { get; private set; }

	public string TaskGroupPathPlanerName { get; private set; }

	public string TaskGroupPathPlanerSetting { get; private set; }

	public RunStatusType RunStatusType
	{
		get
		{
			return _runStatusType;
		}
		set
		{
			_runStatusType = value;
			switch (_runStatusType)
			{
			case RunStatusType.StandBy:
			case RunStatusType.Sleep:
				base.StateType = StateType.StandBy;
				break;
			case RunStatusType.Prepare:
			case RunStatusType.Auto:
			case RunStatusType.Adjust:
			case RunStatusType.Manual:
			case RunStatusType.PowerOnSelfVerify:
			case RunStatusType.ManualSelfVerify:
				base.StateType = StateType.Busy;
				break;
			case RunStatusType.Breakdown:
				base.StateType = StateType.Error;
				break;
			case RunStatusType.Unknown:
			case RunStatusType.Halt:
				base.StateType = StateType.Other;
				break;
			}
		}
	}

	public AGVBorderHelper AGVBorderHelper
	{
		get
		{
			if (_herper == null)
			{
				_herper = new AGVBorderHelper(Size, RudderPosition);
			}
			return _herper;
		}
	}

	public IPathProvider PathProvider { get; set; }

	public StateOfStop StateOfStop
	{
		get
		{
			return _stateOfStop;
		}
		set
		{
			if (_stateOfStop != value)
			{
				_stateOfStop = value;
				MarkDirty();
			}
		}
	}

	public string PathProviderName { get; private set; }

	public AGVState(string id)
		: base(id, ObjectType.AGV)
	{
		TaskGroupPathPlanerName = "";
		TaskGroupPathPlanerSetting = "";
		PathProviderName = "";
		base.District = "0";
		RunStatus = new JsonPropertyProvider();
		RunStatus.PropertyChanged += RunStatus_PropertyChanged;
	}

	private void RunStatus_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		MarkDirty();
	}

	public void UpdateDistrict(string district)
	{
		if (!string.IsNullOrEmpty(district))
		{
			base.District = district;
		}
	}

	public Region GetCurrentRegion()
	{
		return AGVBorderHelper.GetBorder(base.Posture);
	}

	public void GetFrom(ParkState storageBin, int goodsCount)
	{
		GoodsContainerState.TransportGoods(storageBin, this, goodsCount);
	}

	public static IEnumerable<AGVState> Load(IDBEngine database)
	{
		DataTable dt = database.GetTable(new SqlAndParameters("select * from view_agv"));
		foreach (DataRow dr in dt.Rows)
		{
			string id = dr.Field<string>("agv_id");
			AGVType agvType = (AGVType)int.Parse(dr.Field<string>("agv_type"));
			Size size = Size.Parse(dr.Field<string>("agv_size"));
			Point position = Point.Parse(dr.Field<string>("rudder_position"));
			AGVState result = new AGVState(id)
			{
				AGVType = agvType,
				Goods = dr.Field<string>("goods"),
				Groups = dr.Field<string>("groups"),
				Size = size,
				RudderPosition = position,
				PathProviderName = dr.Field<string>("path_provider"),
				TaskGroupPathPlanerSetting = dr.Field<string>("planer_setting")
			};
			string runStatus = dr.Field<string>("run_status");
			result.RunStatus.LoadProperties(runStatus);
			result.ClearDirty();
			yield return result;
		}
	}

	public void Load(string properties)
	{
		JObject jObject = JObject.Parse(properties);
		AGVType = (AGVType)Enum.Parse(typeof(AGVType), jObject["agv_type"].ToString());
	}

	public override SqlAndParameters GetUpdateSql()
	{
		SqlAndParametersBuilderForUpdate sqlAndParametersBuilderForUpdate = new SqlAndParametersBuilderForUpdate("data_agv");
		sqlAndParametersBuilderForUpdate.AddCondition("agv_id=:agv_id", new DbParameter("agv_id", base.Id));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("use_state", ((int)base.StateType).ToString()));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("goods", Goods ?? ""));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("posture", GetPostureString()));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("district", base.District));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("velocity", Velocity));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("agv_state", (int)StateOfStop));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("run_status", RunStatus.ToString()));
		if (LocationConfidence != 0f)
		{
			sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("location_confidency", LocationConfidence));
		}
		if (Battery != 0f)
		{
			sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("battery", Battery));
		}
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("task_id", CurrentTaskID));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("lift_height", LiftHeight));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("last_update_time", DateTime.Now));
		return sqlAndParametersBuilderForUpdate.ToSqlAndParameters();
	}

	private string GetPostureString()
	{
		if (double.IsNaN(base.Posture.Theata))
		{
			return "";
		}
		return base.Posture.ToString();
	}

	public AGVState GetVirtualAGVState(Posture posture, string dictrict)
	{
		AGVState aGVState = new AGVState(base.Id);
		aGVState.AGVType = AGVType;
		aGVState.Posture = posture;
		aGVState.District = dictrict;
		aGVState.PathProviderName = PathProviderName;
		aGVState.PathProvider = PathProvider;
		return aGVState;
	}
}
