using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Convertor;
using AGV.Model;
using AGV.Sensor;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Service;

public class SensorService : ISensorService
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public List<ChekedBitDisplay> result;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass1_0()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CGetBitActuators_003Eb__0(IBitDisplaySensor item)
		{
			VAPBCOXOc(item, result);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public List<ChekedBitDisplay> result;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass2_0()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CGetBitSensors_003Eb__0(IBitDisplaySensor item)
		{
			VAPBCOXOc(item, result);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public IBitDisplaySensor item;

		public List<ChekedBitDisplay> result;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass3_0()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CtoCheckedBitDisplay_003Eb__0(BitDisplay i)
		{
			ChekedBitDisplay chekedBitDisplay = i.ToChecked();
			chekedBitDisplay.IsCheckedDisplay = (item as ISwitchSensor).OnOrOff(chekedBitDisplay.Index);
			result.Add(chekedBitDisplay);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<IItemsDisplay> GetActuators()
	{
		return ActuatorManager.Manager.Devices.OfType<IItemsDisplay>().ToList();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<ChekedBitDisplay> GetBitActuators()
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals3.result = new List<ChekedBitDisplay>();
		ActuatorManager.Manager.Devices.OfType<IBitDisplaySensor>().ToList().ForEach([MethodImpl(MethodImplOptions.NoInlining)] (IBitDisplaySensor item) =>
		{
			VAPBCOXOc(item, CS_0024_003C_003E8__locals3.result);
		});
		return CS_0024_003C_003E8__locals3.result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<ChekedBitDisplay> GetBitSensors()
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals3.result = new List<ChekedBitDisplay>();
		SencerManager.Manager.Devices.OfType<IBitDisplaySensor>().ToList().ForEach([MethodImpl(MethodImplOptions.NoInlining)] (IBitDisplaySensor item) =>
		{
			VAPBCOXOc(item, CS_0024_003C_003E8__locals3.result);
		});
		return CS_0024_003C_003E8__locals3.result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void VAPBCOXOc(IBitDisplaySensor P_0, List<ChekedBitDisplay> P_1)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals6.item = P_0;
		CS_0024_003C_003E8__locals6.result = P_1;
		if (CS_0024_003C_003E8__locals6.item == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals6.item.BitDisplays.ToList().ForEach([MethodImpl(MethodImplOptions.NoInlining)] (BitDisplay i) =>
		{
			ChekedBitDisplay chekedBitDisplay = i.ToChecked();
			chekedBitDisplay.IsCheckedDisplay = (CS_0024_003C_003E8__locals6.item as ISwitchSensor).OnOrOff(chekedBitDisplay.Index);
			CS_0024_003C_003E8__locals6.result.Add(chekedBitDisplay);
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<IItemsDisplay> GetSensors()
	{
		return SencerManager.Manager.Devices.OfType<IItemsDisplay>().ToList();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SensorService()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
	}
}
