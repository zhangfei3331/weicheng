using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Function.PostureAnalyser;
using AGV.Sensor;
using log4net;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.PostureAnalyser;

public abstract class PostureAnalyserBase : IPostureAnalyser
{
	[CompilerGenerated]
	private static int Conghw6Ghv;

	[CompilerGenerated]
	private double nFKgYBRmlv;

	[CompilerGenerated]
	private Posture sSegZTDIWm;

	[CompilerGenerated]
	private Posture rmcgA6W61x;

	[CompilerGenerated]
	private Posture RWIgq4HSeg;

	[CompilerGenerated]
	private string p9MgMeVvgN;

	[CompilerGenerated]
	private bool do7g2bjWbJ;

	[CompilerGenerated]
	private EventHandler<MarkerEventArgs> u9Pgd4iyuw;

	[CompilerGenerated]
	private EventHandler<MarkerEventArgs> IFVgTCFYV5;

	[CompilerGenerated]
	private bool je6gDQTDLF;

	[CompilerGenerated]
	private IPostureAnalyserLogger q86gSY2EuN;

	private int mVNg5j1Pg5;

	[CompilerGenerated]
	private Gyroscope VYXgsgf6lM;

	protected List<int> error_codes_;

	private PostureAnalyserDistrictHelper wlWg9DCole;

	private int iAOgOE2hj9;

	private int lBmgfkl314;

	public static int Frequency
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Conghw6Ghv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Conghw6Ghv = value;
		}
	}

	public double Reliability
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return nFKgYBRmlv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			nFKgYBRmlv = value;
		}
	}

	public Posture Posture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return sSegZTDIWm;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			sSegZTDIWm = value;
		}
	}

	public Posture ArmPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rmcgA6W61x;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			rmcgA6W61x = value;
		}
	}

	public Posture Odometer
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return RWIgq4HSeg;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			RWIgq4HSeg = value;
		}
	}

	public string District
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return p9MgMeVvgN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			p9MgMeVvgN = value;
		}
	}

	public bool Initialized
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return do7g2bjWbJ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			do7g2bjWbJ = value;
		}
	}

	public bool DebugLog
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return je6gDQTDLF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			je6gDQTDLF = value;
		}
	}

	public IPostureAnalyserLogger Logger
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return q86gSY2EuN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			q86gSY2EuN = value;
		}
	}

	protected Gyroscope _gyroscope
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return VYXgsgf6lM;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			VYXgsgf6lM = value;
		}
	}

	public List<int> ErrorCodes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Interlocked.Exchange(ref error_codes_, new List<int>());
		}
	}

	public event EventHandler<MarkerEventArgs> MarkedDetected
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<MarkerEventArgs> eventHandler = u9Pgd4iyuw;
			EventHandler<MarkerEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MarkerEventArgs> value2 = (EventHandler<MarkerEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref u9Pgd4iyuw, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<MarkerEventArgs> eventHandler = u9Pgd4iyuw;
			EventHandler<MarkerEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MarkerEventArgs> value2 = (EventHandler<MarkerEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref u9Pgd4iyuw, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<MarkerEventArgs> MarkedMiessed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<MarkerEventArgs> eventHandler = IFVgTCFYV5;
			EventHandler<MarkerEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MarkerEventArgs> value2 = (EventHandler<MarkerEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref IFVgTCFYV5, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<MarkerEventArgs> eventHandler = IFVgTCFYV5;
			EventHandler<MarkerEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MarkerEventArgs> value2 = (EventHandler<MarkerEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref IFVgTCFYV5, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static PostureAnalyserBase()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		Frequency = 100;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected PostureAnalyserBase()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		error_codes_ = new List<int>();
		wlWg9DCole = new PostureAnalyserDistrictHelper();
		base._002Ector();
		_gyroscope = SencerManager.Manager.Devices.OfType<Gyroscope>().Where([MethodImpl(MethodImplOptions.NoInlining)] (Gyroscope x) =>
		{
			return x.Function == GyroscopeFunction.Z;
		}).FirstOrDefault();
		Posture = default(Posture);
		ArmPosture = default(Posture);
		Odometer = default(Posture);
		District = "0";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Config(IDictionary<string, string> parameters)
	{
		LogInformation("PostureAnalyserBase Config");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Refresh(DateTime dateTime, IAGVParameter agv)
	{
		ImageDataAndTimeStamp down;
		ImageDataAndTimeStamp up;
		int item = RefreshCore(ref mVNg5j1Pg5, dateTime, agv, out down, out up);
		if (!error_codes_.Contains(item))
		{
			error_codes_.Add(item);
		}
		OnPostureRefreshed();
		if (Logger != null)
		{
			Logger.Log(dateTime, mVNg5j1Pg5, Posture, Odometer, logImageData: true, 0.0, down, up);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnPostureRefreshed()
	{
		string district = wlWg9DCole.GetDistrict(this);
		UpdateDistrict(district);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void UpdateDistrict(string district)
	{
		if (!string.IsNullOrWhiteSpace(district) && District != district)
		{
			District = district;
		}
	}

	protected abstract int RefreshCore(ref int loop, DateTime dateTime, IAGVParameter agv, out ImageDataAndTimeStamp down, out ImageDataAndTimeStamp up);

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void TransactMarker(MarkerDetectedInformation information)
	{
		if (information.DownMarkerDetected)
		{
			if (iAOgOE2hj9 != information.DownMarkerId)
			{
				OnMarkerDetcted(down: true, information.DownMarkerId);
				iAOgOE2hj9 = information.DownMarkerId;
			}
		}
		else if (information.DownMarkerMissed)
		{
			OnMarkerMissed(down: true, information.DownMarkerId);
		}
		if (information.UpMarkerDetected)
		{
			if (lBmgfkl314 != information.UpMarkerId)
			{
				OnMarkerDetcted(down: false, information.UpMarkerId);
				lBmgfkl314 = information.UpMarkerId;
			}
		}
		else if (information.UpMarkerMissed)
		{
			OnMarkerMissed(down: false, information.UpMarkerId);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnMarkerDetcted(bool down, int markerId)
	{
		if (u9Pgd4iyuw != null)
		{
			u9Pgd4iyuw(this, new MarkerEventArgs(down, markerId));
		}
		LogInformation("Marker Detcted: ", markerId);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnMarkerMissed(bool down, int markerId)
	{
		if (IFVgTCFYV5 != null)
		{
			IFVgTCFYV5(this, new MarkerEventArgs(down, markerId));
		}
		LogInformation("Marker Miessed: ", markerId);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Reset()
	{
		mVNg5j1Pg5 = 0;
		LogInformation("PostureAnalyserBase Reset");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Stop()
	{
		LogInformation("PostureAnalyserBase Stoped");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected Posture GetPosture(robotPos pos)
	{
		return new Posture(pos.x / 1000.0, pos.y / 1000.0, pos.theta);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IPostureAnalyser Create(string name)
	{
		LogInformation("PostureAnalyserBase.Created", name);
		IDictionary<string, string> parameters = new Dictionary<string, string>();
		if (name.Contains("@"))
		{
			int num = name.IndexOf("@");
			parameters = GetParamterFromString(name.Substring(num + 1));
			name = name.Substring(0, num);
		}
		PostureAnalyserBase postureAnalyserBase = name.Substring(0, 4) switch
		{
			"Ver2" => new LyjPostureAnalyser(), 
			"Ver3" => new LyjPostureAnalyserTwinCAT(), 
			"Ver4" => new EmptyPostureAnalysery(), 
			"Ver5" => new BosthPostureAnalysery(), 
			_ => throw new ArgumentException("Invalid PostureAnalyser Version"), 
		};
		if (name.Contains("D"))
		{
			postureAnalyserBase.DebugLog = true;
		}
		if (name.Contains("L"))
		{
			postureAnalyserBase.Logger = new PostureAnalyserLogger
			{
				AllFrame = true
			};
		}
		if (name.Contains("l"))
		{
			postureAnalyserBase.Logger = new PostureAnalyserLogger();
		}
		if (name.Contains("K"))
		{
			PostureAnalyserLogger postureAnalyserLogger = new PostureAnalyserLogger();
			postureAnalyserLogger.Lt6gJXNe7Q(_0020: true);
			postureAnalyserBase.Logger = postureAnalyserLogger;
		}
		postureAnalyserBase.Config(parameters);
		return postureAnalyserBase;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void LogInformation(string information)
	{
		ILog logger = LogManager.GetLogger("Function");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(information);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void LogInformation(string information1, object information2)
	{
		ILog logger = LogManager.GetLogger("Function");
		if (logger.IsDebugEnabled)
		{
			logger.Debug(information1 + information2.ToString());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static IDictionary<string, string> GetParamterFromString(string value)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = value.Split(new char[1] { ';' });
		foreach (string text in array)
		{
			if (text.Contains("="))
			{
				string[] array2 = text.Split(new char[1] { '=' });
				dictionary.Add(array2[0], array2[1]);
			}
		}
		return dictionary;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected bool IsWorldOdometerValid(double[] world_odometer)
	{
		if (world_odometer.Count() < 3)
		{
			return false;
		}
		if (Math.Abs(world_odometer[2]) < 10000.0)
		{
			return true;
		}
		return false;
	}
}
