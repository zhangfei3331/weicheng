using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Devart.Common;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

public abstract class DatabaseBase : IDBEngine, ICloneable, IDisposable
{
	public const long InvalidSeq = -1L;

	[CompilerGenerated]
	private string esC6tBxYU;

	[CompilerGenerated]
	private bool I1KWDPFm1;

	protected string ConnectionString
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return esC6tBxYU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			esC6tBxYU = value;
		}
	}

	protected bool CrucialMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return I1KWDPFm1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			I1KWDPFm1 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected DatabaseBase(string connectionString)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector();
		ConnectionString = connectionString;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void SetCrucialMode()
	{
		CrucialMode = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool UpdateTable(SqlAndParameters sqlAndParameters, DataTable data)
	{
		a5f9qheXw(sqlAndParameters);
		try
		{
			using (DbConnection dbConnection = CreateConnection())
			{
				dbConnection.Open();
				DbDataAdapter dbDataAdapter = CreateDbDataAdapter(sqlAndParameters.SqlStatement, dbConnection);
				try
				{
					dbDataAdapter.SelectCommand.Parameters.AddRange(WemlK635a(sqlAndParameters));
					using DbTransaction dbTransaction = dbConnection.BeginTransaction();
					dbDataAdapter.SelectCommand.Transaction = dbTransaction;
					try
					{
						dbDataAdapter.Update(data);
						dbTransaction.Commit();
					}
					catch
					{
						dbTransaction.Rollback();
						throw;
					}
				}
				finally
				{
					((IDisposable)dbDataAdapter)?.Dispose();
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			SaveSqlException(ex, sqlAndParameters);
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ExeProcedure(SqlAndParameters sqlAndParameters)
	{
		a5f9qheXw(sqlAndParameters);
		try
		{
			using DbConnection dbConnection = CreateConnection();
			dbConnection.Open();
			using (DbCommand dbCommand = dbConnection.CreateCommand())
			{
				dbCommand.CommandText = sqlAndParameters.SqlStatement;
				dbCommand.CommandType = CommandType.StoredProcedure;
				dbCommand.Parameters.AddRange(WemlK635a(sqlAndParameters));
				dbCommand.ExecuteNonQuery();
			}
			return true;
		}
		catch (Exception ex)
		{
			SaveSqlException(ex, sqlAndParameters);
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ExeSqls(IEnumerable<SqlAndParameters> listOfSqlAndParameters)
	{
		if (listOfSqlAndParameters == null)
		{
			throw new ArgumentNullException("listOfSqlAndParameters", "listOfSqlAndParameters is null.");
		}
		try
		{
			using (DbConnection dbConnection = CreateConnection())
			{
				dbConnection.Open();
				using DbCommand dbCommand = dbConnection.CreateCommand();
				dbCommand.CommandType = CommandType.Text;
				using DbTransaction dbTransaction = dbConnection.BeginTransaction();
				try
				{
					dbCommand.Transaction = dbTransaction;
					foreach (SqlAndParameters listOfSqlAndParameter in listOfSqlAndParameters)
					{
						dbCommand.CommandText = listOfSqlAndParameter.SqlStatement;
						dbCommand.Parameters.Clear();
						dbCommand.Parameters.AddRange(WemlK635a(listOfSqlAndParameter));
						dbCommand.ExecuteNonQuery();
					}
					dbTransaction.Commit();
				}
				catch
				{
					dbTransaction.Rollback();
					throw;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			SaveSqlException(ex, listOfSqlAndParameters);
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ExeSql(SqlAndParameters sqlAndParameters)
	{
		a5f9qheXw(sqlAndParameters);
		try
		{
			using (DbConnection dbConnection = CreateConnection())
			{
				dbConnection.Open();
				using DbCommand dbCommand = dbConnection.CreateCommand();
				dbCommand.CommandType = CommandType.Text;
				dbCommand.CommandText = sqlAndParameters.SqlStatement;
				dbCommand.Parameters.AddRange(WemlK635a(sqlAndParameters));
				dbCommand.ExecuteNonQuery();
			}
			return true;
		}
		catch (Exception ex)
		{
			SaveSqlException(ex, sqlAndParameters);
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public object GetResult(SqlAndParameters sqlAndParameters)
	{
		a5f9qheXw(sqlAndParameters);
		try
		{
			using DbConnection dbConnection = CreateConnection();
			dbConnection.Open();
			using DbCommand dbCommand = dbConnection.CreateCommand();
			dbCommand.CommandType = CommandType.Text;
			dbCommand.CommandText = sqlAndParameters.SqlStatement;
			dbCommand.Parameters.AddRange(WemlK635a(sqlAndParameters));
			return dbCommand.ExecuteScalar();
		}
		catch (Exception ex)
		{
			SaveSqlException(ex, sqlAndParameters);
			return null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataTable GetTable(SqlAndParameters sqlAndParameters)
	{
		a5f9qheXw(sqlAndParameters);
		try
		{
			using DbConnection dbConnection = CreateConnection();
			dbConnection.Open();
			DbDataAdapter dbDataAdapter = CreateDbDataAdapter(sqlAndParameters.SqlStatement, dbConnection);
			try
			{
				dbDataAdapter.SelectCommand.Parameters.AddRange(WemlK635a(sqlAndParameters));
				DataTable dataTable = new DataTable();
				dbDataAdapter.Fill(dataTable);
				dataTable.TableName = Guid.NewGuid().ToString();
				return dataTable;
			}
			finally
			{
				((IDisposable)dbDataAdapter)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			SaveSqlException(ex, sqlAndParameters);
			return null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Exists(SqlAndParametersBuilderForCondtion sql)
	{
		if (sql == null)
		{
			throw new ArgumentNullException("sql", "sql is null.");
		}
		return (decimal)Convert.ChangeType(GetResult(sql.ToCountSqlAndParameters()), typeof(decimal)) > 0m;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int? ExecuteNonQuery(SqlAndParameters sqlAndParameters)
	{
		a5f9qheXw(sqlAndParameters);
		try
		{
			using DbConnection dbConnection = CreateConnection();
			dbConnection.Open();
			using DbCommand dbCommand = dbConnection.CreateCommand();
			dbCommand.CommandType = CommandType.Text;
			dbCommand.CommandText = sqlAndParameters.SqlStatement;
			dbCommand.Parameters.AddRange(WemlK635a(sqlAndParameters));
			return dbCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			SaveSqlException(ex, sqlAndParameters);
			return null;
		}
	}

	protected internal abstract DbConnection CreateConnection();

	protected internal abstract DbDataAdapter CreateDbDataAdapter(string strSql, DbConnection connecion);

	public abstract decimal GetNextSeq(string seqGroup);

	public abstract decimal GetCurrentSeq(string seqGroup);

	public abstract DataTable GetTable(SqlAndParameters sqlAndParameters, int startIndex, int count);

	public abstract IDBEngine Clone();

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void a5f9qheXw(SqlAndParameters P_0)
	{
		if (P_0 == null)
		{
			throw new ArgumentNullException("sqlAndParameters", "sqlAndParameters is null.");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private DbParameterBase[] WemlK635a(SqlAndParameters P_0)
	{
		return P_0.Parameters.Select([MethodImpl(MethodImplOptions.NoInlining)] (DbParameter paramete) =>
		{
			return GetDbParameterCore(paramete);
		}).ToArray();
	}

	protected abstract DbParameterBase GetDbParameterCore(DbParameter paramete);

	[MethodImpl(MethodImplOptions.NoInlining)]
	object ICloneable.Clone()
	{
		return Clone();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DatabaseBase CreateDatabase(string connectionString)
	{
		return DBEngineFactory.Create(connectionString);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Dispose()
	{
	}

	protected abstract string GetSelectServerTimeSql();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DateTime GetServerTime()
	{
		object result = this.GetResult(GetSelectServerTimeSql());
		if (result == null)
		{
			throw new ArgumentNullException();
		}
		return (DateTime)result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void SaveException(Exception ex)
	{
		SaveSqlException(ex, Enumerable.Empty<SqlAndParameters>());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void SaveSqlException(Exception ex, SqlAndParameters sql)
	{
		SaveSqlException(ex, new SqlAndParameters[1] { sql });
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void SaveSqlException(Exception ex, IEnumerable<SqlAndParameters> sqls)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		stringBuilder.Append(" ");
		stringBuilder.Append(ex.GetType().Name);
		stringBuilder.Append(":");
		stringBuilder.AppendLine(ex.Message);
		if (sqls.Any())
		{
			foreach (SqlAndParameters sql in sqls)
			{
				stringBuilder.AppendLine(sql.ToString());
			}
		}
		BZSQ81Sht(stringBuilder.ToString());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void BZSQ81Sht(string P_0)
	{
		try
		{
			FileInfo fileInfo = new FileInfo("DatabaseException.log");
			if (fileInfo.Exists && fileInfo.Length > 10485760)
			{
				fileInfo.Delete();
			}
			File.AppendAllText("DatabaseException.log", P_0);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private DbParameterBase FBQcZJhSX(DbParameter P_0)
	{
		return GetDbParameterCore(P_0);
	}
}
