using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.ErrorCode;
using AGV.Sensor;
using eIY1k4Uq0gXyHUKKPrb;
using hNVhfoNY7cpAMwaF6Si;
using iKo4cQtDCJERC6afmTp;
using log4net;

namespace AGV.Recorder;

internal class SimpleRecorder : E3KYgCUkbxu1Z1M34ih
{
	private double eF9yeqsNjm;

	private double TaYyb5aelq;

	private bool cAdyHP0OyU;

	private ConcurrentQueue<EventReport> lIOyjaTGcY;

	private Dictionary<int, EventReport> yiDyBTn0KX;

	private IVelocityDevice bkhywqvOky;

	private ILog CdNyyo2dhD;

	private static int GdOy3mhsFI;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Config()
	{
		if (File.Exists("Odometer.bak"))
		{
			byte[] array = File.ReadAllBytes("Odometer.bak");
			if (KCjyiQ4r1I(array))
			{
				TaYyb5aelq = BitConverter.ToDouble(array, 9);
			}
		}
		eF9yeqsNjm = TaYyb5aelq;
		bkhywqvOky = AGV.Sensor.SencerManager.Manager.Devices.OfType<IVelocityDevice>().Last();
		AGV.Sensor.SencerManager.Manager.DataRefreshed += w4ZytEdi8p;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool KCjyiQ4r1I(byte[] P_0)
	{
		if (P_0.Length == 20)
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void w4ZytEdi8p(object P_0, EventArgs P_1)
	{
		TaYyb5aelq += Math.Abs(bkhywqvOky.Distance);
		if (TaYyb5aelq - eF9yeqsNjm > 100.0 && !cAdyHP0OyU)
		{
			cAdyHP0OyU = true;
			ThreadPool.QueueUserWorkItem(zYTyN813ms, TaYyb5aelq);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zYTyN813ms(object P_0)
	{
		double value = (double)P_0;
		byte[] array = new byte[20]
		{
			170, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0
		};
		BitConverter.GetBytes(0).CopyTo(array, 1);
		BitConverter.GetBytes(value).CopyTo(array, 9);
		array[19] = 85;
		File.WriteAllBytes("Odometer.bak", array);
		eF9yeqsNjm = value;
		cAdyHP0OyU = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double yK7VQ7LNoPS()
	{
		return TaYyb5aelq;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void eg2VQu1iNLi(string P_0)
	{
		if (lIOyjaTGcY.TryPeek(out var result) && result.EventId == P_0)
		{
			lIOyjaTGcY.TryDequeue(out result);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Xe0yRDjhBY(EventReport P_0)
	{
		lIOyjaTGcY.Enqueue(P_0);
		while (lIOyjaTGcY.Count() > 1000)
		{
			if (lIOyjaTGcY.TryDequeue(out var result) && CdNyyo2dhD.IsInfoEnabled)
			{
				CdNyyo2dhD.Info("skip event id :" + result.EventId);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void K7LVQKnNNJb(int P_0, EventState P_1, string P_2)
	{
		if (CdNyyo2dhD.IsInfoEnabled)
		{
			CdNyyo2dhD.Info($"ErrorCode:{Convert.ToString(P_0, 16)} Level:{syZerytofnxIMotwmWY.STamAlNruF(P_0)} Detail:{P_2}");
		}
		if ((P_0 & 0xF00000) < 3145728)
		{
			return;
		}
		switch (P_1)
		{
		case EventState.Happened:
		{
			GdOy3mhsFI++;
			EventReport value2 = new EventReport
			{
				Code = P_0,
				EventState = P_1,
				Time = DateTime.Now,
				Detail = P_2,
				EventId = DateTime.Now.ToString("o") + "_" + GdOy3mhsFI
			};
			yiDyBTn0KX.Add(P_0, value2);
			while (yiDyBTn0KX.Count() > 1000)
			{
				int key = yiDyBTn0KX.First().Key;
				yiDyBTn0KX.Remove(key);
				if (CdNyyo2dhD.IsInfoEnabled)
				{
					CdNyyo2dhD.Info("skip event code :" + key);
				}
			}
			break;
		}
		case EventState.Recover:
		{
			if (yiDyBTn0KX.TryGetValue(P_0, out var value))
			{
				yiDyBTn0KX.Remove(P_0);
				Xe0yRDjhBY(value);
			}
			break;
		}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool rrsVQaM4d6i(out EventReport P_0)
	{
		if (lIOyjaTGcY.TryPeek(out P_0))
		{
			return true;
		}
		P_0 = new EventReport();
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string mDoVQyVlIdW(int P_0)
	{
		return ErrorCodeDictionary.Dictionary.LookUpInfo(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SimpleRecorder()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		lIOyjaTGcY = new ConcurrentQueue<EventReport>();
		yiDyBTn0KX = new Dictionary<int, EventReport>();
		CdNyyo2dhD = LogManager.GetLogger("AGV");
		base._002Ector();
	}
}
