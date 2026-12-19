using System;
using System.Runtime.CompilerServices;
using System.Text;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

[Serializable]
public class SqlAndParametersBuilderForDelete : SqlAndParametersBuilderForCondtion
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForDelete(string tableName)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector(tableName);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override SqlAndParameters ToSqlAndParameters()
	{
		StringBuilder stringBuilder = new StringBuilder("delete from ");
		stringBuilder.Append(base.TableName);
		AppendCondition(stringBuilder);
		return new SqlAndParameters(stringBuilder.ToString(), base.Parameters);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForDelete Clone()
	{
		SqlAndParametersBuilderForDelete sqlAndParametersBuilderForDelete = new SqlAndParametersBuilderForDelete(base.TableName);
		sqlAndParametersBuilderForDelete.ParametersInternal.AddRange(base.ParametersInternal);
		sqlAndParametersBuilderForDelete.ConditionsInternal.AddRange(base.ConditionsInternal);
		return sqlAndParametersBuilderForDelete;
	}
}
