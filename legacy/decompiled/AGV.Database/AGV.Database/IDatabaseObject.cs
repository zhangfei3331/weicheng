namespace AGV.Database;

public interface IDatabaseObject
{
	string Id { get; }

	bool IsDirty { get; }

	void MarkDirty();

	void ClearDirty();

	SqlAndParameters GetUpdateSql();
}
