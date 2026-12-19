using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AGV.Protobuf;
using AGV.RunStatus;
using AGV.Task;
using Google.Protobuf;

namespace AGV.CCMessage;

public class CCUploadMessage : CCMessage, ICCUploadMessage, ICCMessage
{
	private CCUpload _data;

	private IList<int> _controlRegionIds;

	private IList<int> _errorCode;

	private IList<int> _detectedMarkerIds;

	private IList<int> _lostMarkerIds;

	private IList<int> _ctrlPathNo;

	public string AGVId
	{
		get
		{
			return _data.AGVId;
		}
		set
		{
			_data.AGVId = value;
		}
	}

	public float Battery
	{
		get
		{
			return _data.Battery;
		}
		set
		{
			_data.Battery = value;
		}
	}

	public bool IsLowBattery
	{
		get
		{
			return _data.IsLowBattery;
		}
		set
		{
			_data.IsLowBattery = value;
		}
	}

	public bool IsCharging
	{
		get
		{
			return _data.IsCharging;
		}
		set
		{
			_data.IsCharging = value;
		}
	}

	public float Reliability
	{
		get
		{
			return _data.Confidency;
		}
		set
		{
			_data.Confidency = value;
		}
	}

	public IList<int> ControlRegionIds => _controlRegionIds;

	public IList<int> ErrorCodes => _errorCode;

	public IList<int> CtrlPathNo => _ctrlPathNo;

	public string District
	{
		get
		{
			return _data.District;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_data.District = string.Empty;
			}
			else
			{
				_data.District = value;
			}
		}
	}

	public EventReport EventReport
	{
		get
		{
			if (_data.EventReport == null)
			{
				return null;
			}
			return new EventReport
			{
				Code = _data.EventReport.Code,
				EventState = (EventState)_data.EventReport.State,
				Time = new DateTime(1970, 1, 1).AddSeconds(_data.EventReport.Time),
				EndTime = new DateTime(1970, 1, 1).AddSeconds(_data.EventReport.EndTime),
				EventId = _data.EventReport.EventId,
				Detail = _data.EventReport.Detail
			};
		}
		set
		{
			_data.EventReport.Code = value.Code;
			if (value.EventId != null)
			{
				_data.EventReport.EventId = value.EventId;
			}
			else
			{
				_data.EventReport.EventId = "";
			}
			_data.EventReport.State = (int)value.EventState;
			_data.EventReport.Time = (long)(value.Time - new DateTime(1970, 1, 1)).TotalSeconds;
			_data.EventReport.EndTime = (long)(value.EndTime - new DateTime(1970, 1, 1)).TotalSeconds;
		}
	}

	public float LiftT
	{
		get
		{
			return _data.LiftT;
		}
		set
		{
			_data.LiftT = value;
		}
	}

	public float LiftX
	{
		get
		{
			return _data.LiftX;
		}
		set
		{
			_data.LiftX = value;
		}
	}

	public float LiftY
	{
		get
		{
			return _data.LiftY;
		}
		set
		{
			_data.LiftY = value;
		}
	}

	public float LiftZ
	{
		get
		{
			return _data.LiftZ;
		}
		set
		{
			_data.LiftZ = value;
		}
	}

	public int MessageIndex
	{
		get
		{
			return _data.MessageIndex;
		}
		set
		{
			_data.MessageIndex = value;
		}
	}

	public Posture Posture
	{
		get
		{
			return new Posture(_data.X, _data.Y, _data.Theata);
		}
		set
		{
			_data.X = value.X;
			_data.Y = value.Y;
			_data.Theata = value.Theata;
		}
	}

	public RunStatusType RunStatusType
	{
		get
		{
			return (RunStatusType)_data.RunStatusType;
		}
		set
		{
			_data.RunStatusType = (int)value;
		}
	}

	public StateOfStop StateOfStop
	{
		get
		{
			return (StateOfStop)_data.StateOfStop;
		}
		set
		{
			_data.StateOfStop = (int)value;
		}
	}

	public TaskReport TaskReport
	{
		get
		{
			TaskReport result = new TaskReport(_data.ReportTaskId, (TaskStatus)_data.ReportTaskStatus);
			result.Information = _data.ReportTaskString.ToDictionary();
			return result;
		}
		set
		{
			_data.ReportTaskId = value.TaskId;
			_data.ReportTaskStatus = (int)value.TaskStatus;
			_data.ReportTaskString.LoadDictionary(value.Information);
		}
	}

	public long CurrentTaskId
	{
		get
		{
			return _data.CurrentTaskId;
		}
		set
		{
			_data.CurrentTaskId = value;
		}
	}

	public float Velocity
	{
		get
		{
			return _data.Velocity;
		}
		set
		{
			_data.Velocity = value;
		}
	}

	public int MarkerMessageIndex { get; set; }

	public IList<int> DetectedMarkerIds => _detectedMarkerIds;

	public IList<int> LostMarkerIds => _lostMarkerIds;

	public CCUploadMessage()
	{
		_data = new CCUpload
		{
			EventReport = new AGV.Protobuf.EventReport()
		};
		_controlRegionIds = new List<int>();
		_errorCode = new List<int>();
		_ctrlPathNo = new List<int>();
		_detectedMarkerIds = new List<int>();
		_lostMarkerIds = new List<int>();
	}

	public CCUploadMessage(string agvId)
		: this()
	{
		_data.AGVId = agvId;
	}

	protected override void Transact(byte[] data, int offset, int length)
	{
		using MemoryStream input = new MemoryStream(data, offset, length);
		_data = new CCUpload();
		_data.MergeFrom(input);
		_ctrlPathNo = _data.CtrlPathNo.ToList().AsReadOnly();
		_controlRegionIds = _data.ControlRegionId.ToList().AsReadOnly();
		_errorCode = _data.ErrorCode.ToList().AsReadOnly();
		_detectedMarkerIds = _data.DetectedMarkerId.ToList().AsReadOnly();
		_lostMarkerIds = _data.LostMarkerId.ToList().AsReadOnly();
	}

	protected override IMessage GetMessage()
	{
		_data.CtrlPathNo.Clear();
		_data.CtrlPathNo.AddRange(_ctrlPathNo);
		_data.ControlRegionId.Clear();
		_data.ControlRegionId.AddRange(_controlRegionIds);
		_data.ErrorCode.Clear();
		_data.ErrorCode.AddRange(_errorCode);
		_data.DetectedMarkerId.Clear();
		_data.DetectedMarkerId.AddRange(_detectedMarkerIds);
		_data.LostMarkerId.Clear();
		_data.LostMarkerId.AddRange(_lostMarkerIds);
		return _data;
	}
}
