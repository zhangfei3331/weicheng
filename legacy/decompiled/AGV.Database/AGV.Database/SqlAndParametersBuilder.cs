using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

[Serializable]
public abstract class SqlAndParametersBuilder
{
	[CompilerGenerated]
	private string IXntUt7E0;

	[CompilerGenerated]
	private List<DbParameter> tcVPiZxNd;

	public string TableName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return IXntUt7E0;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			IXntUt7E0 = value;
		}
	}

	protected internal List<DbParameter> ParametersInternal
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tcVPiZxNd;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			tcVPiZxNd = value;
		}
	}

	public IEnumerable<DbParameter> Parameters
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ParametersInternal;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SqlAndParametersBuilder(string tableName)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector();
		if (string.IsNullOrWhiteSpace(tableName))
		{
			throw new ArgumentException("tableName can't be null or WhiteSpace");
		}
		TableName = tableName;
		ParametersInternal = new List<DbParameter>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddParameters(IEnumerable<DbParameter> parameters)
	{
		foreach (DbParameter parameter in parameters)
		{
			AddParameter(parameter);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void AddParameter(DbParameter parameter)
	{
		if (parameter.Value != null)
		{
			ParametersInternal.Add(parameter);
		}
	}

	public abstract SqlAndParameters ToSqlAndParameters();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		return TableName;
	}
}
