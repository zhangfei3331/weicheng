using System.Runtime.CompilerServices;
using Q3mq8YKQpIp3u0fq7F;

namespace AGV.Database;

public abstract class InsertableDatabaseObject
{
	[CompilerGenerated]
	private string l2bHavDof;

	[CompilerGenerated]
	private bool TSTV3rdwJ;

	[CompilerGenerated]
	private bool floMN7Xk4;

	public string Id
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return l2bHavDof;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			l2bHavDof = value;
		}
	}

	public bool IsDirty
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TSTV3rdwJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			TSTV3rdwJ = value;
		}
	}

	public bool InsertNecessary
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return floMN7Xk4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			floMN7Xk4 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected InsertableDatabaseObject(string id, bool insertNecessary)
	{
		P6s0xdacLb6Wu9g005.VLDYdnszHwQlM();
		base._002Ector();
		Id = id;
		InsertNecessary = insertNecessary;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MarkDirty()
	{
		IsDirty = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ClearDirty()
	{
		IsDirty = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MarkInserted()
	{
		InsertNecessary = false;
	}

	public abstract SqlAndParameters GetInsertSql();

	public abstract SqlAndParameters GetUpdateSql();
}
