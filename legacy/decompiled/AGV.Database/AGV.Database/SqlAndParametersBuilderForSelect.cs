using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Q3mq8YKQpIp3u0fq7F;
using xEpWfbDyNbgusJLWu2;

namespace AGV.Database;

[Serializable]
public class SqlAndParametersBuilderForSelect : SqlAndParametersBuilderForCondtion
{
	private List<string> nQSIjdXJC;

	private List<string> Hu5opNNiq;

	public IEnumerable<string> Orders
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return nQSIjdXJC;
		}
	}

	public IEnumerable<string> Columns
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Hu5opNNiq;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForSelect(string tableName)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		this._002Ector(tableName, null, null);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForSelect(string tableName, string condition)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		this._002Ector(tableName, condition, null);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForSelect(string tableName, string condition, string order)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		nQSIjdXJC = new List<string>();
		Hu5opNNiq = new List<string>();
		base._002Ector(tableName);
		if (!string.IsNullOrWhiteSpace(condition))
		{
			AddCondition(condition);
		}
		if (!string.IsNullOrWhiteSpace(order))
		{
			AddOrder(order);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddOrder(string order)
	{
		nQSIjdXJC.Add(order);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddOrder(string columnName, bool desc)
	{
		nQSIjdXJC.Add(desc ? (columnName + " desc") : columnName);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddColumn(string columnName)
	{
		if (!Hu5opNNiq.Contains(columnName))
		{
			Hu5opNNiq.Add(columnName);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddColumns(IEnumerable<string> columnNames)
	{
		foreach (string columnName in columnNames)
		{
			AddColumn(columnName);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override SqlAndParameters ToSqlAndParameters()
	{
		StringBuilder selectSql = GetSelectSql(base.TableName, Hu5opNNiq);
		AppendCondition(selectSql);
		auuudnAba(selectSql);
		return new SqlAndParameters(selectSql.ToString(), base.Parameters);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void auuudnAba(StringBuilder P_0)
	{
		if (!Orders.Any())
		{
			return;
		}
		P_0.Append(" order by ");
		foreach (string order in Orders)
		{
			P_0.Append(order).Append(",");
		}
		P_0.nxbqRAh1e(",");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilderForSelect Clone()
	{
		SqlAndParametersBuilderForSelect sqlAndParametersBuilderForSelect = new SqlAndParametersBuilderForSelect(base.TableName);
		sqlAndParametersBuilderForSelect.ParametersInternal.AddRange(base.ParametersInternal);
		sqlAndParametersBuilderForSelect.ConditionsInternal.AddRange(base.ConditionsInternal);
		sqlAndParametersBuilderForSelect.nQSIjdXJC.AddRange(nQSIjdXJC);
		sqlAndParametersBuilderForSelect.Hu5opNNiq.AddRange(nQSIjdXJC);
		return sqlAndParametersBuilderForSelect;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static StringBuilder GetSelectSql(string tableName, IEnumerable<string> columns)
	{
		StringBuilder stringBuilder = new StringBuilder("select ");
		if (columns.Any())
		{
			foreach (string column in columns)
			{
				stringBuilder.Append(column).Append(",");
			}
			stringBuilder.nxbqRAh1e(",");
		}
		else
		{
			stringBuilder.Append("*");
		}
		stringBuilder.Append(" from ");
		stringBuilder.Append(tableName);
		return stringBuilder;
	}
}
