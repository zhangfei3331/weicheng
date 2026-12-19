using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ExdH0YjEWlhtWMuY6m;

namespace AGV.OutputControl;

public static class OutputControlFactory
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public string name;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass1_0()
		{
			K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CCreateObjectByClass_003Eb__0(Type item)
		{
			return item.Name == name;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IOutputControl Create()
	{
		return new DefaultOutputDevice();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static object aeYtoX87Jc(string P_0)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals2.name = P_0;
		return typeof(OutputControlFactory).Assembly.GetTypes().First([MethodImpl(MethodImplOptions.NoInlining)] (Type item) =>
		{
			return item.Name == CS_0024_003C_003E8__locals2.name;
		}).GetConstructor(new Type[0])
			.Invoke(new object[0]);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void OnKeyPressDown(this IOutputControl outputControl, Key key)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		if ((int)key == 13)
		{
			outputControl.Reset();
			return;
		}
		if ((int)key == 44)
		{
			outputControl.SteeringControl += 10;
		}
		if ((int)key == 47)
		{
			outputControl.SteeringControl -= 10;
		}
		if ((int)key == 66)
		{
			outputControl.VelocityControl -= 10;
		}
		if ((int)key == 62)
		{
			outputControl.VelocityControl += 10;
		}
		if ((int)key == 60)
		{
			outputControl.SteeringControl = outputControl.Middle;
		}
		if ((int)key == 48)
		{
			outputControl.VelocityControl = outputControl.MoveStill;
		}
	}
}
