using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using FlyCapture2Managed;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public abstract class FlyCapture2Base : Image
{
	[CompilerGenerated]
	private ManagedCamera ATk3Ba829V;

	[CompilerGenerated]
	private bool N0c3eAHq3a;

	[CompilerGenerated]
	private bool k8f3xRF2ge;

	[CompilerGenerated]
	private uint zDK3GFvmA4;

	[CompilerGenerated]
	private float ENr3zS6UHC;

	[CompilerGenerated]
	private float GTUyNdVCB2;

	[CompilerGenerated]
	private float KMfyJDnCJC;

	[CompilerGenerated]
	private float xQby3DoGSN;

	[CompilerGenerated]
	private int F41yydIgcf;

	[XmlIgnore]
	protected ManagedCamera Camera
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ATk3Ba829V;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			ATk3Ba829V = value;
		}
	}

	[XmlIgnore]
	protected bool Initialized
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return N0c3eAHq3a;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			N0c3eAHq3a = value;
		}
	}

	[XmlAttribute]
	public bool EnableTrigger
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return k8f3xRF2ge;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			k8f3xRF2ge = value;
		}
	}

	[XmlAttribute]
	public uint SN
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return zDK3GFvmA4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			zDK3GFvmA4 = value;
		}
	}

	[XmlAttribute]
	public float Shutter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ENr3zS6UHC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ENr3zS6UHC = value;
		}
	}

	[XmlAttribute]
	public float AutoExposure
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GTUyNdVCB2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GTUyNdVCB2 = value;
		}
	}

	[XmlAttribute]
	public float Gain
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KMfyJDnCJC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			KMfyJDnCJC = value;
		}
	}

	[XmlAttribute]
	public float Gamma
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return xQby3DoGSN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			xQby3DoGSN = value;
		}
	}

	[XmlAttribute]
	public int FrameRate
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return F41yydIgcf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			F41yydIgcf = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FlyCapture2Base()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		Shutter = float.NaN;
		AutoExposure = float.NaN;
		Gain = float.NaN;
		Gamma = float.NaN;
		FrameRate = 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		try
		{
			Initialized = false;
			if (Camera != null)
			{
				Camera.Dispose();
			}
			using ManagedBusManager managedBusManager = new ManagedBusManager();
			if (managedBusManager.GetNumOfCameras() == 0)
			{
				Camera = null;
				return;
			}
			ManagedPGRGuid mgdPGRGuid = RWI3s9dRL2(managedBusManager);
			Camera = new ManagedCamera();
			Camera.Connect(mgdPGRGuid);
			tGl3iI1xFh();
			Qhc3osf6Vg();
			SetTrigger();
			SetVideoMode();
			StartCapture();
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Qhc3osf6Vg()
	{
		StrobeControl strobe = Camera.GetStrobe(1u);
		strobe.onOff = true;
		strobe.delay = 5f;
		strobe.duration = 4f;
		strobe.polarity = 0u;
		Camera.SetStrobe(strobe);
	}

	protected abstract void StartCapture();

	protected abstract void SetVideoMode();

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetTrigger()
	{
		TriggerMode triggerMode = Camera.GetTriggerMode();
		if (EnableTrigger)
		{
			triggerMode.onOff = true;
			triggerMode.mode = 0u;
			triggerMode.parameter = 0u;
			triggerMode.source = 0u;
		}
		else
		{
			triggerMode.onOff = false;
		}
		Camera.SetTriggerMode(triggerMode);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ManagedPGRGuid RWI3s9dRL2(ManagedBusManager P_0)
	{
		if (SN == 0)
		{
			return P_0.GetCameraFromIndex(0u);
		}
		return P_0.GetCameraFromSerialNumber(SN);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void tGl3iI1xFh()
	{
		if (Camera != null)
		{
			if (!float.IsNaN(Shutter))
			{
				CameraProperty property = Camera.GetProperty(PropertyType.Shutter);
				property.autoManualMode = false;
				property.onePush = false;
				property.absControl = true;
				property.absValue = Shutter;
				Camera.SetProperty(property);
			}
			if (!float.IsNaN(AutoExposure))
			{
				CameraProperty property2 = Camera.GetProperty(PropertyType.AutoExposure);
				property2.autoManualMode = false;
				property2.onePush = false;
				property2.absControl = true;
				property2.absValue = AutoExposure;
				Camera.SetProperty(property2);
			}
			if (!float.IsNaN(Gain))
			{
				CameraProperty property3 = Camera.GetProperty(PropertyType.Gain);
				property3.autoManualMode = false;
				property3.onePush = false;
				property3.absControl = true;
				property3.absValue = Gain;
				Camera.SetProperty(property3);
			}
			if (!float.IsNaN(Gamma))
			{
				CameraProperty property4 = Camera.GetProperty(PropertyType.Gamma);
				property4.autoManualMode = false;
				property4.onOff = true;
				property4.onePush = false;
				property4.absControl = true;
				property4.absValue = Gamma;
				Camera.SetProperty(property4);
			}
			if (FrameRate > 0)
			{
				CameraProperty property5 = Camera.GetProperty(PropertyType.FrameRate);
				property5.autoManualMode = false;
				property5.onOff = true;
				property5.absControl = true;
				property5.absValue = FrameRate;
				Camera.SetProperty(property5);
			}
			Initialized = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static long blO351OXVZ(object P_0)
	{
		return (P_0 as ManagedImage).timeStamp.seconds % 86400 * 10000 + (long)(P_0 as ManagedImage).timeStamp.microSeconds / 100L;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		if (Camera != null)
		{
			Camera.Disconnect();
		}
		base.Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected unsafe byte[] GetImageData(object image)
	{
		byte[] array = new byte[base.Width * base.Height];
		Marshal.Copy(new IntPtr((image as ManagedImage).data), array, 0, array.Length);
		return array;
	}
}
