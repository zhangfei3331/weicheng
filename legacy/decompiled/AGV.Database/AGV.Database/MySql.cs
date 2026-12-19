using System;
using System.Data;
using System.Data.Common;
using System.Runtime.CompilerServices;
using Devart.Common;
using Devart.Data.MySql;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

public class MySql : DatabaseBase
{
	private static readonly string lXiroUReo;

	private static readonly string w4bBsbGeI;

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override string GetSelectServerTimeSql()
	{
		return "select now()";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MySql(string connectionString)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector(XpH12YLI2(connectionString));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string XpH12YLI2(string P_0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		return ((object)new MySqlConnectionStringBuilder(P_0)
		{
			ValidateConnection = true,
			Pooling = true
		}).ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected internal override DbConnection CreateConnection()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		return (DbConnection)new MySqlConnection(base.ConnectionString)
		{
			Charset = "utf8"
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected internal override DbDataAdapter CreateDbDataAdapter(string strSql, DbConnection connecion)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		return (DbDataAdapter)new MySqlDataAdapter(strSql, (MySqlConnection)(object)((connecion is MySqlConnection) ? connecion : null));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IDBEngine Clone()
	{
		return new MySql(base.ConnectionString);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override decimal GetNextSeq(string seqGroup)
	{
		return Br20nF73q(string.Format(w4bBsbGeI, seqGroup));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override decimal GetCurrentSeq(string seqGroup)
	{
		return Br20nF73q(string.Format(lXiroUReo, seqGroup));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private decimal Br20nF73q(string P_0)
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
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0062: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_007c: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0096: Expected O, but got Unknown
		switch (paramete.DbType)
		{
		case DbParameterType.Binary:
		{
			MySqlParameter val4 = new MySqlParameter(paramete.ParameterName, (MySqlType)4);
			((System.Data.Common.DbParameter)val4).Value = paramete.Value;
			return (DbParameterBase)val4;
		}
		case DbParameterType.DateTime:
		{
			MySqlParameter val3 = new MySqlParameter(paramete.ParameterName, (MySqlType)7);
			((System.Data.Common.DbParameter)val3).Value = paramete.Value;
			return (DbParameterBase)val3;
		}
		case DbParameterType.String:
		{
			MySqlParameter val2 = new MySqlParameter(paramete.ParameterName, (MySqlType)18);
			((System.Data.Common.DbParameter)val2).Value = paramete.Value;
			return (DbParameterBase)val2;
		}
		case DbParameterType.Numberic:
		{
			MySqlParameter val = new MySqlParameter(paramete.ParameterName, (MySqlType)9);
			((System.Data.Common.DbParameter)val).Value = paramete.Value;
			return (DbParameterBase)val;
		}
		default:
			throw new NotSupportedException();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MySql()
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		lXiroUReo = "select currval('seq_{0}')";
		w4bBsbGeI = "select nextval('seq_{0}')";
	}
}
