using System;
using System.IO;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class Rplidar_Serial : Rplidar
{
	private SerialPort VxGJB1k71k;

	[CompilerGenerated]
	private string HIbJePQsSV;

	[XmlAttribute]
	public string PortName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return HIbJePQsSV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			HIbJePQsSV = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Rplidar_Serial()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		base.Config();
		init();
		VxGJB1k71k = new SerialPort(PortName, 115200, (Parity)0, 8, (StopBits)1);
		VxGJB1k71k.Open();
		SensorBase.LogInformation(PortName + " was opened to success");
		_configThread = new Thread(ConfigThread);
		_configThread.Start();
		Thread.Sleep(10);
		_receiveThread = new Thread(ReceiveThread);
		_receiveThread.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void oxFJLW9BWG()
	{
		VxGJB1k71k.Write(CMD_STOP, 0, CMD_STOP.Length);
		VxGJB1k71k.Write(CMD_RESET, 0, CMD_RESET.Length);
		if (base.PWM)
		{
			VxGJB1k71k.Write(CMD_W0, 0, CMD_W0.Length);
			Thread.Sleep(500);
			VxGJB1k71k.Write(CMD_W600, 0, CMD_W600.Length);
			Thread.Sleep(500);
		}
		VxGJB1k71k.Write(CMD_EXPRESS_SCAN, 0, CMD_EXPRESS_SCAN.Length);
		Thread.Sleep(500);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void ConfigThread()
	{
		oxFJLW9BWG();
		SensorBase.LogInformation("StartExpressScan");
		Console.WriteLine("StartExpressScan");
		_latestTime = DateTime.Now;
		while (_isStartScan)
		{
			TimeSpan timeSpan = DateTime.Now - _latestTime;
			if (timeSpan.TotalMilliseconds > 2000.0)
			{
				TimeSpan timeSpan2 = timeSpan;
				SensorBase.LogInformation("Receive laser data " + timeSpan2.ToString() + "ms more than 2000ms time");
				timeSpan2 = timeSpan;
				Console.WriteLine("Receive laser data " + timeSpan2.ToString() + "ms more than 2000ms time");
				oxFJLW9BWG();
				SensorBase.LogInformation(DateTime.Now.ToString() + " Laser reboot");
				Console.WriteLine(DateTime.Now.ToString() + " Laser reboot");
				_latestTime = DateTime.Now;
			}
			Thread.Sleep(50);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void ReceiveThread()
	{
		byte[] array = new byte[336];
		Stream baseStream = VxGJB1k71k.BaseStream;
		int num = 0;
		while (_isStartScan)
		{
			Thread.Sleep(10);
			int num2 = baseStream.Read(array, num, array.Length - num) + num;
			SensorBase.LogInformation("SlamTec Receive Data " + (num2 - num));
			if (num2 > 0)
			{
				_latestTime = DateTime.Now;
			}
			if (num2 < 84)
			{
				continue;
			}
			int num3 = 0;
			while (num3 + 84 <= num2)
			{
				if (!Check(array, num3))
				{
					num3++;
					continue;
				}
				LaserPointGroup laserPointGroup = DecomposeLaserPointGroup(array, num3);
				num3 += 84;
				if (!_isLastLaserPointGroupRdy)
				{
					_lastLaserPointGroup = laserPointGroup;
					_isLastLaserPointGroupRdy = true;
				}
				else
				{
					LastLaserPointGroup2Normal(laserPointGroup.W_q6);
					AddPointGrop2Circle(_lastLaserPointGroup);
					_lastLaserPointGroup = laserPointGroup;
				}
			}
			for (int i = num3; i < num2; i++)
			{
				array[i - num3] = array[i];
			}
			num = num2 - num3;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		if (_isStartScan)
		{
			VxGJB1k71k.Write(CMD_W0, 0, CMD_STOP.Length);
			VxGJB1k71k.Write(CMD_STOP, 0, CMD_STOP.Length);
			Thread.Sleep(100);
			_configThread.Abort();
			_receiveThread.Abort();
			_isStartScan = false;
			VxGJB1k71k.Close();
		}
		base.Close();
	}
}
