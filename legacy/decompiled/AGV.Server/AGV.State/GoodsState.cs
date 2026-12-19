using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using AGV.Database;

namespace AGV.State;

public class GoodsState : StateBase, IState, IDatabaseObject, IComparable<IState>
{
	public string GoodsType { get; set; }

	public string GoodsName { get; set; }

	public string GoodsCode { get; set; }

	public double Length { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }

	public double Weight { get; set; }

	public float GetHeight { get; set; }

	public IPropertyProvider RunStatus { get; private set; }

	public GoodsState(string id)
		: this(id, insertNecessary: false)
	{
	}

	public GoodsState(string id, bool insertNecessary)
		: base(id, ObjectType.Goods, insertNecessary)
	{
		RunStatus = new JsonPropertyProvider();
		RunStatus.PropertyChanged += RunStatus_PropertyChanged;
	}

	public static GoodsState CreateGoods(string id)
	{
		return new GoodsState(id, insertNecessary: true);
	}

	private void RunStatus_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		MarkDirty();
	}

	public override SqlAndParameters GetUpdateSql()
	{
		SqlAndParametersBuilderForUpdate sqlAndParametersBuilderForUpdate = new SqlAndParametersBuilderForUpdate("data_goods");
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("goods_status", RunStatus.ToString()));
		sqlAndParametersBuilderForUpdate.AddNewValue(new DbParameter("last_update_time", DateTime.Now));
		sqlAndParametersBuilderForUpdate.AddCondition("goods_id=:goods_id", new DbParameter("goods_id", base.Id));
		return sqlAndParametersBuilderForUpdate.ToSqlAndParameters();
	}

	public override SqlAndParameters GetInsertSql()
	{
		SqlAndParametersBuilderForInsert sqlAndParametersBuilderForInsert = new SqlAndParametersBuilderForInsert("data_goods");
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("goods_id", base.Id);
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("goods_type", GoodsType);
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("goods_name", GoodsName);
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("goods_code", GoodsCode);
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("length", Length);
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("width", Width);
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("weight", Weight);
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("height", Height);
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("get_height", GetHeight);
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("goods_status", RunStatus.GetDescrption());
		sqlAndParametersBuilderForInsert.AddParameterIfHasValue("last_update_time", DateTime.Now);
		return sqlAndParametersBuilderForInsert.ToSqlAndParameters();
	}

	public static IEnumerable<GoodsState> Load(IDBEngine database)
	{
		DataTable dt = database.GetTable(new SqlAndParameters("select * from data_goods"));
		foreach (DataRow dr in dt.Rows)
		{
			string id = dr.Field<string>("goods_id");
			GoodsState result = new GoodsState(id)
			{
				GoodsType = dr.Field<string>("goods_type"),
				GoodsName = dr.Field<string>("goods_name"),
				GoodsCode = dr.Field<string>("goods_code"),
				Length = GetFloat(dr, "length"),
				Width = GetFloat(dr, "width"),
				Weight = GetFloat(dr, "weight"),
				Height = GetFloat(dr, "height"),
				GetHeight = GetFloat(dr, "get_height")
			};
			string runStatus = dr.Field<string>("goods_status");
			result.RunStatus.LoadProperties(runStatus);
			result.ClearDirty();
			yield return result;
		}
	}

	private static float GetFloat(DataRow dr, string colummName)
	{
		if (dr.IsNull(colummName))
		{
			return float.NaN;
		}
		return Convert.ToSingle(dr[colummName]);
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
