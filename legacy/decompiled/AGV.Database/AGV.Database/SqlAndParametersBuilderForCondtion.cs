using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Q3mq8YKQpIp3u0fq7F;
using xEpWfbDyNbgusJLWu2;

namespace AGV.Database;

[Serializable]
public abstract class SqlAndParametersBuilderForCondtion : SqlAndParametersBuilder
{
	private static readonly DbParameter[] Twx5ST5Qs;

	[CompilerGenerated]
	private List<string> NrcEKpEC7;

	protected internal List<string> ConditionsInternal
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return NrcEKpEC7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			NrcEKpEC7 = value;
		}
	}

	public IEnumerable<string> Conditions
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ConditionsInternal;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForCondtion(string tableName)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector(tableName);
		ConditionsInternal = new List<string>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddCondition(string condition)
	{
		AddCondition(condition, Twx5ST5Qs, reverse: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddCondition(string condition, DbParameter parameter)
	{
		DbParameter[] parameters = new DbParameter[1] { parameter };
		AddCondition(condition, parameters, reverse: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddCondition(string condition, DbParameter parameter, bool reverse)
	{
		DbParameter[] parameters = new DbParameter[1] { parameter };
		AddCondition(condition, parameters, reverse);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddCondition(string condition, IEnumerable<DbParameter> parameters)
	{
		AddCondition(condition, parameters, reverse: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddCondition(string condition, IEnumerable<DbParameter> parameters, bool reverse)
	{
		ConditionsInternal.Add(reverse ? ("( not (" + condition + ") )") : condition);
		AddParameters(parameters);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddCondition(string name, SqlAndParameters sql, bool reverse = false)
	{
		ConditionsInternal.Add(name + (reverse ? "not in (" : " in ( ") + sql.SqlStatement + " )");
		AddParameters(sql.Parameters);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void AppendCondition(StringBuilder builer)
	{
		if (!Conditions.Any())
		{
			return;
		}
		builer.Append(" where ");
		foreach (string condition in Conditions)
		{
			builer.Append(condition).Append(" and ");
		}
		builer.nxbqRAh1e(" and ");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParameters ToCountSqlAndParameters()
	{
		StringBuilder stringBuilder = new StringBuilder("select count(*) from ");
		stringBuilder.Append(base.TableName);
		AppendCondition(stringBuilder);
		return new SqlAndParameters(stringBuilder.ToString(), base.Parameters);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SqlAndParametersBuilderForCondtion()
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		Twx5ST5Qs = new DbParameter[0];
	}
}
