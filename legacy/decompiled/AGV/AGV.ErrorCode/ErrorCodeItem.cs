using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using AGV.Actuator;
using AGV.Breakdowns;
using hNVhfoNY7cpAMwaF6Si;
using iKo4cQtDCJERC6afmTp;

namespace AGV.ErrorCode;

public class ErrorCodeItem
{
	[XmlAttribute]
	public string Name;

	[XmlAttribute]
	public string ErrorCode;

	[XmlAttribute]
	public string Information;

	[XmlElement(ElementName = "Output", IsNullable = true)]
	public List<OutputCode> Outputs;

	[XmlAttribute]
	public Emergency ErrorLevel;

	[XmlIgnore]
	private IEnumerable<OutputCode> OBBmiee19T;

	[XmlIgnore]
	public int Code
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Convert.ToInt32(ErrorCode, 16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IBreakdown CreateBreakdown()
	{
		if (ErrorLevel != Emergency.Unknown)
		{
			return new Breakdown(Code, ErrorLevel, Information);
		}
		return new Breakdown(Code, syZerytofnxIMotwmWY.STamAlNruF(Code), Information);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<OutputCode> GetOutputs()
	{
		if (OBBmiee19T == null)
		{
			OBBmiee19T = OverwriteIfExist(DefaultOutput(), Outputs);
		}
		return OBBmiee19T;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<OutputCode> DefaultOutput()
	{
		return new List<OutputCode>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<OutputCode> OverwriteIfExist(IEnumerable<OutputCode> defaults, IEnumerable<OutputCode> customized)
	{
		return new List<OutputCode>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ErrorCodeItem()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
