using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using g5L695wqDfUkqbXGhN;

namespace AGVMap.HelperFunctions;

public class ColorConvertor
{
	private static ConcurrentDictionary<uint, SolidColorBrush> jjPHvVu6Tp;

	private static ConcurrentDictionary<uint, Color> cORHcm4Zd9;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static SolidColorBrush UIntToBrush(uint input)
	{
		return jjPHvVu6Tp.GetOrAdd(input, (Func<uint, SolidColorBrush>)CofHYFnilo);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Color UIntToColor(uint input)
	{
		return cORHcm4Zd9.GetOrAdd(input, e1vHrRrggs);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static SolidColorBrush CofHYFnilo(uint P_0)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		return new SolidColorBrush(Color.FromRgb((byte)((P_0 >> 16) & 0xFF), (byte)((P_0 >> 8) & 0xFF), (byte)(P_0 & 0xFF)));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Color e1vHrRrggs(uint P_0)
	{
		return Color.FromArgb((byte)((P_0 >> 16) & 0xFF), (byte)((P_0 >> 8) & 0xFF), (byte)(P_0 & 0xFF));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static uint BrushToUInt(SolidColorBrush input)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Color color = input.Color;
		int num = ((Color)(ref color)).R << 16;
		color = input.Color;
		int num2 = num + (((Color)(ref color)).G << 8);
		color = input.Color;
		return (uint)(num2 + ((Color)(ref color)).B);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static uint ColorToUInt(Color input)
	{
		return (uint)((input.R << 16) + (input.G << 8) + input.B);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ColorConvertor()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ColorConvertor()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		jjPHvVu6Tp = new ConcurrentDictionary<uint, SolidColorBrush>();
		cORHcm4Zd9 = new ConcurrentDictionary<uint, Color>();
	}
}
