using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class CAN : DataSensor, IItemsDisplay
{
	[CompilerGenerated]
	private int UFN32VfkHi;

	[CompilerGenerated]
	private int syA3Fk8IEl;

	[CompilerGenerated]
	private bool yLP38e8dO8;

	[XmlAttribute]
	public int CanIDLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return UFN32VfkHi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			UFN32VfkHi = value;
		}
	}

	[XmlAttribute]
	public int CanDataLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return syA3Fk8IEl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			syA3Fk8IEl = value;
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return "CAN";
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[1];
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < CanIDLength; i++)
			{
				stringBuilder.Append(base.Data[i].ToString("X2"));
			}
			stringBuilder.Append("   ");
			for (int j = 0; j < CanDataLength; j++)
			{
				stringBuilder.Append(" ");
				stringBuilder.Append(base.Data[CanIDLength + j].ToString("X2"));
			}
			array[0] = stringBuilder.ToString();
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
			return yLP38e8dO8;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			yLP38e8dO8 = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CAN()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(12);
		CanIDLength = 4;
		CanDataLength = 8;
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(CanIDLength + CanDataLength);
	}
}
