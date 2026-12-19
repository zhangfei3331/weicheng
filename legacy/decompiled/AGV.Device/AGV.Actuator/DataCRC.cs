using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Messages;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class DataCRC : VirtualActuatorBase
{
	[CompilerGenerated]
	private int CugjA1WBZu;

	[CompilerGenerated]
	private int nQGjn7MD9o;

	private static int CRajuTAV7O;

	[XmlAttribute]
	public int TotalCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return CugjA1WBZu;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			CugjA1WBZu = value;
		}
	}

	[XmlAttribute]
	public int ErrorCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return nQGjn7MD9o;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			nQGjn7MD9o = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataCRC()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(2);
		ErrorCount = 0;
		TotalCount = 1000;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int CopyTo(byte[] data, int offset)
	{
		KT1jhh4QhX(data, offset);
		return 2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KT1jhh4QhX(byte[] P_0, int P_1)
	{
		uint num = (uint)(CRC.Calculate(P_0, 0, P_1) + ((CRajuTAV7O++ % TotalCount < ErrorCount) ? 1 : 0));
		CRajuTAV7O %= TotalCount;
		P_0[P_1] = (byte)(num >> 8);
		P_0[P_1 + 1] = (byte)(num & 0xFF);
	}
}
