using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class DataIndex : VirtualActuatorBase, IItemsDisplay
{
	public int Index;

	[CompilerGenerated]
	private bool h3cQtxoAd4;

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "下发序号";
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = Index.ToString();
			return array;
		}
	}

	public int ItemsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 1;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return h3cQtxoAd4;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			h3cQtxoAd4 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DataIndex()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(4);
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int CopyTo(byte[] data, int offset)
	{
		Index++;
		base.ByteData.Write(0, Index);
		return base.CopyTo(data, offset);
	}
}
