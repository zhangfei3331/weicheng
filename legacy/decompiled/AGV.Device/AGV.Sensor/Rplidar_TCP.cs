using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class Rplidar_TCP : Rplidar
{
	[CompilerGenerated]
	private string tcKJGcrpIx;

	[CompilerGenerated]
	private int iBdJzTdXRO;

	private static Socket htW3NEJeVN;

	[XmlAttribute]
	public string IP
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tcKJGcrpIx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tcKJGcrpIx = value;
		}
	}

	[XmlAttribute]
	public int Port
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iBdJzTdXRO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			iBdJzTdXRO = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Rplidar_TCP()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		init();
		IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(IP), Port);
		htW3NEJeVN = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
		htW3NEJeVN.Connect(remoteEP);
		SensorBase.LogInformation("Connect + " + IP + ":" + Port);
		_configThread = new Thread(ConfigThread);
		_configThread.Start();
		Thread.Sleep(10);
		_receiveThread = new Thread(ReceiveThread);
		_receiveThread.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void goDJx7LyMR()
	{
		htW3NEJeVN.Send(CMD_STOP);
		htW3NEJeVN.Send(CMD_RESET);
		if (base.PWM)
		{
			htW3NEJeVN.Send(CMD_W0);
			Thread.Sleep(500);
			htW3NEJeVN.Send(CMD_W600);
			Thread.Sleep(500);
		}
		htW3NEJeVN.Send(CMD_EXPRESS_SCAN);
		Thread.Sleep(500);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void ConfigThread()
	{
		goDJx7LyMR();
		SensorBase.LogInformation("StartExpressScan");
		_latestTime = DateTime.Now;
		while (_isStartScan)
		{
			TimeSpan timeSpan = DateTime.Now - _latestTime;
			if (timeSpan.TotalMilliseconds > 2000.0)
			{
				TimeSpan timeSpan2 = timeSpan;
				SensorBase.LogInformation("Receive laser data " + timeSpan2.ToString() + "ms more than 2000ms time");
				goDJx7LyMR();
				SensorBase.LogInformation(DateTime.Now.ToString() + " Laser reboot");
				_latestTime = DateTime.Now;
			}
			Thread.Sleep(50);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void ReceiveThread()
	{
		byte[] array = new byte[336];
		int num = 0;
		while (_isStartScan)
		{
			Thread.Sleep(10);
			int num2 = htW3NEJeVN.Receive(array, num, array.Length - num, SocketFlags.None) + num;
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
			htW3NEJeVN.Send(CMD_STOP);
			htW3NEJeVN.Send(CMD_W0);
			Thread.Sleep(100);
			_configThread.Abort();
			_receiveThread.Abort();
			_isStartScan = false;
			htW3NEJeVN.Close();
		}
		base.Close();
	}
}
