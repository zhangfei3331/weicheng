using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;
using AGV.Device.Sensor;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public class ForkDevice : Int16Device, IItemDevice, IItemsDisplay
{
	[CompilerGenerated]
	private sealed class _003Cget_OutputTypes_003Ed__41 : IEnumerable<OutputType>, IEnumerable, IEnumerator<OutputType>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputType _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public ForkDevice _003C_003E4__this;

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
		public _003Cget_OutputTypes_003Ed__41(int _003C_003E1__state)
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
			int num = _003C_003E1__state;
			ForkDevice forkDevice = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = forkDevice.vH8QBLPkOf;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = forkDevice.LmPQe8GUtK;
				_003C_003E1__state = 2;
				return true;
			case 2:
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
			_003Cget_OutputTypes_003Ed__41 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_OutputTypes_003Ed__41(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputType>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private short YsEQYex4qi;

	[CompilerGenerated]
	private ForkChannel iDdQIqnHds;

	[CompilerGenerated]
	private int rlFQlcfhpY;

	[CompilerGenerated]
	private int gQPQEmwAbv;

	[CompilerGenerated]
	private int iMmQoXXppx;

	[CompilerGenerated]
	private string tgpQsJgaVc;

	[CompilerGenerated]
	private string Kc6QiM8YKc;

	private double[] afXQ5wsl7T;

	private double[] CbEQLnYau0;

	[XmlIgnore]
	public short Value;

	[XmlIgnore]
	public double VelocityControl;

	private OutputType vH8QBLPkOf;

	private OutputType LmPQe8GUtK;

	[CompilerGenerated]
	private bool juDQxSfaBE;

	[XmlIgnore]
	public short Still
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return YsEQYex4qi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			YsEQYex4qi = value;
		}
	}

	[XmlIgnore]
	public int DefaultControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Still;
		}
	}

	[XmlIgnore]
	public virtual OutputType DefaultOutputType
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return LmPQe8GUtK;
		}
	}

	[XmlAttribute]
	public virtual ForkChannel Function
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iDdQIqnHds;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			iDdQIqnHds = value;
		}
	}

	[XmlAttribute]
	public int MaxControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rlFQlcfhpY;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			rlFQlcfhpY = value;
		}
	}

	[XmlAttribute]
	public int MinControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return gQPQEmwAbv;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			gQPQEmwAbv = value;
		}
	}

	[XmlAttribute]
	public int MaxChange
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return iMmQoXXppx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			iMmQoXXppx = value;
		}
	}

	[XmlAttribute]
	public string PositivePoly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tgpQsJgaVc;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			tgpQsJgaVc = value;
		}
	}

	[XmlAttribute]
	public string NegativePoly
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Kc6QiM8YKc;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			Kc6QiM8YKc = value;
		}
	}

	public override IEnumerable<OutputType> OutputTypes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return new _003Cget_OutputTypes_003Ed__41(-2)
			{
				_003C_003E4__this = this
			};
		}
	}

	public string DisplayName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Function switch
			{
				ForkChannel.X => "货叉前后控制量", 
				ForkChannel.Y => "货叉左右控制量", 
				ForkChannel.Z => "货叉上下控制量", 
				ForkChannel.P => "货叉俯仰控制量", 
				ForkChannel.C => "货叉夹抱控制量", 
				_ => throw new NotSupportedException(Function.ToString()), 
			};
		}
	}

	public string[] Items
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string[] array = new string[ItemsCount];
			array[0] = (double.IsNaN(VelocityControl) ? "NA" : VelocityControl.ToString("F3"));
			array[1] = Value.ToString();
			return array;
		}
	}

	public int ItemsCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return 2;
		}
	}

	[XmlAttribute]
	public bool DisplayEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return juDQxSfaBE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			juDQxSfaBE = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ForkDevice()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		base._002Ector();
		MaxChange = 100000000;
		DisplayEnable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Config()
	{
		base.Config();
		afXQ5wsl7T = PolyHelper.f4CZuIL3O(PositivePoly);
		CbEQLnYau0 = PolyHelper.f4CZuIL3O(NegativePoly);
		Still = (short)((afXQ5wsl7T.Last() + CbEQLnYau0.Last()) / 2.0);
		Value = Still;
		switch (Function)
		{
		case ForkChannel.X:
			vH8QBLPkOf = OutputType.LiftMoveX;
			LmPQe8GUtK = OutputType.LiftMoveXDA;
			break;
		case ForkChannel.Y:
			vH8QBLPkOf = OutputType.LiftMoveY;
			LmPQe8GUtK = OutputType.LiftMoveYDA;
			break;
		case ForkChannel.Z:
			vH8QBLPkOf = OutputType.LiftMoveZ;
			LmPQe8GUtK = OutputType.LiftMoveZDA;
			break;
		case ForkChannel.P:
			vH8QBLPkOf = OutputType.LiftMoveT;
			LmPQe8GUtK = OutputType.LiftMoveTDA;
			break;
		case ForkChannel.C:
			vH8QBLPkOf = OutputType.LiftMoveC;
			LmPQe8GUtK = OutputType.LiftMoveCDA;
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Apply(OutputCode outputCode)
	{
		short still = Still;
		if (outputCode.OutputType == LmPQe8GUtK)
		{
			VelocityControl = double.NaN;
			still = (short)outputCode.Value;
		}
		else
		{
			if (outputCode.OutputType != vH8QBLPkOf)
			{
				return false;
			}
			VelocityControl = outputCode.Value;
			still = KqZQOCUVYm(outputCode.Value);
		}
		iCCQ6fRA0a(still);
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Clear()
	{
		base.Clear();
		Write(Still);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void iCCQ6fRA0a(short P_0)
	{
		if (P_0 > MaxControl)
		{
			P_0 = (short)MaxControl;
		}
		else if (P_0 < MinControl)
		{
			P_0 = (short)MinControl;
		}
		int value = P_0 - Value;
		if (Math.Abs(value) > MaxChange)
		{
			Value += (short)(MaxChange * Math.Sign(value));
		}
		else
		{
			Value = P_0;
		}
		Write(Value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private short KqZQOCUVYm(double P_0)
	{
		if (P_0 == 0.0)
		{
			return Still;
		}
		if (P_0 > 0.0)
		{
			return (short)PolyHelper.TA8jvUIXx(P_0, afXQ5wsl7T);
		}
		return (short)PolyHelper.TA8jvUIXx(P_0, CbEQLnYau0);
	}
}
