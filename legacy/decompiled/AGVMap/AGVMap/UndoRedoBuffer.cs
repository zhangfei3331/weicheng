using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

public class UndoRedoBuffer
{
	private ObservableCollection<EditCommandBase> V4QmlDd6pt;

	private ObservableCollection<EditCommandBase> bV7mynAyE5;

	private bool WuumFi3JaC;

	private bool HRNmNBw5lG;

	public bool Dirty
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return HRNmNBw5lG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			HRNmNBw5lG = value;
		}
	}

	public bool CanCapture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return WuumFi3JaC;
		}
	}

	public bool CanUndo
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return V4QmlDd6pt.Count > 0;
		}
	}

	public bool CanRedo
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return bV7mynAyE5.Count > 0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public UndoRedoBuffer()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		V4QmlDd6pt = new ObservableCollection<EditCommandBase>();
		bV7mynAyE5 = new ObservableCollection<EditCommandBase>();
		WuumFi3JaC = true;
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Clear()
	{
		V4QmlDd6pt.Clear();
		bV7mynAyE5.Clear();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddCommand(EditCommandBase command)
	{
		if (WuumFi3JaC && command != null)
		{
			V4QmlDd6pt.Add(command);
			bV7mynAyE5.Clear();
			Dirty = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool DoUndo(IMap map)
	{
		if (!V4QmlDd6pt.Any())
		{
			return false;
		}
		WuumFi3JaC = false;
		EditCommandBase editCommandBase = V4QmlDd6pt[V4QmlDd6pt.Count - 1];
		bool result = editCommandBase.DoUndo(map);
		V4QmlDd6pt.RemoveAt(V4QmlDd6pt.Count - 1);
		bV7mynAyE5.Add(editCommandBase);
		WuumFi3JaC = true;
		Dirty = true;
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool DoRedo(IMap map)
	{
		if (!bV7mynAyE5.Any())
		{
			return false;
		}
		WuumFi3JaC = false;
		EditCommandBase editCommandBase = bV7mynAyE5[bV7mynAyE5.Count - 1];
		bool result = editCommandBase.DoRedo(map);
		bV7mynAyE5.RemoveAt(bV7mynAyE5.Count - 1);
		V4QmlDd6pt.Add(editCommandBase);
		WuumFi3JaC = true;
		Dirty = true;
		return result;
	}
}
