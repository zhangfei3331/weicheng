using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using AGV.Call;
using AGV.Database;
using AGV.Geometry;

namespace AGV.State;

public class ParkState : GoodsContainerState, ICallObjectState, ICallObject
{
	private const string WaitingInGoodsTag = "WaitingInGoods";

	public Size Size { get; private set; }

	public float Height { get; private set; }

	public float Height2 { get; private set; }

	public double HeightLimit { get; private set; }

	public double WeightLimit { get; private set; }

	public string WaitingInGoods
	{
		get
		{
			return RunStatus.GetString("WaitingInGoods", "");
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				RunStatus.ClearProperty("WaitingInGoods");
			}
			else
			{
				RunStatus.SetString("WaitingInGoods", value);
			}
		}
	}

	public string Name { get; private set; }

	public string ExternalName { get; private set; }

	public ReadOnlyCollection<int> LockGroupCollection { get; private set; }

	public string StorageLine { get; private set; }

	public StorageLine ParentLine { get; internal set; }

	public IPropertyProvider RunStatus { get; private set; }

	public string ObjectId => base.Id;

	private ParkState(string id)
		: base(id, ObjectType.Park)
	{
		Height = float.NaN;
		Height2 = float.NaN;
		RunStatus = new JsonPropertyProvider();
		RunStatus.PropertyChanged += PropertyProvider_PropertyChanged;
	}

	public static ParkState Create(string storageBinID, Posture posture, Size size, float height, float height2, string district, string externalName)
	{
		ParkState parkState = new ParkState(storageBinID);
		parkState.Posture = posture;
		parkState.Size = size;
		parkState.Height = height;
		parkState.Height2 = height2;
		parkState.District = district;
		parkState.ExternalName = externalName;
		return parkState;
	}

	public static ParkState Create(string storageBinID, Posture posture, Size size, float height, float height2, string groups, string district, string externalName)
	{
		ParkState parkState = new ParkState(storageBinID);
		parkState.Posture = posture;
		parkState.Size = size;
		parkState.Height = height;
		parkState.Height2 = height2;
		parkState.Groups = groups;
		parkState.District = district;
		parkState.ExternalName = externalName;
		return parkState;
	}

	private void PropertyProvider_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		MarkDirty();
	}

	public void GetFrom(AGVState agv)
	{
		GoodsContainerState.TransportGoods(agv, this, 0);
	}

	public void ArrageIn(string goods)
	{
		base.StateType = StateType.WaitingIn;
		WaitingInGoods = goods;
		RunStatus.ClearTemporaryProperty();
	}

	public void ArrageOut()
	{
		base.StateType = StateType.WaitingOut;
		RunStatus.ClearTemporaryProperty();
	}

	protected override void OnStateTypeChanging(StateType originalStateType, StateType stateType)
	{
		base.OnStateTypeChanging(originalStateType, stateType);
		if (stateType != StateType.WaitingIn)
		{
			RunStatus.ClearProperty("WaitingInGoods");
		}
	}

	public static IEnumerable<ParkState> Load(IDBEngine database)
	{
		DataTable dt = database.GetTable(new SqlAndParameters("SELECT * FROM view_storage_bin"));
		foreach (DataRow dr in dt.Rows)
		{
			string id = dr.Field<string>("park_id");
			Posture posture = StateBaseWithStateType.GetPosture(dr.Field<string>("posture"));
			Size size = Size.Parse(dr.Field<string>("park_size"));
			StateType stateType = (StateType)int.Parse(dr.Field<string>("use_state"));
			string goods = dr.Field<string>("goods");
			float height = StateBase.GetFloat(dr["height"].ToString());
			float height2 = StateBase.GetFloat(dr["height2"].ToString());
			string properties = dr.Field<string>("run_status");
			ParkState result = new ParkState(id)
			{
				Posture = posture,
				StateType = stateType,
				Goods = goods,
				Size = size,
				Height = height,
				Height2 = height2,
				District = dr.Field<string>("district"),
				Name = dr.Field<string>("park_name"),
				ExternalName = dr.Field<string>("external_name"),
				StorageLine = dr.Field<string>("storage_line"),
				Groups = dr.Field<string>("groups")
			};
			string lockGroup = dr.Field<string>("lock_group");
			if (!string.IsNullOrEmpty(lockGroup))
			{
				result.LockGroupCollection = Array.AsReadOnly((from item in lockGroup.TrimEnd(new char[1] { ',' }).Split(new char[1] { ',' })
					select int.Parse(item)).ToArray());
			}
			result.RunStatus.LoadProperties(properties);
			result.ClearDirty();
			yield return result;
		}
	}

	public override SqlAndParameters GetUpdateSql()
	{
		SqlAndParametersBuilderForUpdate sqlAndParametersBuilderForUpdate = new SqlAndParametersBuilderForUpdate("data_park");
		sqlAndParametersBuilderForUpdate.AddCondition("park_id=:park_id", new DbParameter("park_id", base.Id));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("use_state", ((int)base.StateType).ToString()));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("goods", Goods ?? ""));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("run_status", RunStatus.GetDescrption()));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("last_update_time", DateTime.Now));
		return sqlAndParametersBuilderForUpdate.ToSqlAndParameters();
	}
}
