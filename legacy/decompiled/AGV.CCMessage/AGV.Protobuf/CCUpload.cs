using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace AGV.Protobuf;

public sealed class CCUpload : IMessage<CCUpload>, IMessage, IEquatable<CCUpload>, IDeepCloneable<CCUpload>
{
	private static readonly MessageParser<CCUpload> _parser = new MessageParser<CCUpload>(() => new CCUpload());

	public const int MessageIndexFieldNumber = 1;

	private int messageIndex_;

	public const int AGVIdFieldNumber = 2;

	private string aGVId_ = "";

	public const int XFieldNumber = 3;

	private double x_;

	public const int YFieldNumber = 4;

	private double y_;

	public const int TheataFieldNumber = 5;

	private double theata_;

	public const int ConfidencyFieldNumber = 6;

	private float confidency_;

	public const int DistrictFieldNumber = 7;

	private string district_ = "";

	public const int VelocityFieldNumber = 8;

	private float velocity_;

	public const int BatteryFieldNumber = 9;

	private float battery_;

	public const int RunStatusTypeFieldNumber = 10;

	private int runStatusType_;

	public const int ControlRegionIdFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_controlRegionId_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> controlRegionId_ = new RepeatedField<int>();

	public const int IsLowBatteryFieldNumber = 12;

	private bool isLowBattery_;

	public const int StateOfStopFieldNumber = 13;

	private int stateOfStop_;

	public const int IsChargingFieldNumber = 14;

	private bool isCharging_;

	public const int CurrentTaskIdFieldNumber = 15;

	private long currentTaskId_;

	public const int ReportTaskIdFieldNumber = 16;

	private long reportTaskId_;

	public const int ReportTaskStatusFieldNumber = 17;

	private int reportTaskStatus_;

	public const int ReportTaskStringFieldNumber = 18;

	private static readonly MapField<string, string>.Codec _map_reportTaskString_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 146u);

	private readonly MapField<string, string> reportTaskString_ = new MapField<string, string>();

	public const int LiftZFieldNumber = 25;

	private float liftZ_;

	public const int LiftXFieldNumber = 26;

	private float liftX_;

	public const int LiftYFieldNumber = 27;

	private float liftY_;

	public const int LiftTFieldNumber = 28;

	private float liftT_;

	public const int BreakdownsFieldNumber = 30;

	private static readonly FieldCodec<BreakdownReport> _repeated_breakdowns_codec = FieldCodec.ForMessage(242u, BreakdownReport.Parser);

	private readonly RepeatedField<BreakdownReport> breakdowns_ = new RepeatedField<BreakdownReport>();

	public const int EventReportFieldNumber = 31;

	private EventReport eventReport_;

	public const int MarkerMessageIndexFieldNumber = 35;

	private int markerMessageIndex_;

	public const int DetectedMarkerIdFieldNumber = 36;

	private static readonly FieldCodec<int> _repeated_detectedMarkerId_codec = FieldCodec.ForInt32(290u);

	private readonly RepeatedField<int> detectedMarkerId_ = new RepeatedField<int>();

	public const int LostMarkerIdFieldNumber = 37;

	private static readonly FieldCodec<int> _repeated_lostMarkerId_codec = FieldCodec.ForInt32(298u);

	private readonly RepeatedField<int> lostMarkerId_ = new RepeatedField<int>();

	public const int CtrlPathNoFieldNumber = 38;

	private static readonly FieldCodec<int> _repeated_ctrlPathNo_codec = FieldCodec.ForInt32(306u);

	private readonly RepeatedField<int> ctrlPathNo_ = new RepeatedField<int>();

	public const int ErrorCodeFieldNumber = 39;

	private static readonly FieldCodec<int> _repeated_errorCode_codec = FieldCodec.ForInt32(314u);

	private readonly RepeatedField<int> errorCode_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CCUpload> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CCReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MessageIndex
	{
		get
		{
			return messageIndex_;
		}
		set
		{
			messageIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AGVId
	{
		get
		{
			return aGVId_;
		}
		set
		{
			aGVId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double X
	{
		get
		{
			return x_;
		}
		set
		{
			x_ = value;
		}
	}

	[DebuggerNonUserCode]
	public double Y
	{
		get
		{
			return y_;
		}
		set
		{
			y_ = value;
		}
	}

	[DebuggerNonUserCode]
	public double Theata
	{
		get
		{
			return theata_;
		}
		set
		{
			theata_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Confidency
	{
		get
		{
			return confidency_;
		}
		set
		{
			confidency_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string District
	{
		get
		{
			return district_;
		}
		set
		{
			district_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public float Velocity
	{
		get
		{
			return velocity_;
		}
		set
		{
			velocity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float Battery
	{
		get
		{
			return battery_;
		}
		set
		{
			battery_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RunStatusType
	{
		get
		{
			return runStatusType_;
		}
		set
		{
			runStatusType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ControlRegionId => controlRegionId_;

	[DebuggerNonUserCode]
	public bool IsLowBattery
	{
		get
		{
			return isLowBattery_;
		}
		set
		{
			isLowBattery_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StateOfStop
	{
		get
		{
			return stateOfStop_;
		}
		set
		{
			stateOfStop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCharging
	{
		get
		{
			return isCharging_;
		}
		set
		{
			isCharging_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CurrentTaskId
	{
		get
		{
			return currentTaskId_;
		}
		set
		{
			currentTaskId_ = value;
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
	public MapField<string, string> ReportTaskString => reportTaskString_;

	[DebuggerNonUserCode]
	public float LiftZ
	{
		get
		{
			return liftZ_;
		}
		set
		{
			liftZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float LiftX
	{
		get
		{
			return liftX_;
		}
		set
		{
			liftX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float LiftY
	{
		get
		{
			return liftY_;
		}
		set
		{
			liftY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float LiftT
	{
		get
		{
			return liftT_;
		}
		set
		{
			liftT_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BreakdownReport> Breakdowns => breakdowns_;

	[DebuggerNonUserCode]
	public EventReport EventReport
	{
		get
		{
			return eventReport_;
		}
		set
		{
			eventReport_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MarkerMessageIndex
	{
		get
		{
			return markerMessageIndex_;
		}
		set
		{
			markerMessageIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DetectedMarkerId => detectedMarkerId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LostMarkerId => lostMarkerId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CtrlPathNo => ctrlPathNo_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ErrorCode => errorCode_;

	[DebuggerNonUserCode]
	public CCUpload()
	{
	}

	[DebuggerNonUserCode]
	public CCUpload(CCUpload other)
		: this()
	{
		messageIndex_ = other.messageIndex_;
		aGVId_ = other.aGVId_;
		x_ = other.x_;
		y_ = other.y_;
		theata_ = other.theata_;
		confidency_ = other.confidency_;
		district_ = other.district_;
		velocity_ = other.velocity_;
		battery_ = other.battery_;
		runStatusType_ = other.runStatusType_;
		controlRegionId_ = other.controlRegionId_.Clone();
		isLowBattery_ = other.isLowBattery_;
		stateOfStop_ = other.stateOfStop_;
		isCharging_ = other.isCharging_;
		currentTaskId_ = other.currentTaskId_;
		reportTaskId_ = other.reportTaskId_;
		reportTaskStatus_ = other.reportTaskStatus_;
		reportTaskString_ = other.reportTaskString_.Clone();
		liftZ_ = other.liftZ_;
		liftX_ = other.liftX_;
		liftY_ = other.liftY_;
		liftT_ = other.liftT_;
		breakdowns_ = other.breakdowns_.Clone();
		EventReport = ((other.eventReport_ != null) ? other.EventReport.Clone() : null);
		markerMessageIndex_ = other.markerMessageIndex_;
		detectedMarkerId_ = other.detectedMarkerId_.Clone();
		lostMarkerId_ = other.lostMarkerId_.Clone();
		ctrlPathNo_ = other.ctrlPathNo_.Clone();
		errorCode_ = other.errorCode_.Clone();
	}

	[DebuggerNonUserCode]
	public CCUpload Clone()
	{
		return new CCUpload(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CCUpload);
	}

	[DebuggerNonUserCode]
	public bool Equals(CCUpload other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MessageIndex != other.MessageIndex)
		{
			return false;
		}
		if (AGVId != other.AGVId)
		{
			return false;
		}
		if (X != other.X)
		{
			return false;
		}
		if (Y != other.Y)
		{
			return false;
		}
		if (Theata != other.Theata)
		{
			return false;
		}
		if (Confidency != other.Confidency)
		{
			return false;
		}
		if (District != other.District)
		{
			return false;
		}
		if (Velocity != other.Velocity)
		{
			return false;
		}
		if (Battery != other.Battery)
		{
			return false;
		}
		if (RunStatusType != other.RunStatusType)
		{
			return false;
		}
		if (!controlRegionId_.Equals(other.controlRegionId_))
		{
			return false;
		}
		if (IsLowBattery != other.IsLowBattery)
		{
			return false;
		}
		if (StateOfStop != other.StateOfStop)
		{
			return false;
		}
		if (IsCharging != other.IsCharging)
		{
			return false;
		}
		if (CurrentTaskId != other.CurrentTaskId)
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
		if (!ReportTaskString.Equals(other.ReportTaskString))
		{
			return false;
		}
		if (LiftZ != other.LiftZ)
		{
			return false;
		}
		if (LiftX != other.LiftX)
		{
			return false;
		}
		if (LiftY != other.LiftY)
		{
			return false;
		}
		if (LiftT != other.LiftT)
		{
			return false;
		}
		if (!breakdowns_.Equals(other.breakdowns_))
		{
			return false;
		}
		if (!object.Equals(EventReport, other.EventReport))
		{
			return false;
		}
		if (MarkerMessageIndex != other.MarkerMessageIndex)
		{
			return false;
		}
		if (!detectedMarkerId_.Equals(other.detectedMarkerId_))
		{
			return false;
		}
		if (!lostMarkerId_.Equals(other.lostMarkerId_))
		{
			return false;
		}
		if (!ctrlPathNo_.Equals(other.ctrlPathNo_))
		{
			return false;
		}
		if (!errorCode_.Equals(other.errorCode_))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MessageIndex != 0)
		{
			num ^= MessageIndex.GetHashCode();
		}
		if (AGVId.Length != 0)
		{
			num ^= AGVId.GetHashCode();
		}
		if (X != 0.0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0.0)
		{
			num ^= Y.GetHashCode();
		}
		if (Theata != 0.0)
		{
			num ^= Theata.GetHashCode();
		}
		if (Confidency != 0f)
		{
			num ^= Confidency.GetHashCode();
		}
		if (District.Length != 0)
		{
			num ^= District.GetHashCode();
		}
		if (Velocity != 0f)
		{
			num ^= Velocity.GetHashCode();
		}
		if (Battery != 0f)
		{
			num ^= Battery.GetHashCode();
		}
		if (RunStatusType != 0)
		{
			num ^= RunStatusType.GetHashCode();
		}
		num ^= controlRegionId_.GetHashCode();
		if (IsLowBattery)
		{
			num ^= IsLowBattery.GetHashCode();
		}
		if (StateOfStop != 0)
		{
			num ^= StateOfStop.GetHashCode();
		}
		if (IsCharging)
		{
			num ^= IsCharging.GetHashCode();
		}
		if (CurrentTaskId != 0L)
		{
			num ^= CurrentTaskId.GetHashCode();
		}
		if (ReportTaskId != 0L)
		{
			num ^= ReportTaskId.GetHashCode();
		}
		if (ReportTaskStatus != 0)
		{
			num ^= ReportTaskStatus.GetHashCode();
		}
		num ^= ReportTaskString.GetHashCode();
		if (LiftZ != 0f)
		{
			num ^= LiftZ.GetHashCode();
		}
		if (LiftX != 0f)
		{
			num ^= LiftX.GetHashCode();
		}
		if (LiftY != 0f)
		{
			num ^= LiftY.GetHashCode();
		}
		if (LiftT != 0f)
		{
			num ^= LiftT.GetHashCode();
		}
		num ^= breakdowns_.GetHashCode();
		if (eventReport_ != null)
		{
			num ^= EventReport.GetHashCode();
		}
		if (MarkerMessageIndex != 0)
		{
			num ^= MarkerMessageIndex.GetHashCode();
		}
		num ^= detectedMarkerId_.GetHashCode();
		num ^= lostMarkerId_.GetHashCode();
		num ^= ctrlPathNo_.GetHashCode();
		return num ^ errorCode_.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		if (MessageIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(MessageIndex);
		}
		if (AGVId.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(AGVId);
		}
		if (X != 0.0)
		{
			output.WriteRawTag(25);
			output.WriteDouble(X);
		}
		if (Y != 0.0)
		{
			output.WriteRawTag(33);
			output.WriteDouble(Y);
		}
		if (Theata != 0.0)
		{
			output.WriteRawTag(41);
			output.WriteDouble(Theata);
		}
		if (Confidency != 0f)
		{
			output.WriteRawTag(53);
			output.WriteFloat(Confidency);
		}
		if (District.Length != 0)
		{
			output.WriteRawTag(58);
			output.WriteString(District);
		}
		if (Velocity != 0f)
		{
			output.WriteRawTag(69);
			output.WriteFloat(Velocity);
		}
		if (Battery != 0f)
		{
			output.WriteRawTag(77);
			output.WriteFloat(Battery);
		}
		if (RunStatusType != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(RunStatusType);
		}
		controlRegionId_.WriteTo(output, _repeated_controlRegionId_codec);
		if (IsLowBattery)
		{
			output.WriteRawTag(96);
			output.WriteBool(IsLowBattery);
		}
		if (StateOfStop != 0)
		{
			output.WriteRawTag(104);
			output.WriteInt32(StateOfStop);
		}
		if (IsCharging)
		{
			output.WriteRawTag(112);
			output.WriteBool(IsCharging);
		}
		if (CurrentTaskId != 0L)
		{
			output.WriteRawTag(120);
			output.WriteInt64(CurrentTaskId);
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
		reportTaskString_.WriteTo(output, _map_reportTaskString_codec);
		if (LiftZ != 0f)
		{
			output.WriteRawTag(205, 1);
			output.WriteFloat(LiftZ);
		}
		if (LiftX != 0f)
		{
			output.WriteRawTag(213, 1);
			output.WriteFloat(LiftX);
		}
		if (LiftY != 0f)
		{
			output.WriteRawTag(221, 1);
			output.WriteFloat(LiftY);
		}
		if (LiftT != 0f)
		{
			output.WriteRawTag(229, 1);
			output.WriteFloat(LiftT);
		}
		breakdowns_.WriteTo(output, _repeated_breakdowns_codec);
		if (eventReport_ != null)
		{
			output.WriteRawTag(250, 1);
			output.WriteMessage(EventReport);
		}
		if (MarkerMessageIndex != 0)
		{
			output.WriteRawTag(152, 2);
			output.WriteInt32(MarkerMessageIndex);
		}
		detectedMarkerId_.WriteTo(output, _repeated_detectedMarkerId_codec);
		lostMarkerId_.WriteTo(output, _repeated_lostMarkerId_codec);
		ctrlPathNo_.WriteTo(output, _repeated_ctrlPathNo_codec);
		errorCode_.WriteTo(output, _repeated_errorCode_codec);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MessageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MessageIndex);
		}
		if (AGVId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AGVId);
		}
		if (X != 0.0)
		{
			num += 9;
		}
		if (Y != 0.0)
		{
			num += 9;
		}
		if (Theata != 0.0)
		{
			num += 9;
		}
		if (Confidency != 0f)
		{
			num += 5;
		}
		if (District.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(District);
		}
		if (Velocity != 0f)
		{
			num += 5;
		}
		if (Battery != 0f)
		{
			num += 5;
		}
		if (RunStatusType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RunStatusType);
		}
		num += controlRegionId_.CalculateSize(_repeated_controlRegionId_codec);
		if (IsLowBattery)
		{
			num += 2;
		}
		if (StateOfStop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StateOfStop);
		}
		if (IsCharging)
		{
			num += 2;
		}
		if (CurrentTaskId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurrentTaskId);
		}
		if (ReportTaskId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(ReportTaskId);
		}
		if (ReportTaskStatus != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ReportTaskStatus);
		}
		num += reportTaskString_.CalculateSize(_map_reportTaskString_codec);
		if (LiftZ != 0f)
		{
			num += 6;
		}
		if (LiftX != 0f)
		{
			num += 6;
		}
		if (LiftY != 0f)
		{
			num += 6;
		}
		if (LiftT != 0f)
		{
			num += 6;
		}
		num += breakdowns_.CalculateSize(_repeated_breakdowns_codec);
		if (eventReport_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EventReport);
		}
		if (MarkerMessageIndex != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MarkerMessageIndex);
		}
		num += detectedMarkerId_.CalculateSize(_repeated_detectedMarkerId_codec);
		num += lostMarkerId_.CalculateSize(_repeated_lostMarkerId_codec);
		num += ctrlPathNo_.CalculateSize(_repeated_ctrlPathNo_codec);
		return num + errorCode_.CalculateSize(_repeated_errorCode_codec);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CCUpload other)
	{
		if (other == null)
		{
			return;
		}
		if (other.MessageIndex != 0)
		{
			MessageIndex = other.MessageIndex;
		}
		if (other.AGVId.Length != 0)
		{
			AGVId = other.AGVId;
		}
		if (other.X != 0.0)
		{
			X = other.X;
		}
		if (other.Y != 0.0)
		{
			Y = other.Y;
		}
		if (other.Theata != 0.0)
		{
			Theata = other.Theata;
		}
		if (other.Confidency != 0f)
		{
			Confidency = other.Confidency;
		}
		if (other.District.Length != 0)
		{
			District = other.District;
		}
		if (other.Velocity != 0f)
		{
			Velocity = other.Velocity;
		}
		if (other.Battery != 0f)
		{
			Battery = other.Battery;
		}
		if (other.RunStatusType != 0)
		{
			RunStatusType = other.RunStatusType;
		}
		controlRegionId_.Add(other.controlRegionId_);
		if (other.IsLowBattery)
		{
			IsLowBattery = other.IsLowBattery;
		}
		if (other.StateOfStop != 0)
		{
			StateOfStop = other.StateOfStop;
		}
		if (other.IsCharging)
		{
			IsCharging = other.IsCharging;
		}
		if (other.CurrentTaskId != 0L)
		{
			CurrentTaskId = other.CurrentTaskId;
		}
		if (other.ReportTaskId != 0L)
		{
			ReportTaskId = other.ReportTaskId;
		}
		if (other.ReportTaskStatus != 0)
		{
			ReportTaskStatus = other.ReportTaskStatus;
		}
		reportTaskString_.Add(other.reportTaskString_);
		if (other.LiftZ != 0f)
		{
			LiftZ = other.LiftZ;
		}
		if (other.LiftX != 0f)
		{
			LiftX = other.LiftX;
		}
		if (other.LiftY != 0f)
		{
			LiftY = other.LiftY;
		}
		if (other.LiftT != 0f)
		{
			LiftT = other.LiftT;
		}
		breakdowns_.Add(other.breakdowns_);
		if (other.eventReport_ != null)
		{
			if (eventReport_ == null)
			{
				eventReport_ = new EventReport();
			}
			EventReport.MergeFrom(other.EventReport);
		}
		if (other.MarkerMessageIndex != 0)
		{
			MarkerMessageIndex = other.MarkerMessageIndex;
		}
		detectedMarkerId_.Add(other.detectedMarkerId_);
		lostMarkerId_.Add(other.lostMarkerId_);
		ctrlPathNo_.Add(other.ctrlPathNo_);
		errorCode_.Add(other.errorCode_);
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
				MessageIndex = input.ReadInt32();
				break;
			case 18u:
				AGVId = input.ReadString();
				break;
			case 25u:
				X = input.ReadDouble();
				break;
			case 33u:
				Y = input.ReadDouble();
				break;
			case 41u:
				Theata = input.ReadDouble();
				break;
			case 53u:
				Confidency = input.ReadFloat();
				break;
			case 58u:
				District = input.ReadString();
				break;
			case 69u:
				Velocity = input.ReadFloat();
				break;
			case 77u:
				Battery = input.ReadFloat();
				break;
			case 80u:
				RunStatusType = input.ReadInt32();
				break;
			case 88u:
			case 90u:
				controlRegionId_.AddEntriesFrom(input, _repeated_controlRegionId_codec);
				break;
			case 96u:
				IsLowBattery = input.ReadBool();
				break;
			case 104u:
				StateOfStop = input.ReadInt32();
				break;
			case 112u:
				IsCharging = input.ReadBool();
				break;
			case 120u:
				CurrentTaskId = input.ReadInt64();
				break;
			case 128u:
				ReportTaskId = input.ReadInt64();
				break;
			case 136u:
				ReportTaskStatus = input.ReadInt32();
				break;
			case 146u:
				reportTaskString_.AddEntriesFrom(input, _map_reportTaskString_codec);
				break;
			case 205u:
				LiftZ = input.ReadFloat();
				break;
			case 213u:
				LiftX = input.ReadFloat();
				break;
			case 221u:
				LiftY = input.ReadFloat();
				break;
			case 229u:
				LiftT = input.ReadFloat();
				break;
			case 242u:
				breakdowns_.AddEntriesFrom(input, _repeated_breakdowns_codec);
				break;
			case 250u:
				if (eventReport_ == null)
				{
					eventReport_ = new EventReport();
				}
				input.ReadMessage(eventReport_);
				break;
			case 280u:
				MarkerMessageIndex = input.ReadInt32();
				break;
			case 288u:
			case 290u:
				detectedMarkerId_.AddEntriesFrom(input, _repeated_detectedMarkerId_codec);
				break;
			case 296u:
			case 298u:
				lostMarkerId_.AddEntriesFrom(input, _repeated_lostMarkerId_codec);
				break;
			case 304u:
			case 306u:
				ctrlPathNo_.AddEntriesFrom(input, _repeated_ctrlPathNo_codec);
				break;
			case 312u:
			case 314u:
				errorCode_.AddEntriesFrom(input, _repeated_errorCode_codec);
				break;
			}
		}
	}
}
