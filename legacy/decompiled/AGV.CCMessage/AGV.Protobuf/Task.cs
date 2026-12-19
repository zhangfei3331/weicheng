using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace AGV.Protobuf;

public sealed class Task : IMessage<Task>, IMessage, IEquatable<Task>, IDeepCloneable<Task>
{
	private static readonly MessageParser<Task> _parser = new MessageParser<Task>(() => new Task());

	public const int TaskOperateTypeFieldNumber = 1;

	private int taskOperateType_;

	public const int TaskIdFieldNumber = 2;

	private long taskId_;

	public const int TaskTypeFieldNumber = 3;

	private int taskType_;

	public const int PathNoFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_pathNo_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> pathNo_ = new RepeatedField<int>();

	public const int CancelableFieldNumber = 5;

	private bool cancelable_;

	public const int SpecialInformationFieldNumber = 6;

	private static readonly MapField<string, string>.Codec _map_specialInformation_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 50u);

	private readonly MapField<string, string> specialInformation_ = new MapField<string, string>();

	public const int DescriptionFieldNumber = 7;

	private string description_ = "";

	public const int CtrlPathNoFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_ctrlPathNo_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> ctrlPathNo_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<Task> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CCReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TaskOperateType
	{
		get
		{
			return taskOperateType_;
		}
		set
		{
			taskOperateType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TaskId
	{
		get
		{
			return taskId_;
		}
		set
		{
			taskId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TaskType
	{
		get
		{
			return taskType_;
		}
		set
		{
			taskType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PathNo => pathNo_;

	[DebuggerNonUserCode]
	public bool Cancelable
	{
		get
		{
			return cancelable_;
		}
		set
		{
			cancelable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, string> SpecialInformation => specialInformation_;

	[DebuggerNonUserCode]
	public string Description
	{
		get
		{
			return description_;
		}
		set
		{
			description_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CtrlPathNo => ctrlPathNo_;

	[DebuggerNonUserCode]
	public Task()
	{
	}

	[DebuggerNonUserCode]
	public Task(Task other)
		: this()
	{
		taskOperateType_ = other.taskOperateType_;
		taskId_ = other.taskId_;
		taskType_ = other.taskType_;
		pathNo_ = other.pathNo_.Clone();
		cancelable_ = other.cancelable_;
		specialInformation_ = other.specialInformation_.Clone();
		description_ = other.description_;
		ctrlPathNo_ = other.ctrlPathNo_.Clone();
	}

	[DebuggerNonUserCode]
	public Task Clone()
	{
		return new Task(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as Task);
	}

	[DebuggerNonUserCode]
	public bool Equals(Task other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TaskOperateType != other.TaskOperateType)
		{
			return false;
		}
		if (TaskId != other.TaskId)
		{
			return false;
		}
		if (TaskType != other.TaskType)
		{
			return false;
		}
		if (!pathNo_.Equals(other.pathNo_))
		{
			return false;
		}
		if (Cancelable != other.Cancelable)
		{
			return false;
		}
		if (!SpecialInformation.Equals(other.SpecialInformation))
		{
			return false;
		}
		if (Description != other.Description)
		{
			return false;
		}
		if (!ctrlPathNo_.Equals(other.ctrlPathNo_))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TaskOperateType != 0)
		{
			num ^= TaskOperateType.GetHashCode();
		}
		if (TaskId != 0L)
		{
			num ^= TaskId.GetHashCode();
		}
		if (TaskType != 0)
		{
			num ^= TaskType.GetHashCode();
		}
		num ^= pathNo_.GetHashCode();
		if (Cancelable)
		{
			num ^= Cancelable.GetHashCode();
		}
		num ^= SpecialInformation.GetHashCode();
		if (Description.Length != 0)
		{
			num ^= Description.GetHashCode();
		}
		return num ^ ctrlPathNo_.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		if (TaskOperateType != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TaskOperateType);
		}
		if (TaskId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(TaskId);
		}
		if (TaskType != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(TaskType);
		}
		pathNo_.WriteTo(output, _repeated_pathNo_codec);
		if (Cancelable)
		{
			output.WriteRawTag(40);
			output.WriteBool(Cancelable);
		}
		specialInformation_.WriteTo(output, _map_specialInformation_codec);
		if (Description.Length != 0)
		{
			output.WriteRawTag(58);
			output.WriteString(Description);
		}
		ctrlPathNo_.WriteTo(output, _repeated_ctrlPathNo_codec);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TaskOperateType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskOperateType);
		}
		if (TaskId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TaskId);
		}
		if (TaskType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskType);
		}
		num += pathNo_.CalculateSize(_repeated_pathNo_codec);
		if (Cancelable)
		{
			num += 2;
		}
		num += specialInformation_.CalculateSize(_map_specialInformation_codec);
		if (Description.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Description);
		}
		return num + ctrlPathNo_.CalculateSize(_repeated_ctrlPathNo_codec);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Task other)
	{
		if (other != null)
		{
			if (other.TaskOperateType != 0)
			{
				TaskOperateType = other.TaskOperateType;
			}
			if (other.TaskId != 0L)
			{
				TaskId = other.TaskId;
			}
			if (other.TaskType != 0)
			{
				TaskType = other.TaskType;
			}
			pathNo_.Add(other.pathNo_);
			if (other.Cancelable)
			{
				Cancelable = other.Cancelable;
			}
			specialInformation_.Add(other.specialInformation_);
			if (other.Description.Length != 0)
			{
				Description = other.Description;
			}
			ctrlPathNo_.Add(other.ctrlPathNo_);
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
				TaskOperateType = input.ReadInt32();
				break;
			case 16u:
				TaskId = input.ReadInt64();
				break;
			case 24u:
				TaskType = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				pathNo_.AddEntriesFrom(input, _repeated_pathNo_codec);
				break;
			case 40u:
				Cancelable = input.ReadBool();
				break;
			case 50u:
				specialInformation_.AddEntriesFrom(input, _map_specialInformation_codec);
				break;
			case 58u:
				Description = input.ReadString();
				break;
			case 64u:
			case 66u:
				ctrlPathNo_.AddEntriesFrom(input, _repeated_ctrlPathNo_codec);
				break;
			}
		}
	}
}
