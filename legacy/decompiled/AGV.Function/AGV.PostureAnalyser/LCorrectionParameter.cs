using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using SLPq3S9xTNcYOZwDfH;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.PostureAnalyser;

public class LCorrectionParameter
{
	[XmlAttribute]
	public bool bDownCamera;

	public LVisionParameter downParamPack;

	[XmlAttribute]
	public bool bUpCamera;

	public LVisionParameter upParamPack;

	[XmlAttribute]
	public bool bNarrowPass;

	public string dCnt2Dis;

	public string dIntercept;

	public robotPos[] pos_laser_base;

	public double[] narrowPass_width;

	public double[] narrowPass_length;

	public robotPos[] narrowPass_pos;

	[XmlAttribute]
	public bool bKalmanFilter;

	[XmlAttribute]
	public double dErrorOfCompass;

	[XmlAttribute]
	public double dFreq;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static LCorrectionParameter LoadXml(string file, out marker[] downMarkers, out marker[] upMarkers)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		LCorrectionParameter lCorrectionParameter = null;
		XmlSerializer val = new XmlSerializer(typeof(LCorrectionParameter), new Type[2]
		{
			typeof(LVisionParameter),
			typeof(robotPos)
		});
		using (StreamReader streamReader = new StreamReader(file))
		{
			lCorrectionParameter = (LCorrectionParameter)val.Deserialize((TextReader)streamReader);
		}
		string fullName = new FileInfo(file).Directory.FullName;
		downMarkers = SvXg3SyOnX(lCorrectionParameter.downParamPack, fullName);
		upMarkers = SvXg3SyOnX(lCorrectionParameter.upParamPack, fullName);
		return lCorrectionParameter;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static marker[] SvXg3SyOnX(LVisionParameter P_0, string P_1)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string path = Path.Combine(P_1, P_0.marker_file);
		XmlSerializer val = new XmlSerializer(typeof(marker[]));
		using StreamReader streamReader = new StreamReader(path);
		marker[] obj = (marker[])val.Deserialize((TextReader)streamReader);
		QnMOYYscuLERB1yOHm[] kvUgKiwJTR = obj.Select([MethodImpl(MethodImplOptions.NoInlining)] (marker item) =>
		{
			return item.HV2BEZjHXr();
		}).ToArray();
		P_0.KvUgKiwJTR = kvUgKiwJTR;
		return obj;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LCorrectionParameter()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
	}
}
