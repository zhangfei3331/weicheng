using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using FlyCapture2Managed;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class FlyCapture2Asyn : FlyCapture2Base
{
	[CompilerGenerated]
	private string Io73lciUVq;

	private bool Y2F3ExWalo;

	[XmlAttribute]
	public string ImageSettings
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Io73lciUVq;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Io73lciUVq = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FlyCapture2Asyn()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void StartCapture()
	{
		base.Camera.StartCapture(ImageEventCallback);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void SetVideoMode()
	{
		if (base.Camera.GetCameraInfo().modelName.EndsWith("CM3-U3-13Y3M"))
		{
			try
			{
				if (string.IsNullOrEmpty(ImageSettings))
				{
					ImageSettings = "Mode1@0,0";
				}
				string[] array = ImageSettings.Split(',', '@');
				Format7ImageSettings imageSettings = new Format7ImageSettings
				{
					mode = (Mode)Enum.Parse(typeof(Mode), array[0]),
					offsetX = uint.Parse(array[1]),
					offsetY = uint.Parse(array[2]),
					height = (uint)base.Height,
					width = (uint)base.Width,
					pixelFormat = PixelFormat.PixelFormatMono8
				};
				bool settingsAreValid = false;
				Format7PacketInfo format7PacketInfo = base.Camera.ValidateFormat7Settings(imageSettings, ref settingsAreValid);
				if (!settingsAreValid)
				{
					throw new Exception("Settings are not valid for " + ImageSettings);
				}
				base.Camera.SetFormat7Configuration(imageSettings, format7PacketInfo.recommendedBytesPerPacket);
				return;
			}
			catch (Exception innerException)
			{
				throw new ArgumentException("Camera VideoMode Set Failure", innerException);
			}
		}
		base.Camera.SetVideoModeAndFrameRate(VideoMode.VideoMode640x480Y8, FlyCapture2Managed.FrameRate.FrameRate30);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void ImageEventCallback(ManagedImage image)
	{
		if (!Y2F3ExWalo)
		{
			OnImageCapturedCore(image);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnImageCapturedCore(ManagedImage image)
	{
		OnImageCaptured(base.GetImageData, FlyCapture2Base.blO351OXVZ, image);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		Y2F3ExWalo = true;
		base.Close();
	}
}
