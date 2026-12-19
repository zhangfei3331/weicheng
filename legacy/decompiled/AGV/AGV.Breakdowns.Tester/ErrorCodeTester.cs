using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.ErrorCode;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class ErrorCodeTester : BreakdownTester
{
	[CompilerGenerated]
	private int N54GuQOTgf;

	private int Sd3GcbZr0u;

	[XmlIgnore]
	protected IEnumerable<AGV.Sensor.ErrorCode> error_code;

	[XmlAttribute]
	public int SkipCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return N54GuQOTgf;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			N54GuQOTgf = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ErrorCodeTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		SkipCount = 50;
		error_code = AGV.Sensor.SencerManager.Manager.Devices.OfType<AGV.Sensor.ErrorCode>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (error_code.Count() == 0)
		{
			return null;
		}
		if (error_code == null)
		{
			return null;
		}
		if (Sd3GcbZr0u < SkipCount)
		{
			Sd3GcbZr0u++;
			return null;
		}
		foreach (AGV.Sensor.ErrorCode item in error_code)
		{
			IBreakdown breakdown = ErrorCodeDictionary.Dictionary.LookUp(item.Number);
			if (breakdown != null)
			{
				return breakdown;
			}
		}
		return null;
	}
}
