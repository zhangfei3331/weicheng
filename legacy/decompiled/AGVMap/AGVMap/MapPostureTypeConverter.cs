using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using g5L695wqDfUkqbXGhN;

namespace AGVMap;

internal class MapPostureTypeConverter : TypeConverter
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapPostureTypeConverter()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool CanConvertFrom(ITypeDescriptorContext P_0, Type P_1)
	{
		if (P_1 == typeof(string))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool CanConvertTo(ITypeDescriptorContext P_0, Type P_1)
	{
		if (P_1 == typeof(string))
		{
			return true;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override object ConvertFrom(ITypeDescriptorContext P_0, CultureInfo P_1, object P_2)
	{
		if (P_2 is string)
		{
			return MapPosture.Parse(P_2 as string);
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override object ConvertTo(ITypeDescriptorContext P_0, CultureInfo P_1, object P_2, Type P_3)
	{
		if (P_3 == typeof(string))
		{
			return P_2.ToString();
		}
		return null;
	}
}
