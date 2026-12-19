using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

[Serializable]
public class SqlAndParameters
{
	private static readonly DbParameter[] K0xNN0pUx;

	[CompilerGenerated]
	private string E58RrqNRR;

	private DbParameter[] qNLOIk3bQ;

	public string SqlStatement
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return E58RrqNRR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			E58RrqNRR = value;
		}
	}

	public IEnumerable<DbParameter> Parameters
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return qNLOIk3bQ;
		}
	}

	public int ParametersCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return qNLOIk3bQ.Length;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParameters(string sqlStatement, DbParameter arg0)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		this._002Ector(sqlStatement, new DbParameter[1] { arg0 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParameters(string sqlStatement, DbParameter arg0, DbParameter arg1)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		this._002Ector(sqlStatement, new DbParameter[2] { arg0, arg1 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParameters(string sqlStatement, DbParameter arg0, DbParameter arg1, DbParameter arg2)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		this._002Ector(sqlStatement, new DbParameter[3] { arg0, arg1, arg2 });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParameters(string sqlStatement, params DbParameter[] parameters)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		this._002Ector(sqlStatement);
		qNLOIk3bQ = parameters ?? K0xNN0pUx;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private SqlAndParameters(string sqlStatement)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector();
		if (string.IsNullOrEmpty(sqlStatement))
		{
			throw new ArgumentNullException("sqlStatement", "sqlStatement is null.");
		}
		SqlStatement = sqlStatement;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParameters(string sqlStatement, IEnumerable<DbParameter> parameters)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		this._002Ector(sqlStatement, parameters.ToArray());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal JObject HQpXIp3u0()
	{
		JObject jObject = new JObject();
		jObject.Add("SQL", SqlStatement);
		if (qNLOIk3bQ.Length != 0)
		{
			JArray jArray = new JArray();
			DbParameter[] array = qNLOIk3bQ;
			foreach (DbParameter dbParameter in array)
			{
				jArray.Add(dbParameter.Wmns60WAa());
			}
			jObject.Add("Parameters", jArray);
		}
		return jObject;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return HQpXIp3u0().ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static SqlAndParameters()
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		K0xNN0pUx = new DbParameter[0];
	}
}
