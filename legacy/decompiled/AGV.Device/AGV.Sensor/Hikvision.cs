using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Device.Sensor;
using MvCamCtrl.NET;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class Hikvision : Image
{
	private class Hikvision_CameraOperator_nested
	{
		private MyCamera kd9ZzthFRJ;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Hikvision_CameraOperator_nested()
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
			kd9ZzthFRJ = new MyCamera();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public static int o2XZRmkWfQ(uint P_0, ref MyCamera.MV_CC_DEVICE_INFO_LIST P_1)
		{
			return MyCamera.MV_CC_EnumDevices_NET(P_0, ref P_1);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int w3HZKOTbu7(ref MyCamera.MV_CC_DEVICE_INFO P_0)
		{
			if (kd9ZzthFRJ == null)
			{
				kd9ZzthFRJ = new MyCamera();
				if (kd9ZzthFRJ == null)
				{
					return -1;
				}
			}
			if (kd9ZzthFRJ.MV_CC_CreateDevice_NET(ref P_0) != 0)
			{
				return -1;
			}
			if (kd9ZzthFRJ.MV_CC_OpenDevice_NET() != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int VwpZbym8it()
		{
			if (kd9ZzthFRJ.MV_CC_CloseDevice_NET() != 0)
			{
				return -1;
			}
			if (kd9ZzthFRJ.MV_CC_DestroyDevice_NET() != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int e7ZZvv0c08()
		{
			if (kd9ZzthFRJ.MV_CC_StartGrabbing_NET() != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int IfYZWeAwHW()
		{
			if (kd9ZzthFRJ.MV_CC_StopGrabbing_NET() != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int tZKZ03TbUD(MyCamera.cbOutputdelegate P_0, IntPtr P_1)
		{
			if (kd9ZzthFRJ.MV_CC_RegisterImageCallBack_NET(P_0, P_1) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int tWsZC8WjLg(MyCamera.cbOutputExdelegate P_0, IntPtr P_1)
		{
			if (kd9ZzthFRJ.MV_CC_RegisterImageCallBackEx_NET(P_0, P_1) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int YCgZtHqniP(MyCamera.cbExceptiondelegate P_0, IntPtr P_1)
		{
			if (kd9ZzthFRJ.MV_CC_RegisterExceptionCallBack_NET(P_0, P_1) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int VLvZ6QOfSn(IntPtr P_0, ref uint P_1, uint P_2, ref MyCamera.MV_FRAME_OUT_INFO P_3)
		{
			P_1 = 0u;
			int result = kd9ZzthFRJ.MV_CC_GetOneFrame_NET(P_0, P_2, ref P_3);
			P_1 = P_3.nFrameLen;
			return result;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int TGAZOFJI5U(IntPtr P_0, ref uint P_1, uint P_2, ref MyCamera.MV_FRAME_OUT_INFO_EX P_3, int P_4)
		{
			P_1 = 0u;
			int result = kd9ZzthFRJ.MV_CC_GetOneFrameTimeout_NET(P_0, P_2, ref P_3, P_4);
			P_1 = P_3.nFrameLen;
			return result;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int NdRZYwZy14(IntPtr P_0)
		{
			if (kd9ZzthFRJ.MV_CC_Display_NET(P_0) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int vm3ZIAK3p0(string P_0, ref uint P_1)
		{
			MyCamera.MVCC_INTVALUE pstValue = default(MyCamera.MVCC_INTVALUE);
			if (kd9ZzthFRJ.MV_CC_GetIntValue_NET(P_0, ref pstValue) != 0)
			{
				return -1;
			}
			P_1 = pstValue.nCurValue;
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int E5XZlCxVKe(string P_0, uint P_1)
		{
			if (kd9ZzthFRJ.MV_CC_SetIntValue_NET(P_0, P_1) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int UDKZEKs8eQ(string P_0, ref float P_1)
		{
			MyCamera.MVCC_FLOATVALUE pstValue = default(MyCamera.MVCC_FLOATVALUE);
			if (kd9ZzthFRJ.MV_CC_GetFloatValue_NET(P_0, ref pstValue) != 0)
			{
				return -1;
			}
			P_1 = pstValue.fCurValue;
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int eSMZoVpiRH(string P_0, float P_1)
		{
			if (kd9ZzthFRJ.MV_CC_SetFloatValue_NET(P_0, P_1) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int goIZsx6cgZ(string P_0, ref uint P_1)
		{
			MyCamera.MVCC_ENUMVALUE pstValue = default(MyCamera.MVCC_ENUMVALUE);
			if (kd9ZzthFRJ.MV_CC_GetEnumValue_NET(P_0, ref pstValue) != 0)
			{
				return -1;
			}
			P_1 = pstValue.nCurValue;
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int CxZZirQPdW(string P_0, uint P_1)
		{
			if (kd9ZzthFRJ.MV_CC_SetEnumValue_NET(P_0, P_1) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int FurZ5Fmtxa(string P_0, ref bool P_1)
		{
			if (kd9ZzthFRJ.MV_CC_GetBoolValue_NET(P_0, ref P_1) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int zlQZLVGue1(string P_0, bool P_1)
		{
			if (kd9ZzthFRJ.MV_CC_SetBoolValue_NET(P_0, P_1) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int MXTZByooaB(string P_0, ref string P_1)
		{
			MyCamera.MVCC_STRINGVALUE pstValue = default(MyCamera.MVCC_STRINGVALUE);
			if (kd9ZzthFRJ.MV_CC_GetStringValue_NET(P_0, ref pstValue) != 0)
			{
				return -1;
			}
			P_1 = pstValue.chCurValue;
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int D4OZeC24b9(string P_0, string P_1)
		{
			if (kd9ZzthFRJ.MV_CC_SetStringValue_NET(P_0, P_1) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int Bt9ZxySXAJ(string P_0)
		{
			if (kd9ZzthFRJ.MV_CC_SetCommandValue_NET(P_0) != 0)
			{
				return -1;
			}
			return 0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public int ArxZGpspe0(ref MyCamera.MV_SAVE_IMAGE_PARAM_EX P_0)
		{
			return kd9ZzthFRJ.MV_CC_SaveImageEx_NET(ref P_0);
		}
	}

	public class HivImage
	{
		[CompilerGenerated]
		private IntPtr vOe4Nb9f4O;

		[CompilerGenerated]
		private MyCamera.MV_FRAME_OUT_INFO OcF4JU4JqX;

		public IntPtr pData
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return vOe4Nb9f4O;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				vOe4Nb9f4O = value;
			}
		}

		public MyCamera.MV_FRAME_OUT_INFO pFrameInfo
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return OcF4JU4JqX;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				OcF4JU4JqX = value;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public HivImage()
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
		}
	}

	public class HivImageEx
	{
		[CompilerGenerated]
		private IntPtr Aap43ZEbrv;

		[CompilerGenerated]
		private MyCamera.MV_FRAME_OUT_INFO_EX JNx4yZxDUU;

		public IntPtr pData
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return Aap43ZEbrv;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				Aap43ZEbrv = value;
			}
		}

		public MyCamera.MV_FRAME_OUT_INFO_EX pFrameInfo
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return JNx4yZxDUU;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				JNx4yZxDUU = value;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public HivImageEx()
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
		}
	}

	private bool PLLJDyQy2b;

	[CompilerGenerated]
	private bool GgdJ9EGAbQ;

	[CompilerGenerated]
	private bool AtJJ22TysU;

	[CompilerGenerated]
	private double df1JFemGs3;

	[CompilerGenerated]
	private int RAXJ8G6X86;

	[CompilerGenerated]
	private string YnAJpAyTmb;

	[CompilerGenerated]
	private bool BfcJMb7suT;

	[CompilerGenerated]
	private bool NLXJ7cAYt1;

	[CompilerGenerated]
	private float DeuJXq1OM9;

	[CompilerGenerated]
	private int DcuJkD3UDQ;

	[CompilerGenerated]
	private int bmPJHeWpaL;

	[CompilerGenerated]
	private int TUdJggXiUt;

	[CompilerGenerated]
	private float oRmJaONGDA;

	[CompilerGenerated]
	private float jWZJwdlsVS;

	[CompilerGenerated]
	private bool d0iJ1gpL1P;

	[CompilerGenerated]
	private float wg2Jht8GAA;

	[CompilerGenerated]
	private int sePJAIVpUe;

	[CompilerGenerated]
	private int pTSJnuihAx;

	[CompilerGenerated]
	private int XbZJurPBxD;

	private Hikvision_CameraOperator_nested B8wJdItfsr;

	private MyCamera.MV_CC_DEVICE_INFO_LIST cIcJftUMbJ;

	private MyCamera.cbOutputdelegate YIgJrSetKm;

	private MyCamera.cbOutputExdelegate AeyJRhDnrF;

	private MyCamera.cbExceptiondelegate kEkJKhE4Ae;

	private int sk5JbEGaZY;

	private double pbZJvp9P79;

	private List<double> o9LJWJAMBX;

	private double cgTJ0Q8SMU;

	private int A5CJCGk1sL;

	[XmlIgnore]
	protected bool Initialized
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return GgdJ9EGAbQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			GgdJ9EGAbQ = value;
		}
	}

	[XmlAttribute]
	public bool EnableEx
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return AtJJ22TysU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			AtJJ22TysU = value;
		}
	}

	[XmlAttribute]
	public double TimerFrequency
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return df1JFemGs3;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			df1JFemGs3 = value;
		}
	}

	[XmlAttribute]
	public int AutoExpoFrequency
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return RAXJ8G6X86;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			RAXJ8G6X86 = value;
		}
	}

	[XmlAttribute]
	public string SN
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return YnAJpAyTmb;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			YnAJpAyTmb = value;
		}
	}

	[XmlAttribute]
	public bool DeviceTimeStamp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return BfcJMb7suT;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			BfcJMb7suT = value;
		}
	}

	[XmlAttribute]
	public bool AutoExposure
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return NLXJ7cAYt1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			NLXJ7cAYt1 = value;
		}
	}

	[XmlAttribute]
	public float AutoExposureK
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DeuJXq1OM9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DeuJXq1OM9 = value;
		}
	}

	[XmlAttribute]
	public int AutoExposureTimeAbsUpperLimit
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return DcuJkD3UDQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			DcuJkD3UDQ = value;
		}
	}

	[XmlAttribute]
	public int AutoExposureTimeAbsLowerLimit
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bmPJHeWpaL;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			bmPJHeWpaL = value;
		}
	}

	[XmlAttribute]
	public int AutoExposureTargetValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TUdJggXiUt;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TUdJggXiUt = value;
		}
	}

	[XmlAttribute]
	public float Shutter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return oRmJaONGDA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			oRmJaONGDA = value;
		}
	}

	[XmlAttribute]
	public float FrameRate
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return jWZJwdlsVS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			jWZJwdlsVS = value;
		}
	}

	[XmlAttribute]
	public bool GainAuto
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return d0iJ1gpL1P;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			d0iJ1gpL1P = value;
		}
	}

	[XmlAttribute]
	public float Gain
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return wg2Jht8GAA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			wg2Jht8GAA = value;
		}
	}

	[XmlAttribute]
	public int Offset_X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return sePJAIVpUe;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			sePJAIVpUe = value;
		}
	}

	[XmlAttribute]
	public int Offset_Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return pTSJnuihAx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			pTSJnuihAx = value;
		}
	}

	[XmlAttribute]
	public int FilterCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return XbZJurPBxD;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			XbZJurPBxD = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Hikvision()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		B8wJdItfsr = new Hikvision_CameraOperator_nested();
		o9LJWJAMBX = new List<double>();
		cgTJ0Q8SMU = 1.1;
		base._002Ector();
		SensorBase.LogInformation("Hikvision Created");
		FrameRate = 0f;
		DeviceTimeStamp = true;
		AutoExposureTimeAbsLowerLimit = 100;
		AutoExposureTimeAbsUpperLimit = 5000;
		AutoExposureTargetValue = 50;
		Gain = 10f;
		Shutter = 5000f;
		AutoExposureK = 1f;
		GainAuto = false;
		AutoExposure = true;
		SN = null;
		Offset_X = 0;
		Offset_Y = 0;
		EnableEx = false;
		TimerFrequency = 14850.84837;
		AutoExpoFrequency = 1;
		sk5JbEGaZY = 0;
		FilterCount = 5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		SensorBase.LogInformation("Hikvision Config");
		base.Config();
		Reset();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		try
		{
			Initialized = false;
			PLLJDyQy2b = false;
			SensorBase.LogInformation("Hikvision Reset");
			B8wJdItfsr.IfYZWeAwHW();
			B8wJdItfsr.VwpZbym8it();
			new Thread(nB3JS60joX).Start();
		}
		catch (Exception ex)
		{
			SensorBase.LogInformation("Hikvision Reset Error " + ex.Message);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool BBxJQodsQH()
	{
		SensorBase.LogInformation("Hikvision Try Open");
		if (Hikvision_CameraOperator_nested.o2XZRmkWfQ(5u, ref cIcJftUMbJ) != 0)
		{
			SensorBase.LogInformation("Hikvision Failed to find devices");
			return false;
		}
		if (cIcJftUMbJ.nDeviceNum == 0)
		{
			SensorBase.LogInformation("No Hikvision camera found");
			return false;
		}
		int num = 0;
		bool flag = false;
		if (string.IsNullOrEmpty(SN) && cIcJftUMbJ.nDeviceNum == 1)
		{
			flag = true;
		}
		else
		{
			for (int i = 0; i < cIcJftUMbJ.nDeviceNum; i++)
			{
				GCHandle gCHandle = GCHandle.Alloc(((MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(cIcJftUMbJ.pDeviceInfo[i], typeof(MyCamera.MV_CC_DEVICE_INFO))).SpecialInfo.stGigEInfo, GCHandleType.Pinned);
				MyCamera.MV_GIGE_DEVICE_INFO mV_GIGE_DEVICE_INFO = (MyCamera.MV_GIGE_DEVICE_INFO)Marshal.PtrToStructure(gCHandle.AddrOfPinnedObject(), typeof(MyCamera.MV_GIGE_DEVICE_INFO));
				gCHandle.Free();
				if (SN.Equals(mV_GIGE_DEVICE_INFO.chSerialNumber))
				{
					flag = true;
					num = i;
					break;
				}
			}
		}
		if (!flag)
		{
			SensorBase.LogInformation("Can not find hikvision camera " + SN);
			return false;
		}
		MyCamera.MV_CC_DEVICE_INFO mV_CC_DEVICE_INFO = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(cIcJftUMbJ.pDeviceInfo[num], typeof(MyCamera.MV_CC_DEVICE_INFO));
		if (B8wJdItfsr.w3HZKOTbu7(ref mV_CC_DEVICE_INFO) != 0)
		{
			SensorBase.LogInformation("Can not open camera " + SN);
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void nB3JS60joX()
	{
		try
		{
			while (!BBxJQodsQH() && !PLLJDyQy2b)
			{
				Thread.Sleep(100);
			}
			if (PLLJDyQy2b)
			{
				SensorBase.LogInformation("terminate camera config " + base.Function);
				return;
			}
			SensorBase.LogInformation("Hkvision Opened");
			if (EnableEx)
			{
				AeyJRhDnrF = PWIJTJvrY9;
				B8wJdItfsr.tWsZC8WjLg(AeyJRhDnrF, IntPtr.Zero);
			}
			else
			{
				YIgJrSetKm = lSQJZLR6r4;
				B8wJdItfsr.tZKZ03TbUD(YIgJrSetKm, IntPtr.Zero);
			}
			kEkJKhE4Ae = Pg4JVywd3K;
			B8wJdItfsr.YCgZtHqniP(kEkJKhE4Ae, IntPtr.Zero);
			jxeJmniDUO();
			StartCapture();
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void StartCapture()
	{
		B8wJdItfsr.e7ZZvv0c08();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void jxeJmniDUO()
	{
		B8wJdItfsr.CxZZirQPdW("TriggerMode", 1u);
		B8wJdItfsr.CxZZirQPdW("TriggerSource", 1u);
		if (AutoExposure)
		{
			GainAuto = false;
			if (AutoExposureTargetValue < 10)
			{
				AutoExposureTargetValue = 10;
			}
			else if (AutoExposureTargetValue > 200)
			{
				AutoExposureTargetValue = 200;
			}
			if (Shutter > (float)AutoExposureTimeAbsUpperLimit)
			{
				Shutter = AutoExposureTimeAbsUpperLimit;
			}
			else if (Shutter < (float)AutoExposureTimeAbsLowerLimit)
			{
				Shutter = AutoExposureTimeAbsUpperLimit;
			}
		}
		B8wJdItfsr.eSMZoVpiRH("ExposureTime", Shutter);
		pbZJvp9P79 = Shutter;
		B8wJdItfsr.CxZZirQPdW("PixelFormat", 17301505u);
		B8wJdItfsr.CxZZirQPdW("TestPattern", 0u);
		B8wJdItfsr.CxZZirQPdW("AcquisitionMode", 2u);
		B8wJdItfsr.E5XZlCxVKe("OffsetX", (uint)Offset_X);
		B8wJdItfsr.E5XZlCxVKe("OffsetY", (uint)Offset_Y);
		B8wJdItfsr.E5XZlCxVKe("Width", (uint)base.Width);
		B8wJdItfsr.E5XZlCxVKe("Height", (uint)base.Height);
		if (!GainAuto)
		{
			B8wJdItfsr.CxZZirQPdW("GainAuto", 0u);
			B8wJdItfsr.eSMZoVpiRH("Gain", Gain);
		}
		else
		{
			B8wJdItfsr.CxZZirQPdW("GainAuto", 2u);
		}
		if (FrameRate != 0f)
		{
			B8wJdItfsr.zlQZLVGue1("AcquisitionFrameRateEnable", _0020: true);
			B8wJdItfsr.eSMZoVpiRH("AcquisitionFrameRate", FrameRate);
		}
		else
		{
			B8wJdItfsr.zlQZLVGue1("AcquisitionFrameRateEnable", _0020: false);
		}
		Initialized = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		SensorBase.LogInformation("Close camera" + base.Function);
		PLLJDyQy2b = true;
		B8wJdItfsr.IfYZWeAwHW();
		SensorBase.LogInformation("Stopped camera" + base.Function);
		Thread.Sleep(200);
		B8wJdItfsr.VwpZbym8it();
		base.Close();
		SensorBase.LogInformation("Closed camera" + base.Function);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void AutoExposureImpl(byte[] data)
	{
		double num = AutoExpo.JWdRdBRnU(data, base.Width, base.Height);
		if (num == -1.0)
		{
			SensorBase.LogInformation("Can not calculate average");
			return;
		}
		SensorBase.LogInformation("image average:" + num);
		if (num < 10.0)
		{
			num = 10.0;
		}
		double num2 = (double)AutoExposureTargetValue / num;
		double num3;
		if (num2 > 1.0 / cgTJ0Q8SMU && num2 < cgTJ0Q8SMU)
		{
			num3 = pbZJvp9P79;
			pbZJvp9P79 = Shutter;
		}
		else
		{
			num3 = pbZJvp9P79 * (((double)AutoExposureTargetValue / num - 1.0) * (double)AutoExposureK + 1.0);
			pbZJvp9P79 = Shutter;
		}
		if (num3 > (double)AutoExposureTimeAbsUpperLimit)
		{
			num3 = AutoExposureTimeAbsUpperLimit;
		}
		if (num3 < (double)AutoExposureTimeAbsLowerLimit)
		{
			num3 = AutoExposureTimeAbsLowerLimit;
		}
		o9LJWJAMBX.Add(Math.Log(num3));
		if (o9LJWJAMBX.Count > FilterCount)
		{
			o9LJWJAMBX.RemoveAt(0);
		}
		Shutter = (float)Math.Exp(o9LJWJAMBX.Average());
		if (AutoExpoFrequency > 1)
		{
			pbZJvp9P79 = Shutter;
		}
		B8wJdItfsr.eSMZoVpiRH("ExposureTime", Shutter);
		SensorBase.LogInformation("Set ExposureTime:" + Shutter);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnImageCapturedCore(HivImage image)
	{
		SensorBase.LogInformation("hkvision ImageCaptured, frame id:" + sk5JbEGaZY);
		OnImageCaptured(GetImageData, M0OJjNgN8N, image);
		sk5JbEGaZY++;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private long M0OJjNgN8N(object P_0)
	{
		if (DeviceTimeStamp)
		{
			long num = (P_0 as HivImage).pFrameInfo.nDevTimeStampHigh;
			long num2 = (P_0 as HivImage).pFrameInfo.nDevTimeStampLow;
			long result = (long)((double)((num << 32) + num2) / TimerFrequency);
			SensorBase.LogInformation("device time stamp:" + result);
			return result;
		}
		long result2 = (P_0 as HivImage).pFrameInfo.nHostTimeStamp * 10;
		SensorBase.LogInformation("Retrieve an image. Host time stamp:" + result2);
		return result2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected byte[] GetImageData(object image)
	{
		A5CJCGk1sL++;
		HivImage hivImage = image as HivImage;
		byte[] array = new byte[base.Width * base.Height];
		Marshal.Copy(hivImage.pData, array, 0, (int)hivImage.pFrameInfo.nFrameLen);
		if (AutoExposure && A5CJCGk1sL % AutoExpoFrequency == 0)
		{
			AutoExposureImpl(array);
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void lSQJZLR6r4(IntPtr P_0, ref MyCamera.MV_FRAME_OUT_INFO P_1, IntPtr P_2)
	{
		if (PLLJDyQy2b)
		{
			return;
		}
		try
		{
			HivImage hivImage = new HivImage();
			hivImage.pData = P_0;
			hivImage.pFrameInfo = P_1;
			OnImageCapturedCore(hivImage);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void OnImageCapturedCoreEx(HivImageEx image)
	{
		SensorBase.LogInformation("hkvision ImageCaptured");
		OnImageCaptured(GetImageDataEx, XUNJ4MK4ME, image);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private long XUNJ4MK4ME(object P_0)
	{
		if (DeviceTimeStamp)
		{
			HivImageEx obj = P_0 as HivImageEx;
			long num = obj.pFrameInfo.nDevTimeStampHigh;
			long num2 = obj.pFrameInfo.nDevTimeStampLow;
			long num3 = num2 & 0x3FFF;
			long num4 = (num2 >> 14) & 0x1FFF;
			long num5 = num2 >> 27;
			long result = ((num << 32) + num2) / 12500;
			SensorBase.LogInformation("Retrieve an image. cycle_offset:" + num3 + " cycle_count:" + num4 + " second_count:" + num5 + " stamp:" + result + "low:" + Convert.ToString(num2, 2) + "high:" + Convert.ToString(num, 2));
			return result;
		}
		long result2 = (P_0 as HivImage).pFrameInfo.nHostTimeStamp * 10;
		SensorBase.LogInformation("Retrieve an image. Host time stamp:" + result2);
		return result2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected byte[] GetImageDataEx(object image)
	{
		HivImageEx hivImageEx = image as HivImageEx;
		byte[] array = new byte[base.Width * base.Height];
		Marshal.Copy(hivImageEx.pData, array, 0, (int)hivImageEx.pFrameInfo.nFrameLen);
		if (AutoExposure)
		{
			AutoExposureImpl(array);
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PWIJTJvrY9(IntPtr P_0, ref MyCamera.MV_FRAME_OUT_INFO_EX P_1, IntPtr P_2)
	{
		if (PLLJDyQy2b)
		{
			return;
		}
		try
		{
			HivImageEx hivImageEx = new HivImageEx();
			hivImageEx.pData = P_0;
			hivImageEx.pFrameInfo = P_1;
			OnImageCapturedCoreEx(hivImageEx);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Pg4JVywd3K(uint P_0, IntPtr P_1)
	{
		if (!PLLJDyQy2b)
		{
			SensorBase.LogInformation("Hikvision exception: " + P_0);
			if (P_0 == 32769)
			{
				Reset();
			}
		}
	}
}
