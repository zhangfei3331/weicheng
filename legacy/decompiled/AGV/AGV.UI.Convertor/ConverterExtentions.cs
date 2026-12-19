using System.Runtime.CompilerServices;
using AGV.Sensor;
using AGV.UI.Model;

namespace AGV.UI.Convertor;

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
