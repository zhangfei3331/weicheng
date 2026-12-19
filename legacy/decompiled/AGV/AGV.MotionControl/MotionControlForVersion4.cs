using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Breakdowns;
using AGV.DeviceUtility;
using AGV.ErrorCode;
using AGV.Motion;
using AGV.Pallet;
using AGV.Paths;
using AGV.RunStatus;
using AGV.Sensor;
using FqjEL4trGdXtWx5Wo3H;
using hNVhfoNY7cpAMwaF6Si;
using iKo4cQtDCJERC6afmTp;
using log4net;
using oCR6ObAQkfVJeID9Whq;
using oPyacQt9i3JJMUWGP3Z;
using zy72Pct6nXGrmtZSvYn;

namespace AGV.MotionControl;

internal class MotionControlForVersion4 : WK16wAt0psfo4gNrXWF
{
	[CompilerGenerated]
	private sealed class _003CGetMotionOutputCode_003Ed__37 : IEnumerable<OutputCode>, IEnumerable, IEnumerator<OutputCode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputCode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public MotionControlForVersion4 _003C_003E4__this;

		private StructMovingReturn movingReturn;

		public StructMovingReturn _003C_003E3__movingReturn;

		private int errorCode;

		public int _003C_003E3__errorCode;

		private IEnumerator<OutputCode> _003C_003E7__wrap1;

		OutputCode IEnumerator<OutputCode>.Current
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
		public _003CGetMotionOutputCode_003Ed__37(int _003C_003E1__state)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 4)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				MotionControlForVersion4 motionControlForVersion = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (!motionControlForVersion.dE4VQkGFY7K() && movingReturn.Velocity != 0.0)
					{
						IBreakdown breakdown = ErrorCodeDictionary.Dictionary.LookUp("Moving");
						if (breakdown != null)
						{
							BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(breakdown);
						}
					}
					if (!motionControlForVersion.KFBVQYww5A2())
					{
						if (movingReturn.ForkChannel == ForkChannel.Z)
						{
							IBreakdown breakdown2 = ErrorCodeDictionary.Dictionary.LookUp("MovingLiftZ");
							if (breakdown2 != null)
							{
								BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(breakdown2);
							}
						}
						else if (movingReturn.ForkChannel == ForkChannel.X)
						{
							IBreakdown breakdown3 = ErrorCodeDictionary.Dictionary.LookUp("MovingLiftX");
							if (breakdown3 != null)
							{
								BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(breakdown3);
							}
						}
						else if (movingReturn.ForkChannel == ForkChannel.Y)
						{
							IBreakdown breakdown4 = ErrorCodeDictionary.Dictionary.LookUp("MovingLiftY");
							if (breakdown4 != null)
							{
								BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(breakdown4);
							}
						}
						else if (movingReturn.ForkChannel == ForkChannel.P)
						{
							IBreakdown breakdown5 = ErrorCodeDictionary.Dictionary.LookUp("MovingLiftP");
							if (breakdown5 != null)
							{
								BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(breakdown5);
							}
						}
						else if (movingReturn.ForkChannel == ForkChannel.C)
						{
							IBreakdown breakdown6 = ErrorCodeDictionary.Dictionary.LookUp("MovingLiftC");
							if (breakdown6 != null)
							{
								BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(breakdown6);
							}
						}
					}
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.Steering,
						Value = movingReturn.SteeringAngle
					};
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.Velocity,
						Value = movingReturn.Velocity
					};
					_003C_003E1__state = 2;
					return true;
				case 2:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.Brake,
						IsEnabled = movingReturn.Brake
					};
					_003C_003E1__state = 3;
					return true;
				case 3:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = motionControlForVersion.LhWpLiVB4O(new int[1] { errorCode }).GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0349;
				case 4:
					_003C_003E1__state = -3;
					goto IL_0349;
				case 5:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftUp,
						IsEnabled = true
					};
					_003C_003E1__state = 6;
					return true;
				case 6:
					_003C_003E1__state = -1;
					break;
				case 7:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftUp,
						IsEnabled = false
					};
					_003C_003E1__state = 8;
					return true;
				case 8:
					_003C_003E1__state = -1;
					break;
				case 9:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftUp,
						IsEnabled = false
					};
					_003C_003E1__state = 10;
					return true;
				case 10:
					_003C_003E1__state = -1;
					break;
				case 11:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveY,
						Value = 0.0
					};
					_003C_003E1__state = 12;
					return true;
				case 12:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveZ,
						Value = 0.0
					};
					_003C_003E1__state = 13;
					return true;
				case 13:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveT,
						Value = 0.0
					};
					_003C_003E1__state = 14;
					return true;
				case 14:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveC,
						Value = 0.0
					};
					_003C_003E1__state = 15;
					return true;
				case 15:
					_003C_003E1__state = -1;
					break;
				case 16:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveX,
						Value = 0.0
					};
					_003C_003E1__state = 17;
					return true;
				case 17:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveZ,
						Value = 0.0
					};
					_003C_003E1__state = 18;
					return true;
				case 18:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveT,
						Value = 0.0
					};
					_003C_003E1__state = 19;
					return true;
				case 19:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveC,
						Value = 0.0
					};
					_003C_003E1__state = 20;
					return true;
				case 20:
					_003C_003E1__state = -1;
					break;
				case 21:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveY,
						Value = 0.0
					};
					_003C_003E1__state = 22;
					return true;
				case 22:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveZ,
						Value = 0.0
					};
					_003C_003E1__state = 23;
					return true;
				case 23:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveX,
						Value = 0.0
					};
					_003C_003E1__state = 24;
					return true;
				case 24:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveC,
						Value = 0.0
					};
					_003C_003E1__state = 25;
					return true;
				case 25:
					_003C_003E1__state = -1;
					break;
				case 26:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveY,
						Value = 0.0
					};
					_003C_003E1__state = 27;
					return true;
				case 27:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveX,
						Value = 0.0
					};
					_003C_003E1__state = 28;
					return true;
				case 28:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveT,
						Value = 0.0
					};
					_003C_003E1__state = 29;
					return true;
				case 29:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveC,
						Value = 0.0
					};
					_003C_003E1__state = 30;
					return true;
				case 30:
					_003C_003E1__state = -1;
					break;
				case 31:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveY,
						Value = 0.0
					};
					_003C_003E1__state = 32;
					return true;
				case 32:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveZ,
						Value = 0.0
					};
					_003C_003E1__state = 33;
					return true;
				case 33:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveT,
						Value = 0.0
					};
					_003C_003E1__state = 34;
					return true;
				case 34:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveX,
						Value = 0.0
					};
					_003C_003E1__state = 35;
					return true;
				case 35:
					_003C_003E1__state = -1;
					break;
				case 36:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveZ,
						Value = 0.0
					};
					_003C_003E1__state = 37;
					return true;
				case 37:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveT,
						Value = 0.0
					};
					_003C_003E1__state = 38;
					return true;
				case 38:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveX,
						Value = 0.0
					};
					_003C_003E1__state = 39;
					return true;
				case 39:
					_003C_003E1__state = -1;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.LiftMoveC,
						Value = 0.0
					};
					_003C_003E1__state = 40;
					return true;
				case 40:
					{
						_003C_003E1__state = -1;
						break;
					}
					IL_0349:
					if (_003C_003E7__wrap1.MoveNext())
					{
						OutputCode current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 4;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					switch (Predefine.AGVType)
					{
					case AGVType.Carry:
						if (movingReturn.ForkChannel == ForkChannel.Z && movingReturn.LiftVelocity > 0.0)
						{
							_003C_003E2__current = new OutputCode
							{
								OutputType = OutputType.LiftDown,
								IsEnabled = false
							};
							_003C_003E1__state = 5;
							return true;
						}
						if (movingReturn.ForkChannel == ForkChannel.Z && movingReturn.LiftVelocity < 0.0)
						{
							_003C_003E2__current = new OutputCode
							{
								OutputType = OutputType.LiftDown,
								IsEnabled = true
							};
							_003C_003E1__state = 7;
							return true;
						}
						_003C_003E2__current = new OutputCode
						{
							OutputType = OutputType.LiftDown,
							IsEnabled = false
						};
						_003C_003E1__state = 9;
						return true;
					case AGVType.Storage:
					case AGVType.Reach:
					case AGVType.CounterBalanced:
					case AGVType.Clamped:
						switch (movingReturn.ForkChannel)
						{
						case ForkChannel.X:
							_003C_003E2__current = new OutputCode
							{
								OutputType = OutputType.LiftMoveX,
								Value = movingReturn.LiftVelocity
							};
							_003C_003E1__state = 11;
							return true;
						case ForkChannel.Y:
							_003C_003E2__current = new OutputCode
							{
								OutputType = OutputType.LiftMoveY,
								Value = movingReturn.LiftVelocity
							};
							_003C_003E1__state = 16;
							return true;
						case ForkChannel.P:
							_003C_003E2__current = new OutputCode
							{
								OutputType = OutputType.LiftMoveT,
								Value = movingReturn.LiftVelocity
							};
							_003C_003E1__state = 21;
							return true;
						case ForkChannel.Z:
							_003C_003E2__current = new OutputCode
							{
								OutputType = OutputType.LiftMoveZ,
								Value = movingReturn.LiftVelocity
							};
							_003C_003E1__state = 26;
							return true;
						case ForkChannel.C:
							_003C_003E2__current = new OutputCode
							{
								OutputType = OutputType.LiftMoveC,
								Value = movingReturn.LiftVelocity
							};
							_003C_003E1__state = 31;
							return true;
						default:
							_003C_003E2__current = new OutputCode
							{
								OutputType = OutputType.LiftMoveY,
								Value = 0.0
							};
							_003C_003E1__state = 36;
							return true;
						}
					}
					break;
				}
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<OutputCode> IEnumerable<OutputCode>.GetEnumerator()
		{
			_003CGetMotionOutputCode_003Ed__37 _003CGetMotionOutputCode_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetMotionOutputCode_003Ed__ = this;
			}
			else
			{
				_003CGetMotionOutputCode_003Ed__ = new _003CGetMotionOutputCode_003Ed__37(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CGetMotionOutputCode_003Ed__.movingReturn = _003C_003E3__movingReturn;
			_003CGetMotionOutputCode_003Ed__.errorCode = _003C_003E3__errorCode;
			return _003CGetMotionOutputCode_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputCode>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetOutputCodesForErrorCode_003Ed__39 : IEnumerable<OutputCode>, IEnumerable, IEnumerator<OutputCode>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private OutputCode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<int> errorCode;

		public IEnumerable<int> _003C_003E3__errorCode;

		public MotionControlForVersion4 _003C_003E4__this;

		OutputCode IEnumerator<OutputCode>.Current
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
		public _003CGetOutputCodesForErrorCode_003Ed__39(int _003C_003E1__state)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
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
			MotionControlForVersion4 motionControlForVersion = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (errorCode.Any([MethodImpl(MethodImplOptions.NoInlining)] (int item) =>
				{
					return (item & 0x6200003) == 102760451;
				}))
				{
					motionControlForVersion.drLpEmY3JT = (int)(Predefine.MoseQkpfFD().SecondsForReseting * 100.0);
				}
				if (motionControlForVersion.drLpEmY3JT > 0)
				{
					motionControlForVersion.drLpEmY3JT--;
					_003C_003E2__current = new OutputCode
					{
						OutputType = OutputType.TorqueOff,
						IsEnabled = true
					};
					_003C_003E1__state = 1;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			return false;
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
		IEnumerator<OutputCode> IEnumerable<OutputCode>.GetEnumerator()
		{
			_003CGetOutputCodesForErrorCode_003Ed__39 _003CGetOutputCodesForErrorCode_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetOutputCodesForErrorCode_003Ed__ = this;
			}
			else
			{
				_003CGetOutputCodesForErrorCode_003Ed__ = new _003CGetOutputCodesForErrorCode_003Ed__39(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003CGetOutputCodesForErrorCode_003Ed__.errorCode = _003C_003E3__errorCode;
			return _003CGetOutputCodesForErrorCode_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<OutputCode>)this).GetEnumerator();
		}
	}

	private AGV.Motion.MotionControl XHlpDIPBxI;

	private SwitchSencer fAvp4dEnpR;

	private IHandleSteering hC1ph0JQUj;

	private IHandleMove q8gpWphNYJ;

	private IForkDisplacementUtils FBhpYGsi4g;

	private IForkHandleUtils KIJpg2C7nI;

	[CompilerGenerated]
	private Path fmspfm47IH;

	[CompilerGenerated]
	private Path Y3KpaK3eiS;

	[CompilerGenerated]
	private Path jDappcRB6N;

	private bool ldrpmtY7jn;

	private bool bsSpQbtR4P;

	private bool rONpG0FPiS;

	private bool uyPpvDG09J;

	private bool MsHpMSY754;

	private double uADpswSFGj;

	private double z1hp1YPeQq;

	private int drLpEmY3JT;

	public Path Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return fmspfm47IH;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			fmspfm47IH = path;
		}
	}

	public Path CtrlPath
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Y3KpaK3eiS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Y3KpaK3eiS = y3KpaK3eiS;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public Path hHZVQvR3oCy()
	{
		return jDappcRB6N;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void qk5pohVUaL(Path P_0)
	{
		jDappcRB6N = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MotionControlForVersion4()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		ldrpmtY7jn = true;
		bsSpQbtR4P = true;
		base._002Ector();
		FBhpYGsi4g = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IForkDisplacementUtils>().First();
		fAvp4dEnpR = AGV.Sensor.SencerManager.Manager.Devices.OfType<SwitchSencer>().First();
		hC1ph0JQUj = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleSteering>().FirstOrDefault();
		q8gpWphNYJ = AGV.Sensor.SencerManager.Manager.Devices.OfType<IHandleMove>().FirstOrDefault();
		KIJpg2C7nI = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IForkHandleUtils>().FirstOrDefault();
		XHlpDIPBxI = new AGV.Motion.MotionControl();
		XHlpDIPBxI.SetAdaptiveMechanicalParameters(Predefine.MoseQkpfFD().ForkLength);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void XuTVQiHktyq(Path P_0, Path P_1, bool P_2)
	{
		CtrlPath = P_0;
		qk5pohVUaL(P_1);
		ldrpmtY7jn = P_2;
		rONpG0FPiS = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double PZXVQrqcJZT()
	{
		return XHlpDIPBxI.GetDistanceToEnd();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool GqDVQcf2wfg()
	{
		return bsSpQbtR4P;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<OutputCode> NnxVQ3f0xS1(RunStatusType P_0, IAGVParameter P_1, double P_2)
	{
		if (rONpG0FPiS)
		{
			XDZpXMMRel();
		}
		StructMovingParameters movingParameters = exepxqysT1(P_0, P_1, P_2);
		StructMovingReturn movingReturn;
		int num = XHlpDIPBxI.Moving(movingParameters, out movingReturn);
		IBreakdown breakdown = ErrorCodeDictionary.Dictionary.LookUp(num);
		if (breakdown != null)
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(breakdown);
		}
		if (CtrlPath == null && hHZVQvR3oCy() != null)
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp(35651636));
		}
		if (!GqDVQcf2wfg() && dE4VQkGFY7K())
		{
			BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp(AGV.ErrorCode.ErrorCode.NoControlPath));
		}
		return Elfp6MmlUF(movingReturn, num);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool KFBVQYww5A2()
	{
		return XHlpDIPBxI.GetHasComplatedFork();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool dE4VQkGFY7K()
	{
		return XHlpDIPBxI.GetHasComplatedPath();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void UrqVQDCM6p1(bbpavutXqf2eCtCQKPT P_0)
	{
		bool? carryForkPosition = P_0 switch
		{
			bbpavutXqf2eCtCQKPT.Top => false, 
			bbpavutXqf2eCtCQKPT.Bottom => true, 
			_ => null, 
		};
		XHlpDIPBxI.SetCarryForkPosition(carryForkPosition);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool Yj7p93KypR(int P_0)
	{
		IBreakdown breakdown = ErrorCodeDictionary.Dictionary.LookUp(P_0);
		if (breakdown == null)
		{
			return true;
		}
		BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(breakdown);
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool XDZpXMMRel()
	{
		StructMovingParameters movingParameters = exepxqysT1(App.AGV.KNRbkBLh4g().RunStatusType, App.AGV.kpDb49tlZJ(), 0.0);
		ILog logger = LogManager.GetLogger("AGV");
		if (Path == null || Path.Segments.Count() == 0)
		{
			bsSpQbtR4P = true;
			return Yj7p93KypR(XHlpDIPBxI.SetPath(movingParameters, Path, MsHpMSY754));
		}
		if ((CtrlPath == null || CtrlPath.Segments.Count() == 0) && hHZVQvR3oCy() == null)
		{
			bsSpQbtR4P = true;
			rONpG0FPiS = false;
			logger.Debug("Empty control path");
			return Yj7p93KypR(XHlpDIPBxI.SetPath(movingParameters, Path, MsHpMSY754));
		}
		if (ldrpmtY7jn)
		{
			logger.Debug("Control path reach the end of the path");
		}
		int num;
		if (ldrpmtY7jn)
		{
			num = XHlpDIPBxI.SetPath(movingParameters, Path, MsHpMSY754);
		}
		else
		{
			num = XHlpDIPBxI.SetPath(movingParameters, CtrlPath, is_high_accuracy: false);
			logger.Debug($"_motion.SetPath error: {num}");
		}
		if (syZerytofnxIMotwmWY.STamAlNruF(num) <= Emergency.Warning)
		{
			rONpG0FPiS = false;
		}
		bsSpQbtR4P = ldrpmtY7jn;
		return Yj7p93KypR(num);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool kpdVQO8OJnc(Path P_0, bool P_1, bool P_2, oODdJQAmG2np1Pp7FaA P_3 = oODdJQAmG2np1Pp7FaA.None, double P_4 = 0.0, double P_5 = 0.0)
	{
		try
		{
			Path = P_0;
			MsHpMSY754 = P_1;
			uyPpvDG09J = P_2;
			uADpswSFGj = P_4 + Predefine.KxHeEslDxB().y2JtfJ4Bcu(LiftPerceptionFunction.LiftPerception.BMXVQS5cPtZ());
			z1hp1YPeQq = P_5;
			return XDZpXMMRel();
		}
		catch (ArithmeticException innerException)
		{
			throw new Exception("正在执行任务中的路径和当前路径文件不匹配", innerException);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void UrqVQDCM6p1(ForkChannel P_0, double P_1, double P_2, bool P_3)
	{
		XHlpDIPBxI.SetReachForkPosition(P_0, P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetMotionOutputCode_003Ed__37))]
	private IEnumerable<OutputCode> Elfp6MmlUF(StructMovingReturn P_0, int P_1)
	{
		return new _003CGetMotionOutputCode_003Ed__37(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__movingReturn = P_0,
			_003C_003E3__errorCode = P_1
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetOutputCodesForErrorCode_003Ed__39))]
	private IEnumerable<OutputCode> LhWpLiVB4O(IEnumerable<int> P_0)
	{
		return new _003CGetOutputCodesForErrorCode_003Ed__39(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__errorCode = P_0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private StructMovingParameters exepxqysT1(RunStatusType P_0, IAGVParameter P_1, double P_2)
	{
		double handleAngle = 0.0;
		if (hC1ph0JQUj != null)
		{
			handleAngle = hC1ph0JQUj.Radian;
		}
		double handleVelocity = 0.0;
		if (q8gpWphNYJ != null)
		{
			handleVelocity = q8gpWphNYJ.Velocity;
		}
		if (fAvp4dEnpR.SwitchSencerValue.HandleEnable != -1 && !fAvp4dEnpR.HandleEnable)
		{
			handleVelocity = 0.0;
		}
		StructMovingParameters result = new StructMovingParameters
		{
			AGVPosture = P_1.Posture,
			ArmPosture = P_1.ArmPosture,
			ArmButtom = P_1.ArmButtom,
			ArmTop = P_1.ArmTop,
			SteeringAngle = P_1.SteeringAngle,
			Velocity = P_1.Velocity,
			Length = P_1.Length,
			RunStatus = P_0,
			VelocityMax = P_2,
			HandleAngle = handleAngle,
			HandleVelocity = handleVelocity,
			BrakeStatus = fAvp4dEnpR.BrakeStatus,
			Brake = (TbFZOGtPvmCOORegdAb.LyipCpDQUf() || (Path != null && fAvp4dEnpR.LowLayerStop)),
			ForkStop = fAvp4dEnpR.LowLayerStop,
			AdaptiveMode = false,
			RelativeAdaptiveMode = uyPpvDG09J,
			OdoArmPosture = P_1.Odometer
		};
		if (uyPpvDG09J)
		{
			if (LiftPerceptionFunction.LiftPerception != null)
			{
				if (!LiftPerceptionFunction.LiftPerception.IsPerceptionResultValid())
				{
					result.RelativeAdaptiveMode = false;
					result.RelativeAdaptiveMask = "";
					uyPpvDG09J = false;
				}
				else
				{
					result.RelativeTargetPosture = new Posture(LiftPerceptionFunction.LiftPerception.RelativeEndPosture.X, LiftPerceptionFunction.LiftPerception.RelativeEndPosture.Y + z1hp1YPeQq, LiftPerceptionFunction.LiftPerception.RelativeEndPosture.Theata);
					result.RelativeAdaptiveMask = LiftPerceptionFunction.LiftPerception.DetectPostureMask;
					result.TargetPosture = LiftPerceptionFunction.LiftPerception.TargetOdoPosture.Value;
				}
				result.AdaptiveOffset = uADpswSFGj;
			}
			else
			{
				result.RelativeAdaptiveMode = false;
				result.RelativeAdaptiveMask = "";
				uyPpvDG09J = false;
			}
		}
		if (KIJpg2C7nI != null)
		{
			double handleLiftVelocity = ((KIJpg2C7nI.ForkChannel != ForkChannel.Z || Predefine.AGVType == AGVType.Carry || !(Math.Abs(KIJpg2C7nI.Velocity) > Predefine.NH9eMEIqNh().KUyiPyeNJH())) ? KIJpg2C7nI.Velocity : (Predefine.NH9eMEIqNh().KUyiPyeNJH() * (double)Math.Sign(KIJpg2C7nI.Velocity)));
			result.HandleForkChannel = KIJpg2C7nI.ForkChannel;
			result.HandleLiftVelocity = handleLiftVelocity;
		}
		if (FBhpYGsi4g != null)
		{
			if (FBhpYGsi4g.Functions.Contains("X"))
			{
				result.LiftPositionForX = FBhpYGsi4g.X;
			}
			if (FBhpYGsi4g.Functions.Contains("Y"))
			{
				result.LiftPositionForY = FBhpYGsi4g.Y;
			}
			if (FBhpYGsi4g.Functions.Contains("Z"))
			{
				result.LiftPositionForZ = FBhpYGsi4g.Z;
			}
			if (FBhpYGsi4g.Functions.Contains("C"))
			{
				result.LiftPositionForC = FBhpYGsi4g.C;
			}
			if (FBhpYGsi4g.Functions.Contains("P"))
			{
				result.LiftPositionForTilt = FBhpYGsi4g.P;
			}
		}
		return result;
	}
}
