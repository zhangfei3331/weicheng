using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class WinIoActuator : ActuatorBase, IBitDisplaySensor, ISwitchSensor
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__15 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputType _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		OutputType IEnumerator<OutputType>.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		public _003Cget_OutputTypes_003Ed__15(int _003C_003E1__state)
		{
			FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Thread.CurrentThread.ManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = OutputType.TorqueOffGPIO;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<OutputType> IEnumerable<OutputType>.GetEnumerator()
		{
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				return this;
			}
			return new _003Cget_OutputTypes_003Ed__15(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private OutputSwitchValue AjXSn49EDv;

	[CompilerGenerated]
	private bool dwtSuYxxVm;

	[CompilerGenerated]
	private List<BitDisplay> KqsSdY06Fv;

	[XmlElement]
	public OutputSwitchValue OutputSwitchValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return AjXSn49EDv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			AjXSn49EDv = value;
		}
	}

	[XmlAttribute]
	public bool InverseLevel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dwtSuYxxVm;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			dwtSuYxxVm = value;
		}
	}

	[XmlArray("BitDisplays")]
	[XmlArrayItem("BitDisplay")]
	public List<BitDisplay> BitDisplays
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return KqsSdY06Fv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			KqsSdY06Fv = value;
		}
	}

	IEnumerable<BitDisplay> IBitDisplaySensor.BitDisplays
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return BitDisplays;
		}
	}

	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__15(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public WinIoActuator()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Clear()
	{
		base.Clear();
		PropertyInfo[] properties = OutputSwitchValue.GetType().GetProperties();
		for (int i = 0; i < properties.Length; i++)
		{
			int num = (int)properties[i].GetValue(OutputSwitchValue, null);
			if (num >= 0)
			{
				WinIoApi.SetValue((uint)num, InverseLevel);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		WinIoApi.Config();
		PropertyInfo[] properties = OutputSwitchValue.GetType().GetProperties();
		for (int i = 0; i < properties.Length; i++)
		{
			int num = (int)properties[i].GetValue(OutputSwitchValue, null);
			if (num >= 0)
			{
				WinIoApi.SetDirection((uint)num, InverseLevel);
			}
		}
		base.Config();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		if (outputCode.OutputType == OutputType.TorqueOffGPIO)
		{
			lbbSAhgPMg(OutputSwitchValue.TorqueOff, outputCode);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void TorqueOff(bool enable)
	{
		lbbSAhgPMg(OutputSwitchValue.TorqueOff, new OutputCode
		{
			IsEnabled = enable
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void lbbSAhgPMg(int P_0, OutputCode P_1)
	{
		if (InverseLevel)
		{
			WinIoApi.SetValue((uint)P_0, !P_1.IsEnabled);
		}
		else
		{
			WinIoApi.SetValue((uint)P_0, P_1.IsEnabled);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		base.Close();
		WinIoApi.Refresh(write: true);
		WinIoApi.shutdownWinIo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Action()
	{
		base.Action();
		WinIoApi.Refresh(write: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool OnOrOff(int index)
	{
		return WinIoApi.GetWriteValue((uint)index);
	}
}
