using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using Basler.Pylon;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class Basler : Image
{
	private bool UJU3PsM5fa;

	private PixelDataConverter fWV3QhEOPr;

	[CompilerGenerated]
	private Camera syn3Si0F5Y;

	[CompilerGenerated]
	private bool oKp3m8g6RR;

	[CompilerGenerated]
	private bool dGL3jiMxZ2;

	[CompilerGenerated]
	private string ihS3Z9vgU2;

	[CompilerGenerated]
	private int ByQ340i7LE;

	[CompilerGenerated]
	private int FpJ3TbRaOt;

	[CompilerGenerated]
	private int M133Vdvmj7;

	[CompilerGenerated]
	private int slm3DuPymQ;

	[CompilerGenerated]
	private string Mrh39tYhb7;

	[XmlIgnore]
	protected Camera Camera
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return syn3Si0F5Y;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			syn3Si0F5Y = value;
		}
	}

	[XmlIgnore]
	protected bool Initialized
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return oKp3m8g6RR;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			oKp3m8g6RR = value;
		}
	}

	[XmlAttribute]
	public bool EnableTrigger
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dGL3jiMxZ2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			dGL3jiMxZ2 = value;
		}
	}

	[XmlAttribute]
	public string SN
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ihS3Z9vgU2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ihS3Z9vgU2 = value;
		}
	}

	[XmlAttribute]
	public int FrameRate
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ByQ340i7LE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ByQ340i7LE = value;
		}
	}

	[XmlAttribute]
	public int AutoExposureTimeAbsUpperLimit
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return FpJ3TbRaOt;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			FpJ3TbRaOt = value;
		}
	}

	[XmlAttribute]
	public int AutoExposureTimeAbsLowerLimit
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return M133Vdvmj7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			M133Vdvmj7 = value;
		}
	}

	[XmlAttribute]
	public int AutoTargetValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return slm3DuPymQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			slm3DuPymQ = value;
		}
	}

	[XmlAttribute]
	public string GainAuto
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Mrh39tYhb7;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Mrh39tYhb7 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Basler()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		fWV3QhEOPr = new PixelDataConverter
		{
			OutputPixelFormat = PixelType.Mono8
		};
		base._002Ector();
		SensorBase.LogInformation("Basler Created");
		FrameRate = 0;
		AutoExposureTimeAbsLowerLimit = 10;
		AutoExposureTimeAbsUpperLimit = 500;
		AutoTargetValue = 50;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		SensorBase.LogInformation("Basler Config");
		base.Config();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		try
		{
			SensorBase.LogInformation("Basler Reset");
			Initialized = false;
			if (Camera != null)
			{
				Camera.Close();
				Camera.Dispose();
			}
			new Thread(QmR3Ju4guT).Start();
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void QmR3Ju4guT()
	{
		try
		{
			if (string.IsNullOrEmpty(SN))
			{
				Camera = new Camera();
			}
			else
			{
				Camera = new Camera(SN);
			}
			SensorBase.LogInformation("Basler Camera Created");
			Camera.CameraOpened += Configuration.AcquireContinuous;
			Camera.StreamGrabber.ImageGrabbed += lXq3yGSj5U;
			while (CameraFinder.GetDeviceAccessibilityInfo(Camera.CameraInfo) != DeviceAccessibilityInfo.Ok)
			{
				SensorBase.LogInformation("Basler Try Open");
				Thread.Sleep(100);
			}
			Camera.Open();
			SensorBase.LogInformation("Basler Opened");
			SetTrigger();
			wwb333PkwM();
			StartCapture();
			Initialized = true;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void StartCapture()
	{
		Camera.StreamGrabber.Start(GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void SetTrigger()
	{
		if (EnableTrigger)
		{
			Camera.Parameters[(EnumName)(IParameterListEnum)PLCamera.TriggerMode].ParseAndSetValue("On");
			Camera.Parameters[(EnumName)(IParameterListEnum)PLCamera.TriggerSource].ParseAndSetValue("Line1");
		}
		else
		{
			Camera.Parameters[(EnumName)(IParameterListEnum)PLCamera.TriggerMode].ParseAndSetValue("Off");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void wwb333PkwM()
	{
		if (Camera != null)
		{
			Camera.Parameters[(EnumName)(IParameterListEnum)PLCamera.PixelFormat].SetValue("Mono8");
			Camera.Parameters[(EnumName)(IParameterListEnum)PLCamera.TestImageSelector].SetValue("Off");
			Camera.Parameters[(EnumName)(IParameterListEnum)PLCamera.AcquisitionMode].SetValue(PLCamera.AcquisitionMode.Continuous);
			Camera.Parameters[PLCamera.OffsetX].SetValue(0L);
			Camera.Parameters[PLCamera.OffsetY].SetValue(0L);
			SensorBase.LogInformation("Basler offset set");
			Camera.Parameters[PLCamera.Width].ParseAndSetValue(base.Width.ToString());
			Camera.Parameters[PLCamera.Height].ParseAndSetValue(base.Height.ToString());
			SensorBase.LogInformation("Basler image size set");
			if (!string.IsNullOrEmpty(GainAuto))
			{
				Camera.Parameters[(EnumName)(IParameterListEnum)PLCamera.GainAuto].ParseAndSetValue(GainAuto.ToString());
			}
			if (FrameRate != 0)
			{
				Camera.Parameters[PLCamera.AcquisitionFrameRateEnable].ParseAndSetValue("true");
				Camera.Parameters[PLCamera.AcquisitionFrameRateAbs].ParseAndSetValue(((double)FrameRate + 0.1).ToString());
			}
			else
			{
				Camera.Parameters[PLCamera.AcquisitionFrameRateEnable].ParseAndSetValue("false");
			}
			Camera.Parameters[PLCamera.AutoExposureTimeAbsLowerLimit].ParseAndSetValue(AutoExposureTimeAbsLowerLimit.ToString());
			Camera.Parameters[PLCamera.AutoExposureTimeAbsUpperLimit].ParseAndSetValue(AutoExposureTimeAbsUpperLimit.ToString());
			Camera.Parameters[(EnumName)(IParameterListEnum)PLCamera.ExposureAuto].ParseAndSetValue("Continuous");
			Camera.Parameters[PLCamera.AutoTargetValue].ParseAndSetValue(AutoTargetValue.ToString());
			Initialized = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void lXq3yGSj5U(object P_0, ImageGrabbedEventArgs P_1)
	{
		if (UJU3PsM5fa)
		{
			return;
		}
		try
		{
			IGrabResult grabResult = P_1.GrabResult;
			if (grabResult.IsValid)
			{
				OnImageCapturedCore(grabResult);
			}
		}
		catch
		{
		}
		finally
		{
			P_1.DisposeGrabResultIfClone();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnImageCapturedCore(IGrabResult image)
	{
		SensorBase.LogInformation("Basler ImageCaptured");
		OnImageCaptured(ubo3Uq2Gp4, iRf3ckNLEa, image);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private byte[] ubo3Uq2Gp4(object P_0)
	{
		byte[] array = new byte[base.Width * base.Height];
		fWV3QhEOPr.Convert(array, P_0 as IGrabResult);
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private long iRf3ckNLEa(object P_0)
	{
		return (P_0 as IGrabResult).Timestamp / 12500;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		UJU3PsM5fa = true;
		if (Camera != null)
		{
			Camera.Close();
			Camera.Dispose();
		}
		base.Close();
	}
}
