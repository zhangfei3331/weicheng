using System;
using System.Data;
using System.Data.Common;
using System.Runtime.CompilerServices;
using Devart.Common;
using Devart.Data.PostgreSql;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

public class PostgreSql : DatabaseBase
{
	private static readonly string eLbY6Wu9g;

	private static readonly string E05nP3mq8;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PostgreSql(string connectString)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector(connectString);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string GetSelectServerTimeSql()
	{
		return "select now()";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected internal override DbConnection CreateConnection()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		return (DbConnection)new PgSqlConnection(base.ConnectionString)
		{
			Charset = "utf8"
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected internal override DbDataAdapter CreateDbDataAdapter(string strSql, DbConnection connecion)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		return (DbDataAdapter)new PgSqlDataAdapter(strSql, (PgSqlConnection)(object)((connecion is PgSqlConnection) ? connecion : null));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDBEngine Clone()
	{
		return new PostgreSql(base.ConnectionString);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override decimal GetNextSeq(string seqGroup)
	{
		return lZtd6s0xd(string.Format(E05nP3mq8, seqGroup));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override decimal GetCurrentSeq(string seqGroup)
	{
		return lZtd6s0xd(string.Format(eLbY6Wu9g, seqGroup));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private decimal lZtd6s0xd(string P_0)
	{
		object result = GetResult(new SqlAndParameters(P_0));
		if (result == null)
		{
			return -1m;
		}
		return (decimal)Convert.ChangeType(result, typeof(decimal));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override DataTable GetTable(SqlAndParameters sqlAndParameters, int startIndex, int count)
	{
		string sqlStatement = sqlAndParameters.SqlStatement + " LIMIT :__PAGED_COUNT__ OFFSET :__PAGED_START__";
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
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_004a: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0067: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_0084: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a1: Expected O, but got Unknown
		switch (paramete.DbType)
		{
		case DbParameterType.Binary:
		{
			PgSqlParameter val4 = new PgSqlParameter(paramete.ParameterName, (PgSqlType)17);
			((System.Data.Common.DbParameter)val4).Value = paramete.Value;
			return (DbParameterBase)val4;
		}
		case DbParameterType.DateTime:
		{
			PgSqlParameter val3 = new PgSqlParameter(paramete.ParameterName, (PgSqlType)1082);
			((System.Data.Common.DbParameter)val3).Value = paramete.Value;
			return (DbParameterBase)val3;
		}
		case DbParameterType.String:
		{
			PgSqlParameter val2 = new PgSqlParameter(paramete.ParameterName, (PgSqlType)1043);
			((System.Data.Common.DbParameter)val2).Value = paramete.Value;
			return (DbParameterBase)val2;
		}
		case DbParameterType.Numberic:
		{
			PgSqlParameter val = new PgSqlParameter(paramete.ParameterName, (PgSqlType)1700);
			((System.Data.Common.DbParameter)val).Value = paramete.Value;
			return (DbParameterBase)val;
		}
		default:
			throw new NotSupportedException();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static PostgreSql()
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		eLbY6Wu9g = "select currval('seq_{0}')";
		E05nP3mq8 = "select nextval('seq_{0}')";
	}
}
