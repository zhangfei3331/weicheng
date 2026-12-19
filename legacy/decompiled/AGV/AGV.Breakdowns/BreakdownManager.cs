using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Breakdowns.Tester;
using AGV.Data;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns;

internal class BreakdownManager
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public IBreakdown item;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass19_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CRecordEvent_003Eb__0(IBreakdown o)
		{
			return item.EventCode != o.EventCode;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_1
	{
		public IBreakdown item;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass19_1()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CRecordEvent_003Eb__1(IBreakdown o)
		{
			return item.EventCode != o.EventCode;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public IBreakdown breakdown;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass23_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CAddBreakdownsIfNotExist_003Eb__0(IBreakdown item)
		{
			return item.EventCode == breakdown.EventCode;
		}
	}

	[CompilerGenerated]
	private static BreakdownManager kueGNdrZI4;

	private IEnumerable<IBreakdown> Y0QGRlcLWA;

	private IEnumerable<IBreakdown> e1wGeegA24;

	private IList<IBreakdownTester> oUCGbEKKsT;

	private IList<IBreakdownTester> c7CGHv1LUI;

	private ConcurrentQueue<IBreakdown> y3QGjw8Nr1;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public static BreakdownManager LalQzPqFBI()
	{
		return kueGNdrZI4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private static void FtwGTJBd1B(BreakdownManager P_0)
	{
		kueGNdrZI4 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void bJ4QVIOVoc()
	{
		if (LalQzPqFBI() == null)
		{
			FtwGTJBd1B(new BreakdownManager());
			LalQzPqFBI().Initialize();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public IEnumerable<IBreakdown> cx3GAKdZaV()
	{
		return e1wGeegA24;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public IEnumerable<IBreakdown> RTJGilorjP()
	{
		return Y0QGRlcLWA;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private BreakdownManager()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		y3QGjw8Nr1 = new ConcurrentQueue<IBreakdown>();
		base._002Ector();
		e1wGeegA24 = Enumerable.Empty<IBreakdown>();
		Y0QGRlcLWA = Enumerable.Empty<IBreakdown>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		Interlocked.Exchange(ref Y0QGRlcLWA, Enumerable.Empty<IBreakdown>());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void fD2QSR57Zn()
	{
		foreach (IBreakdownTester item in oUCGbEKKsT)
		{
			item.Close();
		}
		foreach (IBreakdownTester item2 in c7CGHv1LUI)
		{
			item2.Close();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Initialize()
	{
		try
		{
			BreakdownConfigs breakdownConfigs = BreakdownConfigs.UmTQgIJ1nH(Configurable.SearchConfigFile("Breakdowns.config"));
			BreakdownTester[] all = breakdownConfigs.All;
			if (all.Length != breakdownConfigs.Count)
			{
				throw new Exception($"配置中读取到的数量{breakdownConfigs.Count}与配置的{all.Length}不符");
			}
			oUCGbEKKsT = new List<IBreakdownTester>();
			BreakdownTester[] array = all;
			foreach (BreakdownTester item in array)
			{
				oUCGbEKKsT.Add(item);
			}
			if (!oUCGbEKKsT.OfType<StopButtonTester>().Any())
			{
				throw new Exception("miss the breakdown test of stop button");
			}
			if (!oUCGbEKKsT.OfType<DelayedBreakdownTester>().Any())
			{
				throw new Exception("miss the breakdown test of delayed");
			}
			LaserCloseTester item2 = new LaserCloseTester();
			ErrorCodeTester item3 = new ErrorCodeTester();
			c7CGHv1LUI = new List<IBreakdownTester>();
			c7CGHv1LUI.Add(item2);
			c7CGHv1LUI.Add(item3);
			foreach (IBreakdownTester item4 in c7CGHv1LUI)
			{
				item4.Config();
			}
			foreach (IBreakdownTester item5 in oUCGbEKKsT)
			{
				if (item5.Enable)
				{
					item5.Config();
				}
			}
		}
		catch (Exception innerException)
		{
			throw new ArgumentException("无效的异常系统配置", innerException);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private List<IBreakdown> khAQFVSbaT()
	{
		List<IBreakdown> list = new List<IBreakdown>();
		foreach (IBreakdownTester item in oUCGbEKKsT)
		{
			if (item.Enable)
			{
				IBreakdown breakdown = item.Test();
				if (breakdown != null)
				{
					list.Add(breakdown);
				}
			}
		}
		foreach (IBreakdownTester item2 in c7CGHv1LUI)
		{
			IBreakdown breakdown2 = item2.Test();
			if (breakdown2 != null)
			{
				list.Add(breakdown2);
			}
		}
		sjnQdn8Wop(list, y3QGjw8Nr1);
		IBreakdown result;
		while (y3QGjw8Nr1.TryDequeue(out result))
		{
		}
		sjnQdn8Wop(list, Y0QGRlcLWA);
		Interlocked.Exchange(ref Y0QGRlcLWA, list.Where([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown o) =>
		{
			return o.Emergency > Emergency.Alarm;
		}));
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Refresh()
	{
		List<IBreakdown> list = khAQFVSbaT();
		zRpQnHsrdX(list, e1wGeegA24);
		Interlocked.Exchange(ref e1wGeegA24, list);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zRpQnHsrdX(IEnumerable<IBreakdown> P_0, IEnumerable<IBreakdown> P_1)
	{
		using (IEnumerator<IBreakdown> enumerator = P_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass19_0();
				CS_0024_003C_003E8__locals8.item = enumerator.Current;
				if (P_1.All([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown o) =>
				{
					return CS_0024_003C_003E8__locals8.item.EventCode != o.EventCode;
				}))
				{
					App.AGV.U9ib5y2E4Z().K7LVQKnNNJb(CS_0024_003C_003E8__locals8.item.EventCode, EventState.Happened, CS_0024_003C_003E8__locals8.item.Information + " Happened");
				}
			}
		}
		using IEnumerator<IBreakdown> enumerator = P_1.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_003C_003Ec__DisplayClass19_1 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass19_1();
			CS_0024_003C_003E8__locals9.item = enumerator.Current;
			if (P_0.All([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown o) =>
			{
				return CS_0024_003C_003E8__locals9.item.EventCode != o.EventCode;
			}))
			{
				App.AGV.U9ib5y2E4Z().K7LVQKnNNJb(CS_0024_003C_003E8__locals9.item.EventCode, EventState.Recover, CS_0024_003C_003E8__locals9.item.Information + " Finnished");
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Ih8Q7suDqD(IBreakdown P_0)
	{
		if (P_0 != null)
		{
			y3QGjw8Nr1.Enqueue(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ccaQZcgHCs(Type P_0)
	{
		foreach (RuntimeBreakdownTesterBase item in oUCGbEKKsT.OfType<RuntimeBreakdownTesterBase>())
		{
			if (item.GetType() == P_0)
			{
				return item.Raise();
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void sjnQdn8Wop(IList<IBreakdown> P_0, IEnumerable<IBreakdown> P_1)
	{
		using IEnumerator<IBreakdown> enumerator = P_1.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass23_0();
			CS_0024_003C_003E8__locals3.breakdown = enumerator.Current;
			if (!P_0.Any([MethodImpl(MethodImplOptions.NoInlining)] (IBreakdown item) =>
			{
				return item.EventCode == CS_0024_003C_003E8__locals3.breakdown.EventCode;
			}))
			{
				P_0.Add(CS_0024_003C_003E8__locals3.breakdown);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void dc5QImKuVc()
	{
		foreach (IBreakdown item in e1wGeegA24)
		{
			if (item.Action != null)
			{
				item.Action(item);
			}
		}
	}
}
