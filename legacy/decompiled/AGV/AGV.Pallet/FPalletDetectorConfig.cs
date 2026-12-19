using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Pallet;

internal class FPalletDetectorConfig
{
	[XmlAttribute]
	public int yQh3rK8vhV;

	public double[] w2H3obWAKm;

	public double[] blm3DGCl6N;

	public robotPos[] gkJ34dt4fg;

	public robotPos lQ73hsBjKQ;

	[XmlAttribute]
	public int HwU3WSLH0j;

	public double[] zdO3YSFE7M;

	[XmlAttribute]
	public double bYl3gprgsh;

	[XmlAttribute]
	public bool JDb3fE7InR;

	[XmlAttribute]
	public bool hcM3aGbvnf;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static FPalletDetectorConfig fum30CHrG8(string P_0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		FPalletDetectorConfig fPalletDetectorConfig = null;
		XmlSerializer val = new XmlSerializer(typeof(FPalletDetectorConfig), new Type[1] { typeof(robotPos) });
		using StreamReader streamReader = new StreamReader(P_0);
		return (FPalletDetectorConfig)val.Deserialize((TextReader)streamReader);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FPalletDetectorConfig()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
