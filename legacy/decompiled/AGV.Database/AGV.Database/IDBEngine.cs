using System;
using System.Collections.Generic;
using System.Data;

namespace AGV.Database;

public interface IDBEngine : ICloneable, IDisposable
{
	void SetCrucialMode();

	int? ExecuteNonQuery(SqlAndParameters sqlAndParameters);

	bool ExeProcedure(SqlAndParameters sqlAndParameters);

	bool ExeSql(SqlAndParameters sqlAndParameters);

	bool ExeSqls(IEnumerable<SqlAndParameters> listOfSqlAndParameters);

	bool Exists(SqlAndParametersBuilderForCondtion sql);

	decimal GetCurrentSeq(string seqGroup);

	decimal GetNextSeq(string seqGroup);

	object GetResult(SqlAndParameters sqlAndParameters);

	DataTable GetTable(SqlAndParameters sqlAndParameters);

	DataTable GetTable(SqlAndParameters sqlAndParameters, int startIndex, int count);

	bool UpdateTable(SqlAndParameters sqlAndParameters, DataTable data);

	DateTime GetServerTime();
}
