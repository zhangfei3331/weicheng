using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using cfaTb23rbqVS2TE0qt;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.PostureAnalyser;

internal class CorrectionWithDataSynchronization_2 : Correction
{
	private Queue<CorrectionWithDataSynchronization> EGv6briaIu;

	private ImageDataProvider RvM6813YU6;

	private ImageDataProvider GWA6Q92LNL;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CorrectionWithDataSynchronization_2()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
		EGv6briaIu = new Queue<CorrectionWithDataSynchronization>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config(IDictionary<string, string> P_0)
	{
		base.Config(P_0);
		ImageDataProvider imageDataProvider = new ImageDataProvider(aldrFd6a2I());
		imageDataProvider.gqcBGSOU3r(rXIratsAEx());
		RvM6813YU6 = imageDataProvider;
		ImageDataProvider imageDataProvider2 = new ImageDataProvider(base.UpImage);
		imageDataProvider2.gqcBGSOU3r(jV16rw504G());
		GWA6Q92LNL = imageDataProvider2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override double[] iB2c83FAVO(DateTime P_0, LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd P_1, out LyjPostureAnalyserMethod.Uay8tKV2yJmqmjfF9l P_2, out ImageDataAndTimeStamp P_3, out ImageDataAndTimeStamp P_4)
	{
		RvM6813YU6.V8s6znBo4f();
		gjfrpF9lbR(RvM6813YU6.PIxBXFa8h9());
		GWA6Q92LNL.V8s6znBo4f();
		HRCrz4Qv6Q(GWA6Q92LNL.PIxBXFa8h9());
		Queue<CorrectionWithDataSynchronization> eGv6briaIu = EGv6briaIu;
		CorrectionWithDataSynchronization correctionWithDataSynchronization = new CorrectionWithDataSynchronization(P_1);
		correctionWithDataSynchronization.ixI6JQ58ar(SDer9sYNME());
		correctionWithDataSynchronization.XXd6tI7MB1(SHOrOLrZ39());
		correctionWithDataSynchronization.W4D6vHYXJH(RvM6813YU6.aRJByUjZNq());
		correctionWithDataSynchronization.gDL6xAh0at(GWA6Q92LNL.aRJByUjZNq());
		correctionWithDataSynchronization.skF61Eelis(mRxrfol5S3());
		eGv6briaIu.Enqueue(correctionWithDataSynchronization);
		if (EGv6briaIu.Count < 20)
		{
			return LPhr5M8t7I(out P_2, out P_3, out P_4);
		}
		CorrectionWithDataSynchronization correctionWithDataSynchronization2 = EGv6briaIu.Dequeue();
		return LDa6aBDmPT(correctionWithDataSynchronization2, out P_2, out P_3, out P_4);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override double[] iB2c83FAVO(DateTime P_0, LyjPostureAnalyserMethod.EGrqwbehdGrd2ykldd P_1, out dMHwPyKhtnaAgX9n4a.aUxPedEyrHPfo4HW8C P_2, out ImageDataAndTimeStamp P_3, out ImageDataAndTimeStamp P_4)
	{
		RvM6813YU6.V8s6znBo4f();
		gjfrpF9lbR(RvM6813YU6.PIxBXFa8h9());
		GWA6Q92LNL.V8s6znBo4f();
		HRCrz4Qv6Q(GWA6Q92LNL.PIxBXFa8h9());
		Queue<CorrectionWithDataSynchronization> eGv6briaIu = EGv6briaIu;
		CorrectionWithDataSynchronization correctionWithDataSynchronization = new CorrectionWithDataSynchronization(P_1);
		correctionWithDataSynchronization.ixI6JQ58ar(SDer9sYNME());
		correctionWithDataSynchronization.XXd6tI7MB1(SHOrOLrZ39());
		correctionWithDataSynchronization.W4D6vHYXJH(RvM6813YU6.aRJByUjZNq());
		correctionWithDataSynchronization.gDL6xAh0at(GWA6Q92LNL.aRJByUjZNq());
		correctionWithDataSynchronization.skF61Eelis(mRxrfol5S3());
		eGv6briaIu.Enqueue(correctionWithDataSynchronization);
		if (EGv6briaIu.Count < 20)
		{
			return cKlrsSS6Nr(out P_2, out P_3, out P_4);
		}
		CorrectionWithDataSynchronization correctionWithDataSynchronization2 = EGv6briaIu.Dequeue();
		return eq16W6H4Ry(correctionWithDataSynchronization2, out P_2, out P_3, out P_4);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double[] LDa6aBDmPT(CorrectionWithDataSynchronization P_0, out LyjPostureAnalyserMethod.Uay8tKV2yJmqmjfF9l P_1, out ImageDataAndTimeStamp P_2, out ImageDataAndTimeStamp P_3)
	{
		byte[] array = RvM6813YU6.YJTB6q2uCZ(P_0, P_0.U1k60aaqaI());
		byte[] array2 = GWA6Q92LNL.YJTB6q2uCZ(P_0, P_0.EOd6RXnpZ8());
		double[] result = Correction.oAHrnXrUxP(P_0.jUS6fvIHTU(), array, array2, P_0.kvI6inZk6W(), P_0.tSd6U9DK2e(), P_0.A55676VE7S(), out P_1);
		P_2 = new ImageDataAndTimeStamp
		{
			Data = array,
			Loop = P_0.TIU690e1IE(),
			LastDetected = P_1.dpkmTXSEmy
		};
		P_3 = new ImageDataAndTimeStamp
		{
			Data = array2,
			Loop = P_0.TIU690e1IE(),
			LastDetected = P_1.gtamsVf5PK
		};
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double[] eq16W6H4Ry(CorrectionWithDataSynchronization P_0, out dMHwPyKhtnaAgX9n4a.aUxPedEyrHPfo4HW8C P_1, out ImageDataAndTimeStamp P_2, out ImageDataAndTimeStamp P_3)
	{
		byte[] array = RvM6813YU6.YJTB6q2uCZ(P_0, P_0.U1k60aaqaI());
		byte[] array2 = GWA6Q92LNL.YJTB6q2uCZ(P_0, P_0.EOd6RXnpZ8());
		double[] result = Correction.RdyrorHPfo(P_0.jUS6fvIHTU(), array, array2, P_0.kvI6inZk6W(), P_0.tSd6U9DK2e(), P_0.A55676VE7S(), out P_1);
		P_2 = new ImageDataAndTimeStamp
		{
			Data = array,
			Loop = P_0.TIU690e1IE()
		};
		P_3 = new ImageDataAndTimeStamp
		{
			Data = array2,
			Loop = P_0.TIU690e1IE()
		};
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Reset()
	{
		base.Reset();
		RvM6813YU6.wHuBrdpT3H();
		GWA6Q92LNL.wHuBrdpT3H();
		EGv6briaIu.Clear();
		gjfrpF9lbR(_0020: false);
		HRCrz4Qv6Q(_0020: false);
		YHWri8CnPM();
	}
}
