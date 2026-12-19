using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using AGV.PostureAnalyser;
using AGV.Sensor;
using log4net;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.PostureAnalyser;

internal class ImageDataProvider
{
	private class ImageDataProvider_nested
	{
		[CompilerGenerated]
		private byte[] HyrXzSfyBy;

		[CompilerGenerated]
		private long fG2NkR6OGG;

		[CompilerGenerated]
		private long A7DNrpdIHO;

		[CompilerGenerated]
		private long wo9N6bmEvH;

		private static long EWUNBGBtac;

		private static long XovNgRRXPO;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public byte[] jNDXF3OkMq()
		{
			return HyrXzSfyBy;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public void hEBXHrgaex(byte[] P_0)
		{
			HyrXzSfyBy = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public long FmaXeQFcdy()
		{
			return fG2NkR6OGG;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public void MjQXpNW4m0(long P_0)
		{
			fG2NkR6OGG = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public long wkSXa0BAbR()
		{
			return A7DNrpdIHO;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void ausXW1qhoe(long P_0)
		{
			A7DNrpdIHO = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public long UjkX84nAlJ()
		{
			return wo9N6bmEvH;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void etAXQUG0Ut(long P_0)
		{
			wo9N6bmEvH = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public ImageDataProvider_nested(ImageCapturedEventArgs P_0, ImageDataProvider P_1)
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
			hEBXHrgaex(P_0.Data);
			EWUNBGBtac = XovNgRRXPO;
			XovNgRRXPO = P_0.TimeStamp;
			etAXQUG0Ut(XovNgRRXPO - EWUNBGBtac);
			MjQXpNW4m0(P_0.TimeStamp);
			if (P_1.wtmBqLY0dR == 0L)
			{
				P_1.wtmBqLY0dR = FmaXeQFcdy();
			}
			ausXW1qhoe((FmaXeQFcdy() - P_1.wtmBqLY0dR + 50) / 10 / (1000 / PostureAnalyserBase.Frequency));
			if (P_1.IufBYidVhD.IsDebugEnabled)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Correction,Image:Index=");
				stringBuilder.Append(wkSXa0BAbR().ToString());
				stringBuilder.Append(",TimeStamp=");
				stringBuilder.Append(FmaXeQFcdy().ToString());
				P_1.IufBYidVhD.Debug(stringBuilder);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public CameraFunctionType function;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass23_0()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003C_002Ector_003Eb__0(ImageIndex item)
		{
			return item.Function == function;
		}
	}

	private ConcurrentQueue<ImageDataProvider_nested> q33BhAMqjI;

	private ILog IufBYidVhD;

	private int pkEBZrX5vT;

	private ImageIndex shOBADoie5;

	private long wtmBqLY0dR;

	private int UwBBMycbUG;

	private int TLhB2UNYCT;

	private long HmIBd3eMwl;

	[CompilerGenerated]
	private bool aOWBTYKJGt;

	private int cQQBDsYNE8;

	[CompilerGenerated]
	private int xlMBSRZvjS;

	private bool Nn2B5pb54Z;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool PIxBXFa8h9()
	{
		return aOWBTYKJGt;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void oAtBNxGIIu(bool P_0)
	{
		aOWBTYKJGt = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public int pVmBla4Vpg()
	{
		return cQQBDsYNE8;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public void gqcBGSOU3r(int P_0)
	{
		cQQBDsYNE8 = P_0;
		pkEBZrX5vT = SencerManager.Manager.Frequency / P_0 - 1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void qisBKNZjk4(int P_0)
	{
		xlMBSRZvjS = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public int JE3BPKDhqc()
	{
		return xlMBSRZvjS;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageDataProvider(Image P_0)
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		q33BhAMqjI = new ConcurrentQueue<ImageDataProvider_nested>();
		IufBYidVhD = LogManager.GetLogger("Function");
		base._002Ector();
		UwBBMycbUG = 200;
		qisBKNZjk4(6000);
		if (P_0 == null)
		{
			return;
		}
		_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass23_0();
		P_0.ImageCaptured += ei164dtEow;
		CS_0024_003C_003E8__locals2.function = P_0.Function;
		shOBADoie5 = SencerManager.Manager.Devices.OfType<ImageIndex>().First([MethodImpl(MethodImplOptions.NoInlining)] (ImageIndex item) =>
		{
			return item.Function == CS_0024_003C_003E8__locals2.function;
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ei164dtEow(object P_0, ImageCapturedEventArgs P_1)
	{
		ImageDataProvider_nested imageDataProvider_nested = new ImageDataProvider_nested(P_1, this);
		if (imageDataProvider_nested.wkSXa0BAbR() == 0L && imageDataProvider_nested.UjkX84nAlJ() < 20 * (1000 / PostureAnalyserBase.Frequency) * 10)
		{
			IufBYidVhD.Debug("Correction,Image Data Error");
			wtmBqLY0dR = 0L;
			return;
		}
		q33BhAMqjI.Enqueue(imageDataProvider_nested);
		if (q33BhAMqjI.Count != 3 || q33BhAMqjI.First().wkSXa0BAbR() != 0L)
		{
			return;
		}
		foreach (ImageDataProvider_nested item in q33BhAMqjI.Skip(1))
		{
			if (Math.Abs(item.UjkX84nAlJ() - (pkEBZrX5vT + 1) * (1000 / PostureAnalyserBase.Frequency) * 10) > 100)
			{
				IufBYidVhD.Debug("Correction,Wrong Index,Force Sync");
				Nn2B5pb54Z = true;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void V8s6znBo4f()
	{
		if (Nn2B5pb54Z)
		{
			Nn2B5pb54Z = false;
			wHuBrdpT3H();
		}
		if (shOBADoie5 != null)
		{
			if (UwBBMycbUG != 0)
			{
				UwBBMycbUG--;
				oAtBNxGIIu(_0020: false);
			}
			else
			{
				oAtBNxGIIu(_0020: true);
			}
			if (shOBADoie5.Index == 0)
			{
				JbRBkdjQZg();
			}
			if (HmIBd3eMwl > JE3BPKDhqc())
			{
				UwBBMycbUG = 20;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void JbRBkdjQZg()
	{
		wtmBqLY0dR = 0L;
		TLhB2UNYCT = 0;
		HmIBd3eMwl = 0L;
		Interlocked.Exchange(ref q33BhAMqjI, new ConcurrentQueue<ImageDataProvider_nested>());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void wHuBrdpT3H()
	{
		UwBBMycbUG = 20;
		JbRBkdjQZg();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public uint aRJByUjZNq()
	{
		if (shOBADoie5 == null)
		{
			return 0u;
		}
		return shOBADoie5.Index;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] YJTB6q2uCZ(CorrectionWithDataSynchronization P_0, uint P_1)
	{
		if (shOBADoie5 == null)
		{
			return Correction.yRy6K27iC5;
		}
		if (P_1 != 0)
		{
			if (IufBYidVhD.IsDebugEnabled)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Correction, TransactSencerData: Loop = ");
				stringBuilder.Append(P_0.TIU690e1IE().ToString());
				stringBuilder.Append(", StartIndex =");
				stringBuilder.Append(P_1.ToString());
				IufBYidVhD.Debug(stringBuilder);
			}
			q33BhAMqjI.TryPeek(out var result);
			while (result != null && FaCBgxM6AJ(result, P_0, P_1))
			{
				if (IufBYidVhD.IsDebugEnabled)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.Append("Correction,RemoveImageData:Index=");
					stringBuilder2.Append(result.wkSXa0BAbR().ToString());
					stringBuilder2.Append(",TimeStamp=");
					stringBuilder2.Append(result.FmaXeQFcdy().ToString());
					IufBYidVhD.Debug(stringBuilder2);
				}
				q33BhAMqjI.TryDequeue(out result);
				if (!q33BhAMqjI.TryPeek(out result))
				{
					result = null;
					break;
				}
			}
			if (result != null && Gr8BBkfrZ1(result, P_0, P_1))
			{
				if (IufBYidVhD.IsDebugEnabled)
				{
					StringBuilder stringBuilder3 = new StringBuilder();
					stringBuilder3.Append("Correction,Matched:Loop=");
					stringBuilder3.Append(P_0.TIU690e1IE().ToString());
					stringBuilder3.Append(",Index=");
					stringBuilder3.Append(result.wkSXa0BAbR().ToString());
					IufBYidVhD.Debug(stringBuilder3);
				}
				TLhB2UNYCT = 0;
				q33BhAMqjI.TryDequeue(out result);
				HmIBd3eMwl = result.wkSXa0BAbR();
				return result.jNDXF3OkMq();
			}
			if (UwBBMycbUG == 0)
			{
				TLhB2UNYCT++;
				if (TLhB2UNYCT > 100)
				{
					TLhB2UNYCT = 0;
					UwBBMycbUG = 20;
					if (IufBYidVhD.IsDebugEnabled)
					{
						IufBYidVhD.Debug("Correction,Force Sync");
					}
				}
			}
			return Correction.yRy6K27iC5;
		}
		return Correction.yRy6K27iC5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool Gr8BBkfrZ1(ImageDataProvider_nested P_0, CorrectionWithDataSynchronization P_1, uint P_2)
	{
		return P_1.TIU690e1IE() - P_2 == P_0.wkSXa0BAbR();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool FaCBgxM6AJ(ImageDataProvider_nested P_0, CorrectionWithDataSynchronization P_1, uint P_2)
	{
		return P_1.TIU690e1IE() - P_2 > P_0.wkSXa0BAbR();
	}
}
