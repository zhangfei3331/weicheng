using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AGV.Database;

namespace AGV.State;

[Serializable]
[DebuggerDisplay("{Id}({ObjectType})")]
public abstract class StateBase : InsertableDatabaseObject, IState, IDatabaseObject, IComparable<IState>
{
	private string[] _groupList;

	private string _groups;

	private ObjectType _objectType;

	public string Groups
	{
		get
		{
			return _groups;
		}
		protected set
		{
			_groups = value;
		}
	}

	public ObjectType ObjectType => _objectType;

	public bool CheckGroup(string group)
	{
		if (_groupList == null)
		{
			return false;
		}
		return Array.BinarySearch(_groupList, group) > -1;
	}

	protected StateBase(string id, ObjectType objectType, bool insertNecessary)
		: base(id, insertNecessary)
	{
		_objectType = objectType;
	}

	public int CompareTo(IState other)
	{
		if (ObjectType == other.ObjectType)
		{
			return base.Id.CompareTo(other.Id);
		}
		return ((int)other.ObjectType).CompareTo((int)ObjectType);
	}

	public override int GetHashCode()
	{
		return ObjectType.GetHashCode() ^ base.Id.GetHashCode();
	}

	protected static bool GetBool(string boolString)
	{
		if (string.IsNullOrEmpty(boolString))
		{
			return false;
		}
		return bool.Parse(boolString);
	}

	protected static float GetFloat(string floatString)
	{
		if (string.IsNullOrEmpty(floatString))
		{
			return float.NaN;
		}
		return float.Parse(floatString);
	}

	public override SqlAndParameters GetInsertSql()
	{
		throw new NotSupportedException();
	}

	[SpecialName]
	string IDatabaseObject.get_Id()
	{
		return base.Id;
	}

	[SpecialName]
	bool IDatabaseObject.get_IsDirty()
	{
		return base.IsDirty;
	}

	void IDatabaseObject.MarkDirty()
	{
		MarkDirty();
	}

	void IDatabaseObject.ClearDirty()
	{
		ClearDirty();
	}
}
