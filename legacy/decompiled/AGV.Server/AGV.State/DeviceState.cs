using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using AGV.Database;

namespace AGV.State;

public class DeviceState : StateBase, IState, IDatabaseObject, IComparable<IState>
{
	public string DeviceType { get; set; }

	public string DeviceName { get; set; }

	public IPropertyProvider RunStatus { get; private set; }

	public DeviceState(string id)
		: base(id, ObjectType.Device, insertNecessary: false)
	{
		RunStatus = new JsonPropertyProvider();
		RunStatus.PropertyChanged += RunStatus_PropertyChanged;
	}

	private void RunStatus_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		MarkDirty();
	}

	public override SqlAndParameters GetUpdateSql()
	{
		SqlAndParametersBuilderForUpdate sqlAndParametersBuilderForUpdate = new SqlAndParametersBuilderForUpdate("data_device");
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("device_status", RunStatus.ToString()));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("last_update_time", DateTime.Now));
		sqlAndParametersBuilderForUpdate.AddCondition("device_id=:device_id", new DbParameter("device_id", base.Id));
		return sqlAndParametersBuilderForUpdate.ToSqlAndParameters();
	}

	public static IEnumerable<DeviceState> Load(IDBEngine database)
	{
		DataTable dt = database.GetTable(new SqlAndParameters("select * from data_device"));
		foreach (DataRow dr in dt.Rows)
		{
			string id = dr.Field<string>("device_id");
			DeviceState result = new DeviceState(id)
			{
				DeviceName = dr.Field<string>("device_name"),
				DeviceType = dr.Field<string>("device_type")
			};
			string runStatus = dr.Field<string>("device_status");
			result.RunStatus.LoadProperties(runStatus);
			result.ClearDirty();
			yield return result;
		}
	}

	[SpecialName]
	string IDatabaseObject.get_Id()
	{
		return base.Id;
	}

	[SpecialName]
	bool IDatabaseObject.get_IsDirty()
	{
		return base.IsDirty;
	}

	void IDatabaseObject.MarkDirty()
	{
		MarkDirty();
	}

	void IDatabaseObject.ClearDirty()
	{
		ClearDirty();
	}
}
