using System;
using System.Data;
using System.Data.Common;
using System.Runtime.CompilerServices;
using Devart.Common;
using Devart.Data.Oracle;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

public class Oracle : DatabaseBase
{
	private static readonly string dSRxMV1FV;

	private static readonly string FFJGLtnqT;

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string GetSelectServerTimeSql()
	{
		return "select sysdate from dual";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Oracle(string connectionString)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector(LnWggyP1S(connectionString));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string LnWggyP1S(string P_0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		return ((object)new OracleConnectionStringBuilder(P_0)
		{
			ValidateConnection = true,
			Pooling = true
		}).ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected internal override DbConnection CreateConnection()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		return (DbConnection)new OracleConnection(base.ConnectionString);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected internal override DbDataAdapter CreateDbDataAdapter(string strSql, DbConnection connecion)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		return (DbDataAdapter)new OracleDataAdapter(strSql, (OracleConnection)(object)((connecion is OracleConnection) ? connecion : null));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDBEngine Clone()
	{
		return new Oracle(base.ConnectionString);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override decimal GetNextSeq(string seqGroup)
	{
		return ceJynfQHO(string.Format(FFJGLtnqT, seqGroup));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override decimal GetCurrentSeq(string seqGroup)
	{
		return ceJynfQHO(string.Format(dSRxMV1FV, seqGroup));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private long ceJynfQHO(string P_0)
	{
		object result = GetResult(new SqlAndParameters(P_0));
		if (result == null)
		{
			return -1L;
		}
		return (long)Convert.ChangeType(result, typeof(long));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override DataTable GetTable(SqlAndParameters sqlAndParameters, int startIndex, int count)
	{
		string sqlStatement = sqlAndParameters.SqlStatement + " LIMIT :__PAGED_START__ , :__PAGED_COUNT__";
		DbParameter[] array = new DbParameter[sqlAndParameters.ParametersCount + 2];
		array[0] = new DbParameter(":__PAGED_START__", startIndex);
		array[1] = new DbParameter(":__PAGED_COUNT__", count);
		int num = 2;
		foreach (DbParameter parameter in sqlAndParameters.Parameters)
		{
			array[num++] = parameter;
		}
		return GetTable(new SqlAndParameters(sqlStatement, array));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override DbParameterBase GetDbParameterCore(DbParameter paramete)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0049: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0063: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_007d: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0097: Expected O, but got Unknown
		switch (paramete.DbType)
		{
		case DbParameterType.Binary:
		{
			OracleParameter val4 = new OracleParameter(paramete.ParameterName, (OracleDbType)3);
			((System.Data.Common.DbParameter)val4).Value = paramete.Value;
			return (DbParameterBase)val4;
		}
		case DbParameterType.DateTime:
		{
			OracleParameter val3 = new OracleParameter(paramete.ParameterName, (OracleDbType)25);
			((System.Data.Common.DbParameter)val3).Value = paramete.Value;
			return (DbParameterBase)val3;
		}
		case DbParameterType.String:
		{
			OracleParameter val2 = new OracleParameter(paramete.ParameterName, (OracleDbType)28);
			((System.Data.Common.DbParameter)val2).Value = paramete.Value;
			return (DbParameterBase)val2;
		}
		case DbParameterType.Numberic:
		{
			OracleParameter val = new OracleParameter(paramete.ParameterName, (OracleDbType)9);
			((System.Data.Common.DbParameter)val).Value = paramete.Value;
			return (DbParameterBase)val;
		}
		default:
			throw new NotSupportedException();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Oracle()
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		dSRxMV1FV = "select seq_{0}.currval from dual";
		FFJGLtnqT = "select seq_{0}.nextval from dual";
	}
}
