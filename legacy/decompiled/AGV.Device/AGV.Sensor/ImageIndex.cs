using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Sensor;

public class ImageIndex : DataSensor, IItemsDisplay
{
	[CompilerGenerated]
	private int edGynynVI9;

	[CompilerGenerated]
	private CameraFunctionType muryu1RYtY;

	[CompilerGenerated]
	private uint b3qyd2sf67;

	[CompilerGenerated]
	private bool Ow1yfps5IM;

	[XmlAttribute]
	public int Length
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return edGynynVI9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			edGynynVI9 = value;
		}
	}

	[XmlAttribute]
	public CameraFunctionType Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return muryu1RYtY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			muryu1RYtY = value;
		}
	}

	public uint Value
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (base.DataLength == 2)
			{
				return (ushort)ReadInt16();
			}
			return (uint)ReadInt32();
		}
	}

	public bool Overflow
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (Value == 0)
			{
				if (base.DataLength == 2)
				{
					return Last == 65535;
				}
				return Last == uint.MaxValue;
			}
			return false;
		}
	}

	public uint Index
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Value;
		}
	}

	[XmlIgnore]
	public uint Last
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return b3qyd2sf67;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			b3qyd2sf67 = value;
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Function switch
			{
				CameraFunctionType.D => "下视编号", 
				CameraFunctionType.U => "上视编号", 
				_ => throw new NotSupportedException("Function"), 
			};
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = Value.ToString();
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
			return Ow1yfps5IM;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Ow1yfps5IM = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ImageIndex()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(2);
		Length = 2;
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Refresh(byte[] data, TimeSpan dataSpan)
	{
		Last = Value;
		base.Refresh(data, dataSpan);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		ResetDataLength(Length);
	}
}
