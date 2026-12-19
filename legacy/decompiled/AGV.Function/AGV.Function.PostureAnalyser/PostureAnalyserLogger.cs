using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Collections;
using AGV.Sensor;
using log4net;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.PostureAnalyser;

internal class PostureAnalyserLogger : IPostureAnalyserLogger
{
	private Gyroscope wrhgUkayZf;

	private WheelCoder L6kgto8kvI;

	private ISteeringCoder omBgCAnuQ7;

	private readonly string FdPg0Pdqbh;

	private static readonly byte[] NTRgvZuWRn;

	private CachedExecuter<Tuple<string, ImageDataAndTimeStamp, ImageDataAndTimeStamp>> er9guarPna;

	[CompilerGenerated]
	private bool UQvgR9pp9n;

	[CompilerGenerated]
	private bool QHBgxbprrp;

	private LaserDistance[] bStgE6UVJ4;

	private IDistanceSensor T64g71TO1W;

	private VelocitySensor SIng14xTjx;

	private bool q0igjZ6Kg1;

	private bool MnHgFw4fMU;

	public bool AllFrame
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return UQvgR9pp9n;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			UQvgR9pp9n = uQvgR9pp9n;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool mh1gil6hQ9()
	{
		return QHBgxbprrp;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void Lt6gJXNe7Q(bool P_0)
	{
		QHBgxbprrp = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PostureAnalyserLogger()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
		FdPg0Pdqbh = "log\\" + DateTime.Now.ToString("yyyyMMddHHmmss");
		er9guarPna = new CachedExecuter<Tuple<string, ImageDataAndTimeStamp, ImageDataAndTimeStamp>>(xZ3gnY5Fws, 100);
		SIng14xTjx = SencerManager.Manager.Devices.OfType<VelocitySensor>().FirstOrDefault();
		wrhgUkayZf = SencerManager.Manager.Devices.OfType<Gyroscope>().Where([MethodImpl(MethodImplOptions.NoInlining)] (Gyroscope x) =>
		{
			return x.Function == GyroscopeFunction.Z;
		}).FirstOrDefault();
		omBgCAnuQ7 = SencerManager.Manager.Devices.OfType<ISteeringCoder>().First();
		L6kgto8kvI = SencerManager.Manager.Devices.OfType<WheelCoder>().FirstOrDefault();
		bStgE6UVJ4 = SencerManager.Manager.Devices.OfType<LaserDistance>().ToArray();
		T64g71TO1W = SencerManager.Manager.Devices.OfType<IDistanceSensor>().FirstOrDefault([MethodImpl(MethodImplOptions.NoInlining)] (IDistanceSensor item) =>
		{
			return item.Function == "Y";
		});
		q0igjZ6Kg1 = SencerManager.Manager.Devices.OfType<Image>().Any([MethodImpl(MethodImplOptions.NoInlining)] (Image item) =>
		{
			return item.Function == CameraFunctionType.D;
		});
		MnHgFw4fMU = SencerManager.Manager.Devices.OfType<Image>().Any([MethodImpl(MethodImplOptions.NoInlining)] (Image item) =>
		{
			return item.Function == CameraFunctionType.U;
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Log(DateTime P_0, int P_1, Posture P_2, Posture P_3, bool P_4, double P_5, ImageDataAndTimeStamp P_6, ImageDataAndTimeStamp P_7)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0,7} ", P_1.ToString());
		stringBuilder.AppendFormat("{0} ", P_0.ToString("HH:mm:ss.ffff"));
		if (L6kgto8kvI != null)
		{
			stringBuilder.AppendFormat("L:{0,5} ", L6kgto8kvI.Left.ToString());
			stringBuilder.AppendFormat("R:{0,5} ", L6kgto8kvI.Right.ToString());
		}
		stringBuilder.AppendFormat("S:{0,11} ", omBgCAnuQ7.Value.ToString());
		if (wrhgUkayZf != null)
		{
			stringBuilder.AppendFormat("GO:{0,11} ", ((CoderSencerOf32Bits)wrhgUkayZf).Value.ToString());
			stringBuilder.AppendFormat("G:{0,11} ", wrhgUkayZf.Degree.ToString());
		}
		if (SIng14xTjx != null)
		{
			stringBuilder.AppendFormat("V:{0,5} ", SIng14xTjx.Value);
		}
		stringBuilder.AppendFormat("SH:{0,11} ", P_5.ToString());
		stringBuilder.AppendFormat("P:{0,25} ", P_2.ToString());
		stringBuilder.AppendFormat("O:{0,25} ", P_3.ToString());
		LaserDistance[] array = bStgE6UVJ4;
		foreach (LaserDistance laserDistance in array)
		{
			stringBuilder.Append(laserDistance.Function);
			stringBuilder.AppendFormat(":{0,6} ", laserDistance.Value.ToString());
		}
		if (T64g71TO1W != null)
		{
			stringBuilder.AppendFormat("LY:{0,6} ", T64g71TO1W.Value);
		}
		stringBuilder.AppendLine();
		ImageDataAndTimeStamp item = new ImageDataAndTimeStamp();
		if (P_6 != null && P_6.HasData && (AllFrame || (mh1gil6hQ9() && P_6.LastDetected)))
		{
			item = P_6;
		}
		ImageDataAndTimeStamp item2 = new ImageDataAndTimeStamp();
		if (P_7 != null && P_7.HasData && (AllFrame || (mh1gil6hQ9() && P_7.LastDetected)))
		{
			item2 = P_7;
		}
		er9guarPna.Add(Tuple.Create(stringBuilder.ToString(), item, item2));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void xZ3gnY5Fws(IEnumerable<Tuple<string, ImageDataAndTimeStamp, ImageDataAndTimeStamp>> P_0)
	{
		try
		{
			if (!AllFrame && !mh1gil6hQ9())
			{
				using (FileStream fileStream = new FileStream(FdPg0Pdqbh + ".txt", FileMode.Append))
				{
					foreach (Tuple<string, ImageDataAndTimeStamp, ImageDataAndTimeStamp> item in P_0)
					{
						byte[] bytes = Encoding.ASCII.GetBytes(item.Item1);
						fileStream.Write(bytes, 0, bytes.Length);
					}
					fileStream.Close();
					return;
				}
			}
			using FileStream fileStream2 = new FileStream(FdPg0Pdqbh + ".txt", FileMode.Append);
			using FileStream fileStream3 = new FileStream(FdPg0Pdqbh + "D.raws", FileMode.Append);
			using FileStream fileStream4 = new FileStream(FdPg0Pdqbh + "U.raws", FileMode.Append);
			foreach (Tuple<string, ImageDataAndTimeStamp, ImageDataAndTimeStamp> item2 in P_0)
			{
				byte[] bytes2 = Encoding.ASCII.GetBytes(item2.Item1);
				fileStream2.Write(bytes2, 0, bytes2.Length);
				iwRgoneS2O(fileStream3, item2.Item2);
				iwRgoneS2O(fileStream4, item2.Item3);
			}
			fileStream2.Close();
			fileStream3.Close();
			fileStream4.Close();
		}
		catch (Exception ex)
		{
			LogManager.GetLogger("AGV").Error(ex.Message);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void iwRgoneS2O(FileStream P_0, ImageDataAndTimeStamp P_1)
	{
		if (P_1.HasData)
		{
			byte[] bytes = BitConverter.GetBytes(P_1.Loop);
			P_0.Write(bytes, 0, bytes.Length);
			P_0.Write(P_1.Data, 0, P_1.Data.Length);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static PostureAnalyserLogger()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		NTRgvZuWRn = new byte[1];
	}
}
