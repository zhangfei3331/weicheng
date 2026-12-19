using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace AGV.Protobuf;

public sealed class CCDown : IMessage<CCDown>, IMessage, IEquatable<CCDown>, IDeepCloneable<CCDown>
{
	private static readonly MessageParser<CCDown> _parser = new MessageParser<CCDown>(() => new CCDown());

	public const int ReplyIndexFieldNumber = 1;

	private int replyIndex_;

	public const int MaxVelocityFieldNumber = 2;

	private float maxVelocity_;

	public const int ControlRegionIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_controlRegionId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> controlRegionId_ = new RepeatedField<int>();

	public const int ServerTimeFieldNumber = 4;

	private long serverTime_;

	public const int ReplyEventIdFieldNumber = 5;

	private string replyEventId_ = "";

	public const int ReportTaskIdFieldNumber = 16;

	private long reportTaskId_;

	public const int ReportTaskStatusFieldNumber = 17;

	private int reportTaskStatus_;

	public const int TaskFieldNumber = 18;

	private static readonly FieldCodec<Task> _repeated_task_codec = FieldCodec.ForMessage(146u, AGV.Protobuf.Task.Parser);

	private readonly RepeatedField<Task> task_ = new RepeatedField<Task>();

	public const int EnventIdFieldNumber = 25;

	private long enventId_;

	public const int EnventStateFieldNumber = 26;

	private int enventState_;

	public const int EnventCodeFieldNumber = 27;

	private int enventCode_;

	public const int EnventTimeFieldNumber = 28;

	private long enventTime_;

	[DebuggerNonUserCode]
	public static MessageParser<CCDown> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CCReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ReplyIndex
	{
		get
		{
			return replyIndex_;
		}
		set
		{
			replyIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float MaxVelocity
	{
		get
		{
			return maxVelocity_;
		}
		set
		{
			maxVelocity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ControlRegionId => controlRegionId_;

	[DebuggerNonUserCode]
	public long ServerTime
	{
		get
		{
			return serverTime_;
		}
		set
		{
			serverTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ReplyEventId
	{
		get
		{
			return replyEventId_;
		}
		set
		{
			replyEventId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long ReportTaskId
	{
		get
		{
			return reportTaskId_;
		}
		set
		{
			reportTaskId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReportTaskStatus
	{
		get
		{
			return reportTaskStatus_;
		}
		set
		{
			reportTaskStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Task> Task => task_;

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
	public int EnventState
	{
		get
		{
			return enventState_;
		}
		set
		{
			enventState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnventCode
	{
		get
		{
			return enventCode_;
		}
		set
		{
			enventCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EnventTime
	{
		get
		{
			return enventTime_;
		}
		set
		{
			enventTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CCDown()
	{
	}

	[DebuggerNonUserCode]
	public CCDown(CCDown other)
		: this()
	{
		replyIndex_ = other.replyIndex_;
		maxVelocity_ = other.maxVelocity_;
		controlRegionId_ = other.controlRegionId_.Clone();
		serverTime_ = other.serverTime_;
		replyEventId_ = other.replyEventId_;
		reportTaskId_ = other.reportTaskId_;
		reportTaskStatus_ = other.reportTaskStatus_;
		task_ = other.task_.Clone();
		enventId_ = other.enventId_;
		enventState_ = other.enventState_;
		enventCode_ = other.enventCode_;
		enventTime_ = other.enventTime_;
	}

	[DebuggerNonUserCode]
	public CCDown Clone()
	{
		return new CCDown(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CCDown);
	}

	[DebuggerNonUserCode]
	public bool Equals(CCDown other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ReplyIndex != other.ReplyIndex)
		{
			return false;
		}
		if (MaxVelocity != other.MaxVelocity)
		{
			return false;
		}
		if (!controlRegionId_.Equals(other.controlRegionId_))
		{
			return false;
		}
		if (ServerTime != other.ServerTime)
		{
			return false;
		}
		if (ReplyEventId != other.ReplyEventId)
		{
			return false;
		}
		if (ReportTaskId != other.ReportTaskId)
		{
			return false;
		}
		if (ReportTaskStatus != other.ReportTaskStatus)
		{
			return false;
		}
		if (!task_.Equals(other.task_))
		{
			return false;
		}
		if (EnventId != other.EnventId)
		{
			return false;
		}
		if (EnventState != other.EnventState)
		{
			return false;
		}
		if (EnventCode != other.EnventCode)
		{
			return false;
		}
		if (EnventTime != other.EnventTime)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ReplyIndex != 0)
		{
			num ^= ReplyIndex.GetHashCode();
		}
		if (MaxVelocity != 0f)
		{
			num ^= MaxVelocity.GetHashCode();
		}
		num ^= controlRegionId_.GetHashCode();
		if (ServerTime != 0L)
		{
			num ^= ServerTime.GetHashCode();
		}
		if (ReplyEventId.Length != 0)
		{
			num ^= ReplyEventId.GetHashCode();
		}
		if (ReportTaskId != 0L)
		{
			num ^= ReportTaskId.GetHashCode();
		}
		if (ReportTaskStatus != 0)
		{
			num ^= ReportTaskStatus.GetHashCode();
		}
		num ^= task_.GetHashCode();
		if (EnventId != 0L)
		{
			num ^= EnventId.GetHashCode();
		}
		if (EnventState != 0)
		{
			num ^= EnventState.GetHashCode();
		}
		if (EnventCode != 0)
		{
			num ^= EnventCode.GetHashCode();
		}
		if (EnventTime != 0L)
		{
			num ^= EnventTime.GetHashCode();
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
		if (ReplyIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ReplyIndex);
		}
		if (MaxVelocity != 0f)
		{
			output.WriteRawTag(21);
			output.WriteFloat(MaxVelocity);
		}
		controlRegionId_.WriteTo(output, _repeated_controlRegionId_codec);
		if (ServerTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(ServerTime);
		}
		if (ReplyEventId.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(ReplyEventId);
		}
		if (ReportTaskId != 0L)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt64(ReportTaskId);
		}
		if (ReportTaskStatus != 0)
		{
			output.WriteRawTag(136, 1);
			output.WriteInt32(ReportTaskStatus);
		}
		task_.WriteTo(output, _repeated_task_codec);
		if (EnventId != 0L)
		{
			output.WriteRawTag(200, 1);
			output.WriteInt64(EnventId);
		}
		if (EnventState != 0)
		{
			output.WriteRawTag(208, 1);
			output.WriteInt32(EnventState);
		}
		if (EnventCode != 0)
		{
			output.WriteRawTag(216, 1);
			output.WriteInt32(EnventCode);
		}
		if (EnventTime != 0L)
		{
			output.WriteRawTag(224, 1);
			output.WriteInt64(EnventTime);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ReplyIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplyIndex);
		}
		if (MaxVelocity != 0f)
		{
			num += 5;
		}
		num += controlRegionId_.CalculateSize(_repeated_controlRegionId_codec);
		if (ServerTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerTime);
		}
		if (ReplyEventId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReplyEventId);
		}
		if (ReportTaskId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(ReportTaskId);
		}
		if (ReportTaskStatus != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ReportTaskStatus);
		}
		num += task_.CalculateSize(_repeated_task_codec);
		if (EnventId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(EnventId);
		}
		if (EnventState != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EnventState);
		}
		if (EnventCode != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EnventCode);
		}
		if (EnventTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(EnventTime);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CCDown other)
	{
		if (other != null)
		{
			if (other.ReplyIndex != 0)
			{
				ReplyIndex = other.ReplyIndex;
			}
			if (other.MaxVelocity != 0f)
			{
				MaxVelocity = other.MaxVelocity;
			}
			controlRegionId_.Add(other.controlRegionId_);
			if (other.ServerTime != 0L)
			{
				ServerTime = other.ServerTime;
			}
			if (other.ReplyEventId.Length != 0)
			{
				ReplyEventId = other.ReplyEventId;
			}
			if (other.ReportTaskId != 0L)
			{
				ReportTaskId = other.ReportTaskId;
			}
			if (other.ReportTaskStatus != 0)
			{
				ReportTaskStatus = other.ReportTaskStatus;
			}
			task_.Add(other.task_);
			if (other.EnventId != 0L)
			{
				EnventId = other.EnventId;
			}
			if (other.EnventState != 0)
			{
				EnventState = other.EnventState;
			}
			if (other.EnventCode != 0)
			{
				EnventCode = other.EnventCode;
			}
			if (other.EnventTime != 0L)
			{
				EnventTime = other.EnventTime;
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
				ReplyIndex = input.ReadInt32();
				break;
			case 21u:
				MaxVelocity = input.ReadFloat();
				break;
			case 24u:
			case 26u:
				controlRegionId_.AddEntriesFrom(input, _repeated_controlRegionId_codec);
				break;
			case 32u:
				ServerTime = input.ReadInt64();
				break;
			case 42u:
				ReplyEventId = input.ReadString();
				break;
			case 128u:
				ReportTaskId = input.ReadInt64();
				break;
			case 136u:
				ReportTaskStatus = input.ReadInt32();
				break;
			case 146u:
				task_.AddEntriesFrom(input, _repeated_task_codec);
				break;
			case 200u:
				EnventId = input.ReadInt64();
				break;
			case 208u:
				EnventState = input.ReadInt32();
				break;
			case 216u:
				EnventCode = input.ReadInt32();
				break;
			case 224u:
				EnventTime = input.ReadInt64();
				break;
			}
		}
	}
}
