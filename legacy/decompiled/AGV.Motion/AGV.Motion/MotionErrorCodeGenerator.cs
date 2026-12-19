using System.Runtime.CompilerServices;
using cJxwT5Abi5ieaPFhYb;

namespace AGV.Motion;

public class MotionErrorCodeGenerator
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GenerateErrorCode(ErrorCodeLevel level, MotionAxis module, MotorErrorType type)
	{
		int result = 0x6000000 | ((int)level << 20) | ((int)module << 8) | (int)type;
		Logger.LogAGVInformation("运动控制,错误,错误码", level, module, type);
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MotorErrorType GetMotorErrorType(int error_code)
	{
		return (MotorErrorType)(error_code & 0xFF);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static MotionAxis GetAxis(int error_code)
	{
		return (MotionAxis)((error_code >> 8) & 0xFF);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static ErrorCodeLevel GetErrorCodeLevel(int error_code)
	{
		return (ErrorCodeLevel)((error_code >> 20) & 0xF);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GetHigherLeverErrorCode(int left_value, int right_value)
	{
		ErrorCodeLevel errorCodeLevel = GetErrorCodeLevel(left_value);
		int errorCodeLevel2 = (int)GetErrorCodeLevel(right_value);
		if ((int)errorCodeLevel < errorCodeLevel2)
		{
			return right_value;
		}
		return left_value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MotionErrorCodeGenerator()
	{
		VGBw0HDkD6ecRxNgrT.hvjQP7pzY71jm();
		base._002Ector();
	}
}
