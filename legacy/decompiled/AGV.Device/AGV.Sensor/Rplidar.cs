using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public abstract class Rplidar : LaserScanner
{
	protected struct LaserPointCore
	{
		public bool is_start;

		public int dth_q6;

		public int distance;
	}

	protected class LaserPointGroup
	{
		public int W_q6;

		public LaserPointCore[] Points;

		public bool Start;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public LaserPointGroup()
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
			Points = new LaserPointCore[32];
		}
	}

	protected const int GROUP_BYTE_LENGTH = 84;

	protected const int GROUP_POINT_COUNT = 32;

	protected const int SCANFRAME_MAX_COUNT = 2048;

	protected byte[] CMD_STOP;

	protected byte[] CMD_RESET;

	protected byte[] CMD_W0;

	protected byte[] CMD_W600;

	protected byte[] CMD_EXPRESS_SCAN;

	protected Thread _receiveThread;

	protected Thread _configThread;

	protected DateTime _latestTime;

	protected LaserPointCore[] _curCircleData;

	protected int _curCircleDataCount;

	protected LaserPointGroup _lastLaserPointGroup;

	protected bool _isLastLaserPointGroupRdy;

	[CompilerGenerated]
	private bool BsiJoZLJRO;

	private Queue<DateTime> O3wJsJjhHL;

	private int qRcJiHl6ng;

	private DateTime E5nJ5CiLuL;

	[XmlAttribute]
	public bool PWM
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return BsiJoZLJRO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			BsiJoZLJRO = value;
		}
	}

	public override string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[base.ItemsCount];
			array[0] = E5nJ5CiLuL.ToString("mm:ss.ff");
			array[1] = qRcJiHl6ng.ToString();
			return array;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool ehfJEvreNq()
	{
		double num = 360.0 / (double)_curCircleDataCount;
		int num2 = 0;
		for (num2 = 0; num2 < _curCircleDataCount; num2++)
		{
			if (_curCircleData[num2].distance == 0)
			{
				continue;
			}
			while (num2 != 0)
			{
				num2--;
				double num3 = (double)((float)_curCircleData[num2 + 1].dth_q6 / 64f) - num;
				if (num3 < 0.0)
				{
					num3 = 0.0;
				}
				_curCircleData[num2].dth_q6 = (int)(num3 * 64.0);
			}
			break;
		}
		if (num2 == _curCircleDataCount)
		{
			return false;
		}
		for (num2 = _curCircleDataCount - 1; num2 >= 0; num2--)
		{
			if (_curCircleData[num2].distance != 0)
			{
				while (num2 != _curCircleDataCount - 1)
				{
					num2++;
					double num4 = (double)((float)_curCircleData[num2 - 1].dth_q6 / 64f) + num;
					if (num4 > 360.0)
					{
						num4 -= 360.0;
					}
					_curCircleData[num2].dth_q6 = (int)(num4 * 64.0);
				}
				break;
			}
		}
		double num5 = (float)_curCircleData[0].dth_q6 / 64f;
		for (num2 = 1; num2 < _curCircleDataCount; num2++)
		{
			if (_curCircleData[num2].distance == 0)
			{
				double num6 = num5 + (double)num2 * num;
				if (num6 > 360.0)
				{
					num6 -= 360.0;
				}
				_curCircleData[num2].dth_q6 = (int)(num6 * 64.0);
			}
		}
		for (num2 = 0; num2 < _curCircleDataCount - 1; num2++)
		{
			for (int i = num2 + 1; i < _curCircleDataCount; i++)
			{
				if (_curCircleData[num2].dth_q6 > _curCircleData[i].dth_q6)
				{
					LaserPointCore laserPointCore = _curCircleData[num2];
					_curCircleData[num2] = _curCircleData[i];
					_curCircleData[i] = laserPointCore;
				}
			}
		}
		return true;
	}

	protected abstract void ReceiveThread();

	protected abstract void ConfigThread();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Check(byte[] data, int offset)
	{
		if ((data[offset] & 0xF0) == 160 && (data[offset + 1] & 0xF0) == 80)
		{
			byte b = (byte)((data[offset] & 0xF) | (data[offset + 1] << 4));
			byte b2 = 0;
			for (int i = 2; i < 84; i++)
			{
				b2 ^= data[i + offset];
			}
			return b == b2;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected LaserPointGroup DecomposeLaserPointGroup(byte[] data, int offset)
	{
		LaserPointGroup laserPointGroup = new LaserPointGroup();
		laserPointGroup.W_q6 = data[offset + 2] + ((data[offset + 3] & 0x7F) << 8);
		laserPointGroup.Start = ((data[offset + 3] >> 7) & 1) == 1;
		for (int i = 0; i < laserPointGroup.Points.Length; i += 2)
		{
			int num = offset + 4 + i / 2 * 5;
			laserPointGroup.Points[i] = new LaserPointCore
			{
				dth_q6 = ((data[num + 4] & 0xF) | ((data[num] & 3) << 4)) << 3,
				distance = (data[num] >> 2) + (data[num + 1] << 6)
			};
			laserPointGroup.Points[i + 1] = new LaserPointCore
			{
				dth_q6 = ((data[num + 4] >> 4) | ((data[num + 2] & 3) << 4)) << 3,
				distance = (data[num + 2] >> 2) + (data[num + 3] << 6)
			};
		}
		return laserPointGroup;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void LastLaserPointGroup2Normal(int currentLaserPointGroup_W_q6)
	{
		int num = currentLaserPointGroup_W_q6 << 2;
		int num2 = _lastLaserPointGroup.W_q6 << 2;
		int num3 = num - num2;
		if (num2 > num)
		{
			num3 += 92160;
		}
		int num4 = num3 << 3;
		int num5 = num2 << 8;
		for (int i = 0; i < 32; i++)
		{
			int dth_q = _lastLaserPointGroup.Points[i].dth_q6;
			_lastLaserPointGroup.Points[i].dth_q6 = num5 - (dth_q << 10) >> 10;
			_lastLaserPointGroup.Points[i].is_start = (((num5 + num4) % 23592960 < num4) ? true : false);
			num5 += num4;
			if (_lastLaserPointGroup.Points[i].dth_q6 < 0)
			{
				_lastLaserPointGroup.Points[i].dth_q6 += 23040;
			}
			if (_lastLaserPointGroup.Points[i].dth_q6 >= 23040)
			{
				_lastLaserPointGroup.Points[i].dth_q6 -= 23040;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnDataRefreshed(LaserPointGroup laserPointGroup)
	{
		List<LaserPoint> list = new List<LaserPoint>();
		for (int i = 0; i < 32; i++)
		{
			LaserPoint item = new LaserPoint
			{
				T = (float)laserPointGroup.Points[i].dth_q6 / 64f,
				D = laserPointGroup.Points[i].distance
			};
			list.Add(item);
		}
		OnDataRefreshed(list);
		E5nJ5CiLuL = DateTime.Now;
		lock (O3wJsJjhHL)
		{
			DateTime dateTime = DateTime.Now.AddSeconds(-1.0);
			while (O3wJsJjhHL.Count > 0 && O3wJsJjhHL.Peek() < dateTime)
			{
				O3wJsJjhHL.Dequeue();
			}
			O3wJsJjhHL.Enqueue(DateTime.Now);
			qRcJiHl6ng = O3wJsJjhHL.Count;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void AddPointGrop2Circle(LaserPointGroup laserPointGroup)
	{
		for (int i = 0; i < 32; i++)
		{
			if (laserPointGroup.Points[i].is_start)
			{
				if (_curCircleData[0].is_start && ehfJEvreNq())
				{
					List<LaserPoint> list = new List<LaserPoint>();
					for (int j = 0; j < _curCircleDataCount; j++)
					{
						LaserPoint item = new LaserPoint
						{
							D = _curCircleData[j].distance,
							T = (float)_curCircleData[j].dth_q6 / 64f
						};
						list.Add(item);
					}
					OnCirclePointsReceived(list);
					lock (O3wJsJjhHL)
					{
						DateTime dateTime = DateTime.Now.AddSeconds(-1.0);
						while (O3wJsJjhHL.Count > 0 && O3wJsJjhHL.Peek() < dateTime)
						{
							O3wJsJjhHL.Dequeue();
						}
						O3wJsJjhHL.Enqueue(DateTime.Now);
						qRcJiHl6ng = O3wJsJjhHL.Count;
					}
				}
				_curCircleDataCount = 0;
			}
			_curCircleData[_curCircleDataCount++] = laserPointGroup.Points[i];
			if (_curCircleDataCount == 2048)
			{
				_curCircleDataCount--;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void init()
	{
		_isLastLaserPointGroupRdy = false;
		_curCircleData = new LaserPointCore[2048];
		_curCircleDataCount = 0;
		PWM = true;
		_isStartScan = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected Rplidar()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		CMD_STOP = new byte[2] { 165, 37 };
		CMD_RESET = new byte[2] { 165, 64 };
		CMD_W0 = new byte[6] { 165, 240, 2, 0, 0, 87 };
		CMD_W600 = new byte[6] { 165, 240, 2, 148, 2, 193 };
		CMD_EXPRESS_SCAN = new byte[9] { 165, 130, 5, 0, 0, 0, 0, 0, 34 };
		O3wJsJjhHL = new Queue<DateTime>();
		base._002Ector();
	}
}
