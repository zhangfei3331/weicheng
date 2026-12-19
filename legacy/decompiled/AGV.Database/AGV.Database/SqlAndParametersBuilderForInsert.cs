using System;
using System.Runtime.CompilerServices;
using System.Text;
using Q3mq8YKQpIp3u0fq7F;
using xEpWfbDyNbgusJLWu2;

namespace AGV.Database;

[Serializable]
public class SqlAndParametersBuilderForInsert : SqlAndParametersBuilder
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForInsert(string tableName)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector(tableName);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void AddParameter(DbParameter parameter)
	{
		if (!parameter.IsNull)
		{
			base.AddParameter(parameter);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddParameterIfHasValue(string parameterName, double? value)
	{
		if (value.HasValue && !double.IsNaN(value.Value))
		{
			DbParameter parameter = new DbParameter(parameterName, DbParameterType.Numberic)
			{
				Value = value.Value
			};
			base.AddParameter(parameter);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddParameterIfHasValue(string parameterName, float? value)
	{
		if (value.HasValue && !float.IsNaN(value.Value))
		{
			DbParameter parameter = new DbParameter(parameterName, DbParameterType.Numberic)
			{
				Value = value.Value
			};
			base.AddParameter(parameter);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddParameterIfHasValue(string parameterName, string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			DbParameter parameter = new DbParameter(parameterName, DbParameterType.String)
			{
				Value = value
			};
			base.AddParameter(parameter);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddParameterIfHasValue(string parameterName, DateTime? value)
	{
		if (value.HasValue)
		{
			DbParameter parameter = new DbParameter(parameterName, DbParameterType.DateTime)
			{
				Value = value
			};
			base.AddParameter(parameter);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override SqlAndParameters ToSqlAndParameters()
	{
		StringBuilder stringBuilder = new StringBuilder("insert into ");
		stringBuilder.Append(base.TableName);
		stringBuilder.Append(" (");
		StringBuilder stringBuilder2 = new StringBuilder(") values(");
		foreach (DbParameter parameter in base.Parameters)
		{
			stringBuilder.Append(parameter.ParameterName.Substring(1));
			stringBuilder.Append(",");
			stringBuilder2.Append(parameter.ParameterName);
			stringBuilder2.Append(",");
		}
		stringBuilder.nxbqRAh1e(",");
		stringBuilder2.nxbqRAh1e(",");
		stringBuilder.Append(stringBuilder2.ToString());
		stringBuilder.Append(")");
		return new SqlAndParameters(stringBuilder.ToString(), base.Parameters);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForInsert Clone()
	{
		SqlAndParametersBuilderForInsert sqlAndParametersBuilderForInsert = new SqlAndParametersBuilderForInsert(base.TableName);
		sqlAndParametersBuilderForInsert.ParametersInternal.AddRange(base.ParametersInternal);
		return sqlAndParametersBuilderForInsert;
	}
}
