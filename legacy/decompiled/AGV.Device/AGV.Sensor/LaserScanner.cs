using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public abstract class LaserScanner : SensorBase, ILaserScanner, ISensor, IItemsDisplay
{
	[CompilerGenerated]
	private LaserPositionType Dj9JtNx6I3;

	[CompilerGenerated]
	private bool x7vJ6mMtLM;

	protected bool _isStartScan;

	protected double _range;

	protected double _resolution;

	protected double _frequency;

	[CompilerGenerated]
	private EventHandler<LaserScannerEventArgs> okMJOVswxf;

	[CompilerGenerated]
	private EventHandler<LaserScannerEventArgs> QeyJY6QKtN;

	[XmlAttribute]
	public LaserPositionType Position
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Dj9JtNx6I3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Dj9JtNx6I3 = value;
		}
	}

	public abstract string[] Items { get; }

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return x7vJ6mMtLM;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			x7vJ6mMtLM = value;
		}
	}

	public int ItemsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 2;
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Position switch
			{
				LaserPositionType.Back => "后激光扫描仪", 
				LaserPositionType.Front => "前激光扫描仪", 
				_ => throw new NotSupportedException("Position"), 
			};
		}
	}

	public event EventHandler<LaserScannerEventArgs> DataRefreshed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<LaserScannerEventArgs> eventHandler = okMJOVswxf;
			EventHandler<LaserScannerEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<LaserScannerEventArgs> value2 = (EventHandler<LaserScannerEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref okMJOVswxf, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<LaserScannerEventArgs> eventHandler = okMJOVswxf;
			EventHandler<LaserScannerEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<LaserScannerEventArgs> value2 = (EventHandler<LaserScannerEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref okMJOVswxf, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<LaserScannerEventArgs> CirclePointsReceived
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<LaserScannerEventArgs> eventHandler = QeyJY6QKtN;
			EventHandler<LaserScannerEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<LaserScannerEventArgs> value2 = (EventHandler<LaserScannerEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref QeyJY6QKtN, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<LaserScannerEventArgs> eventHandler = QeyJY6QKtN;
			EventHandler<LaserScannerEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<LaserScannerEventArgs> value2 = (EventHandler<LaserScannerEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref QeyJY6QKtN, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LaserScanner()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(0);
		SensorBase.LogInformation("SlamTecLaserScanner Created");
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnDataRefreshed(IEnumerable<LaserPoint> points)
	{
		if (okMJOVswxf != null)
		{
			okMJOVswxf(this, new LaserScannerEventArgs
			{
				Points = points.ToArray()
			});
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnCirclePointsReceived(IEnumerable<LaserPoint> points)
	{
		if (QeyJY6QKtN != null)
		{
			QeyJY6QKtN(this, new LaserScannerEventArgs
			{
				Points = points.ToArray()
			});
		}
	}
}
