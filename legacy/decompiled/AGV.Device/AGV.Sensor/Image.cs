using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public abstract class Image : SensorBase, ISensor, IItemsDisplay
{
	public static readonly long TimeStampLoop;

	[CompilerGenerated]
	private CameraFunctionType k7py2pPR3k;

	[CompilerGenerated]
	private long NaByF6ORtO;

	[CompilerGenerated]
	private long P9By8rHNlv;

	[CompilerGenerated]
	private int bptypYfFyF;

	[CompilerGenerated]
	private int vIyyMCDW29;

	[CompilerGenerated]
	private EventHandler<ImageCapturedEventArgs> Wwuy7LGQ7P;

	[CompilerGenerated]
	private bool gDUyXP6NK3;

	private int t8dykS3BLg;

	[CompilerGenerated]
	private bool hSTyHD6oUa;

	private Queue<DateTime> BGCygPjbvW;

	[XmlAttribute]
	public CameraFunctionType Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return k7py2pPR3k;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			k7py2pPR3k = value;
		}
	}

	[XmlIgnore]
	public long TimeStamp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return NaByF6ORtO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			NaByF6ORtO = value;
		}
	}

	[XmlIgnore]
	protected long LatestTimeStamp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return P9By8rHNlv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			P9By8rHNlv = value;
		}
	}

	[XmlAttribute]
	public int Height
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bptypYfFyF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			bptypYfFyF = value;
		}
	}

	[XmlAttribute]
	public int Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return vIyyMCDW29;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			vIyyMCDW29 = value;
		}
	}

	[XmlIgnore]
	public bool NewData
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gDUyXP6NK3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			gDUyXP6NK3 = value;
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Function switch
			{
				CameraFunctionType.D => "下视图象", 
				CameraFunctionType.U => "上视图象", 
				_ => throw new NotSupportedException("Function"), 
			};
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = LatestTimeStamp.ToString();
			array[1] = t8dykS3BLg.ToString();
			return array;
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

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return hSTyHD6oUa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			hSTyHD6oUa = value;
		}
	}

	public event EventHandler<ImageCapturedEventArgs> ImageCaptured
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<ImageCapturedEventArgs> eventHandler = Wwuy7LGQ7P;
			EventHandler<ImageCapturedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ImageCapturedEventArgs> value2 = (EventHandler<ImageCapturedEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Wwuy7LGQ7P, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<ImageCapturedEventArgs> eventHandler = Wwuy7LGQ7P;
			EventHandler<ImageCapturedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ImageCapturedEventArgs> value2 = (EventHandler<ImageCapturedEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref Wwuy7LGQ7P, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Image()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		BGCygPjbvW = new Queue<DateTime>();
		base._002Ector(307200);
		Height = 480;
		Width = 640;
		Function = CameraFunctionType.Undefined;
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(Height * Width);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnImageCaptured(Func<object, byte[]> getData, Func<object, long> getTimeStamp, object image)
	{
		LatestTimeStamp = getTimeStamp(image);
		if (Wwuy7LGQ7P != null)
		{
			Wwuy7LGQ7P(this, new ImageCapturedEventArgs
			{
				TimeStamp = LatestTimeStamp,
				Data = getData(image)
			});
		}
		lock (BGCygPjbvW)
		{
			DateTime dateTime = DateTime.Now.AddSeconds(-1.0);
			while (BGCygPjbvW.Count > 0 && BGCygPjbvW.Peek() < dateTime)
			{
				BGCygPjbvW.Dequeue();
			}
			BGCygPjbvW.Enqueue(DateTime.Now);
			t8dykS3BLg = BGCygPjbvW.Count;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Image()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		TimeStampLoop = 3600000000L;
	}
}
