using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Q3mq8YKQpIp3u0fq7F;
using xEpWfbDyNbgusJLWu2;

namespace AGV.Database;

[Serializable]
public class SqlAndParametersBuilderForUpdate : SqlAndParametersBuilderForCondtion
{
	private List<DbParameter> D2wSWeHqf;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForUpdate(string tableName, string condition = null)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		D2wSWeHqf = new List<DbParameter>();
		base._002Ector(tableName);
		if (!string.IsNullOrWhiteSpace(condition))
		{
			AddCondition(condition);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override SqlAndParameters ToSqlAndParameters()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("update ");
		stringBuilder.Append(base.TableName);
		stringBuilder.Append(" set ");
		foreach (DbParameter item in D2wSWeHqf)
		{
			stringBuilder.Append(item.ParameterName.Substring(1));
			stringBuilder.Append("=");
			stringBuilder.Append(item.ParameterName);
			stringBuilder.Append(",");
		}
		stringBuilder.nxbqRAh1e(",");
		AppendCondition(stringBuilder);
		return new SqlAndParameters(stringBuilder.ToString(), base.Parameters.Concat(D2wSWeHqf));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddNewValue(DbParameter newValue)
	{
		D2wSWeHqf.Add(newValue);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForUpdate Clone(string tableName)
	{
		SqlAndParametersBuilderForUpdate sqlAndParametersBuilderForUpdate = new SqlAndParametersBuilderForUpdate(tableName);
		sqlAndParametersBuilderForUpdate.ParametersInternal.AddRange(base.ParametersInternal);
		sqlAndParametersBuilderForUpdate.ConditionsInternal.AddRange(base.ConditionsInternal);
		sqlAndParametersBuilderForUpdate.D2wSWeHqf.AddRange(D2wSWeHqf);
		return sqlAndParametersBuilderForUpdate;
	}
}
