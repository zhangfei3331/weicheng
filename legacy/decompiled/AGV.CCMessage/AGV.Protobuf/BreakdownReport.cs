using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace AGV.Protobuf;

public sealed class BreakdownReport : IMessage<BreakdownReport>, IMessage, IEquatable<BreakdownReport>, IDeepCloneable<BreakdownReport>
{
	private static readonly MessageParser<BreakdownReport> _parser = new MessageParser<BreakdownReport>(() => new BreakdownReport());

	public const int EnventIdFieldNumber = 1;

	private long enventId_;

	public const int CodeFieldNumber = 2;

	private string code_ = "";

	public const int StateFieldNumber = 3;

	private int state_;

	public const int TimeFieldNumber = 4;

	private long time_;

	[DebuggerNonUserCode]
	public static MessageParser<BreakdownReport> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CCReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long EnventId
	{
		get
		{
			return enventId_;
		}
		set
		{
			enventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Time
	{
		get
		{
			return time_;
		}
		set
		{
			time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BreakdownReport()
	{
	}

	[DebuggerNonUserCode]
	public BreakdownReport(BreakdownReport other)
		: this()
	{
		enventId_ = other.enventId_;
		code_ = other.code_;
		state_ = other.state_;
		time_ = other.time_;
	}

	[DebuggerNonUserCode]
	public BreakdownReport Clone()
	{
		return new BreakdownReport(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as BreakdownReport);
	}

	[DebuggerNonUserCode]
	public bool Equals(BreakdownReport other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EnventId != other.EnventId)
		{
			return false;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (Time != other.Time)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EnventId != 0L)
		{
			num ^= EnventId.GetHashCode();
		}
		if (Code.Length != 0)
		{
			num ^= Code.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		if (EnventId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(EnventId);
		}
		if (Code.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Code);
		}
		if (State != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(State);
		}
		if (Time != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(Time);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EnventId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EnventId);
		}
		if (Code.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Code);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BreakdownReport other)
	{
		if (other != null)
		{
			if (other.EnventId != 0L)
			{
				EnventId = other.EnventId;
			}
			if (other.Code.Length != 0)
			{
				Code = other.Code;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.Time != 0L)
			{
				Time = other.Time;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				input.SkipLastField();
				break;
			case 8u:
				EnventId = input.ReadInt64();
				break;
			case 18u:
				Code = input.ReadString();
				break;
			case 24u:
				State = input.ReadInt32();
				break;
			case 32u:
				Time = input.ReadInt64();
				break;
			}
		}
	}
}
