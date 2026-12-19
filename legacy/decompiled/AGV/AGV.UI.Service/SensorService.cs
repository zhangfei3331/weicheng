using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Sensor;
using AGV.UI.Convertor;
using AGV.UI.Model;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Service;

public class SensorService : ISensorService
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public List<ChekedBitDisplay> result;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass1_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CGetBitActuators_003Eb__0(IBitDisplaySensor item)
		{
			UnMqi5iPCi(item, result);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public List<ChekedBitDisplay> result;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass2_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CGetBitSensors_003Eb__0(IBitDisplaySensor item)
		{
			UnMqi5iPCi(item, result);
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
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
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
		return AGV.Actuator.ActuatorManager.Manager.Devices.OfType<IItemsDisplay>().ToList();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<ChekedBitDisplay> GetBitActuators()
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals3.result = new List<ChekedBitDisplay>();
		AGV.Actuator.ActuatorManager.Manager.Devices.OfType<IBitDisplaySensor>().ToList().ForEach([MethodImpl(MethodImplOptions.NoInlining)] (IBitDisplaySensor item) =>
		{
			UnMqi5iPCi(item, CS_0024_003C_003E8__locals3.result);
		});
		return CS_0024_003C_003E8__locals3.result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public List<ChekedBitDisplay> GetBitSensors()
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals3.result = new List<ChekedBitDisplay>();
		AGV.Sensor.SencerManager.Manager.Devices.OfType<IBitDisplaySensor>().ToList().ForEach([MethodImpl(MethodImplOptions.NoInlining)] (IBitDisplaySensor item) =>
		{
			UnMqi5iPCi(item, CS_0024_003C_003E8__locals3.result);
		});
		return CS_0024_003C_003E8__locals3.result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void UnMqi5iPCi(IBitDisplaySensor P_0, List<ChekedBitDisplay> P_1)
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
		return AGV.Sensor.SencerManager.Manager.Devices.OfType<IItemsDisplay>().ToList();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SensorService()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
