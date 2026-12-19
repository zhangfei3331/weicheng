using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace AGV.Protobuf;

public sealed class EventReport : IMessage<EventReport>, IMessage, IEquatable<EventReport>, IDeepCloneable<EventReport>
{
	private static readonly MessageParser<EventReport> _parser = new MessageParser<EventReport>(() => new EventReport());

	public const int CodeFieldNumber = 1;

	private int code_;

	public const int StateFieldNumber = 2;

	private int state_;

	public const int TimeFieldNumber = 3;

	private long time_;

	public const int DetailFieldNumber = 4;

	private string detail_ = "";

	public const int EndTimeFieldNumber = 5;

	private long endTime_;

	public const int EventIdFieldNumber = 6;

	private string eventId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<EventReport> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CCReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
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
	public string Detail
	{
		get
		{
			return detail_;
		}
		set
		{
			detail_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EventId
	{
		get
		{
			return eventId_;
		}
		set
		{
			eventId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public EventReport()
	{
	}

	[DebuggerNonUserCode]
	public EventReport(EventReport other)
		: this()
	{
		code_ = other.code_;
		state_ = other.state_;
		time_ = other.time_;
		detail_ = other.detail_;
		endTime_ = other.endTime_;
		eventId_ = other.eventId_;
	}

	[DebuggerNonUserCode]
	public EventReport Clone()
	{
		return new EventReport(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as EventReport);
	}

	[DebuggerNonUserCode]
	public bool Equals(EventReport other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (Detail != other.Detail)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (EventId != other.EventId)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Code != 0)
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
		if (Detail.Length != 0)
		{
			num ^= Detail.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (EventId.Length != 0)
		{
			num ^= EventId.GetHashCode();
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
		if (Code != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Code);
		}
		if (State != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(State);
		}
		if (Time != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(Time);
		}
		if (Detail.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(Detail);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(EndTime);
		}
		if (EventId.Length != 0)
		{
			output.WriteRawTag(50);
			output.WriteString(EventId);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Code != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Code);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		if (Detail.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Detail);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (EventId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EventId);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EventReport other)
	{
		if (other != null)
		{
			if (other.Code != 0)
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
			if (other.Detail.Length != 0)
			{
				Detail = other.Detail;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.EventId.Length != 0)
			{
				EventId = other.EventId;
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
				Code = input.ReadInt32();
				break;
			case 16u:
				State = input.ReadInt32();
				break;
			case 24u:
				Time = input.ReadInt64();
				break;
			case 34u:
				Detail = input.ReadString();
				break;
			case 40u:
				EndTime = input.ReadInt64();
				break;
			case 50u:
				EventId = input.ReadString();
				break;
			}
		}
	}
}
