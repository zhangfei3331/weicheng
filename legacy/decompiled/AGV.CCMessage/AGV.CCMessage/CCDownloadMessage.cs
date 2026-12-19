using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AGV.Protobuf;
using AGV.Task;
using Google.Protobuf;

namespace AGV.CCMessage;

public class CCDownloadMessage : CCMessage, ICCDownloadMessage, ICCMessage
{
	private CCDown _data;

	private IList<TaskOperate> _tasks;

	private IList<int> _controlRegionIds;

	private IList<int> _ctrlPathNo;

	public TaskReport ConfirmedTaskReport
	{
		get
		{
			return new TaskReport(_data.ReportTaskId, (TaskStatus)_data.ReportTaskStatus);
		}
		set
		{
			_data.ReportTaskId = value.TaskId;
			_data.ReportTaskStatus = (int)value.TaskStatus;
		}
	}

	public EventReport ConfirmedEventReport
	{
		get
		{
			return new EventReport
			{
				Code = _data.EnventCode,
				Time = new DateTime(1970, 1, 1).AddSeconds(_data.EnventTime)
			};
		}
		set
		{
			if (value == null)
			{
				_data.EnventCode = 0;
				_data.EnventTime = 0L;
			}
			else
			{
				_data.EnventCode = value.Code;
				_data.EnventTime = (long)(value.Time - new DateTime(1970, 1, 1)).TotalSeconds;
			}
		}
	}

	public IList<int> ControlRegionIds => _controlRegionIds;

	public IList<int> CtrlPathNo => _ctrlPathNo;

	public float MaxVelocity
	{
		get
		{
			return _data.MaxVelocity;
		}
		set
		{
			_data.MaxVelocity = value;
		}
	}

	public int ReplyMessageIndex
	{
		get
		{
			return _data.ReplyIndex;
		}
		set
		{
			_data.ReplyIndex = value;
		}
	}

	public DateTime ServerTime
	{
		get
		{
			return DateTime.FromBinary(_data.ServerTime);
		}
		set
		{
			_data.ServerTime = value.ToBinary();
		}
	}

	public string ReplyEventId
	{
		get
		{
			return _data.ReplyEventId;
		}
		set
		{
			_data.ReplyEventId = value;
		}
	}

	public IList<TaskOperate> Tasks => _tasks;

	public CCDownloadMessage()
	{
		_data = new CCDown();
		_tasks = new List<TaskOperate>();
		_controlRegionIds = new List<int>();
		_ctrlPathNo = new List<int>();
	}

	private static TaskOperate Transform(AGV.Protobuf.Task task)
	{
		return new TaskOperate
		{
			TaskOperateType = (TaskOperateType)task.TaskOperateType,
			TaskId = task.TaskId,
			TaskType = (TaskType)task.TaskType,
			PathNos = task.PathNo.ToList().AsReadOnly(),
			CtrlPathNos = task.CtrlPathNo.ToList().AsReadOnly(),
			SpecialInformation = task.SpecialInformation.ToDictionary(),
			Cancelable = task.Cancelable
		};
	}

	private static AGV.Protobuf.Task Transform(TaskOperate task)
	{
		AGV.Protobuf.Task task2 = new AGV.Protobuf.Task();
		task2.TaskOperateType = (int)task.TaskOperateType;
		task2.TaskId = task.TaskId;
		task2.TaskType = (int)task.TaskType;
		task2.Cancelable = task.Cancelable;
		task2.PathNo.Clear();
		task2.PathNo.AddRange(task.PathNos);
		task2.CtrlPathNo.Clear();
		task2.CtrlPathNo.AddRange(task.CtrlPathNos);
		task2.SpecialInformation.LoadDictionary(task.SpecialInformation);
		return task2;
	}

	protected override void Transact(byte[] data, int offset, int length)
	{
		using MemoryStream input = new MemoryStream(data, offset, length);
		_data = new CCDown();
		_data.MergeFrom(input);
		_tasks = _data.Task.Select(Transform).ToList().AsReadOnly();
		_controlRegionIds = _data.ControlRegionId.ToList().AsReadOnly();
	}

	protected override IMessage GetMessage()
	{
		_data.ControlRegionId.Clear();
		_data.ControlRegionId.AddRange(_controlRegionIds);
		_data.Task.Clear();
		_data.Task.AddRange(_tasks.Select(Transform));
		return _data;
	}
}
