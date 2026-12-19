using System.Runtime.CompilerServices;
using AGV.Model;
using AGV.Sensor;

namespace AGV.Convertor;

public static class ConverterExtentions
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ChekedBitDisplay ToChecked(this BitDisplay bitDispaly)
	{
		return new ChekedBitDisplay
		{
			Index = bitDispaly.Index,
			Text = bitDispaly.Text
		};
	}
}
