using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AGV.Model;
using AGV.Service;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Function.SencerControl;

internal class MockSensorService : ISensorService
{
	private int TXIreJtIR;

	private int rpL6Nm04E;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<IItemsDisplay> GetActuators()
	{
		throw new NotImplementedException();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<ChekedBitDisplay> GetBitActuators()
	{
		ChekedBitDisplay item = new ChekedBitDisplay
		{
			IsCheckedDisplay = (rpL6Nm04E++ % 3 == 0),
			Index = 1,
			Text = "Gagaga"
		};
		ChekedBitDisplay item2 = new ChekedBitDisplay
		{
			IsCheckedDisplay = true,
			Index = 2,
			Text = "2222"
		};
		return new List<ChekedBitDisplay> { item, item2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<ChekedBitDisplay> GetBitSensors()
	{
		ChekedBitDisplay item = new ChekedBitDisplay
		{
			IsCheckedDisplay = (TXIreJtIR++ % 2 == 0),
			Index = 2,
			Text = "dododo"
		};
		ChekedBitDisplay item2 = new ChekedBitDisplay
		{
			IsCheckedDisplay = true,
			Index = 1,
			Text = "3333"
		};
		return new List<ChekedBitDisplay> { item, item2 };
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<IItemsDisplay> GetSensors()
	{
		throw new NotImplementedException();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockSensorService()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
	}
}
