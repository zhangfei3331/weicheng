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

public class GPIOSwitchActuator : ActuatorBase, IBitActuator, IBitDisplaySensor, ISwitchSensor
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__19 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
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
		public _003Cget_OutputTypes_003Ed__19(int _003C_003E1__state)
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
			return new _003Cget_OutputTypes_003Ed__19(0);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private OutputSwitchValue tY1Qz1GAaV;

	[CompilerGenerated]
	private bool PrbSN1bxK1;

	[CompilerGenerated]
	private List<BitDisplay> gJySJUFhNQ;

	[XmlElement]
	public OutputSwitchValue OutputSwitchValue
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tY1Qz1GAaV;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tY1Qz1GAaV = value;
		}
	}

	[XmlAttribute]
	public bool InverseLevel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return PrbSN1bxK1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			PrbSN1bxK1 = value;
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

	[XmlArrayItem("BitDisplay")]
	[XmlArray("BitDisplays")]
	public List<BitDisplay> BitDisplays
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gJySJUFhNQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gJySJUFhNQ = value;
		}
	}

	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__19(-2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void TorqueOff(bool enable)
	{
		AIcQGbhnF0(OutputSwitchValue.TorqueOff, new OutputCode
		{
			IsEnabled = enable
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public GPIOSwitchActuator()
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
				GPIO.SetValue((uint)num, InverseLevel);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		GPIO.Config();
		PropertyInfo[] properties = OutputSwitchValue.GetType().GetProperties();
		for (int i = 0; i < properties.Length; i++)
		{
			int num = (int)properties[i].GetValue(OutputSwitchValue, null);
			if (num >= 0)
			{
				GPIO.SetDirection((uint)num, Write: true);
				ActuatorBase.LogInformation("设置GPIO读写方向成功:写入端口" + num);
			}
		}
		base.Config();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		if (outputCode.OutputType == OutputType.TorqueOffGPIO)
		{
			AIcQGbhnF0(OutputSwitchValue.TorqueOffGPIO, outputCode);
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AIcQGbhnF0(int P_0, OutputCode P_1)
	{
		if (InverseLevel)
		{
			GPIO.SetValue((uint)P_0, !P_1.IsEnabled);
		}
		else
		{
			GPIO.SetValue((uint)P_0, P_1.IsEnabled);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Close()
	{
		base.Close();
		Clear();
		GPIO.Refresh(Write: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Action()
	{
		base.Action();
		GPIO.Refresh(Write: true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool OnOrOff(int index)
	{
		return GPIO.GetWriteValue((uint)index);
	}
}
