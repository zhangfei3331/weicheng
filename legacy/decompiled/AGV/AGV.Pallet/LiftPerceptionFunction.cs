using System;
using System.Runtime.CompilerServices;
using AGV.Mock;
using DdkPQRUrVx8D3EAbk3P;

namespace AGV.Pallet;

internal static class LiftPerceptionFunction
{
	private static I0c5BKU0buoi1GnCCgu BneyKm4edT;

	public static I0c5BKU0buoi1GnCCgu LiftPerception
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (BneyKm4edT == null)
			{
				BneyKm4edT = kOsyut7vZ7();
				if (BneyKm4edT != null)
				{
					BneyKm4edT.Config();
				}
			}
			return BneyKm4edT;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static I0c5BKU0buoi1GnCCgu kOsyut7vZ7()
	{
		if (MockCenter.kZCj7KQNs1())
		{
			return new LiftPerceptionEmpty();
		}
		string text = Predefine.KxHeEslDxB().Perception;
		if (!(text == "Empty"))
		{
			if (text == "Ver2")
			{
				return new LiftPerceptionVer2();
			}
			throw new NotSupportedException("Perception named " + Predefine.KxHeEslDxB().Perception);
		}
		return new LiftPerceptionEmpty();
	}
}
