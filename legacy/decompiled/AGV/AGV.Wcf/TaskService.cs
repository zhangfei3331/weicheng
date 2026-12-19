using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using AGV.Breakdowns;
using AGV.Diagnosis;
using AGV.RunStatus;
using AGV.Service;
using AGV.Task;
using Newtonsoft.Json;
using hNVhfoNY7cpAMwaF6Si;
using log4net;
using qTUR0vAZBCpqMbKDM97;

namespace AGV.Wcf;

public class TaskService : ITaskService
{
	private static SensorService SpPHcpynI7;

	private static ILog uXvHKYiPu0;

	private static ILog vX0HVTWqys;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string Excute(string taskJson)
	{
		uXvHKYiPu0.Debug("receive task from wcf: " + taskJson);
		if (App.AGV.KNRbkBLh4g().RunStatusType != RunStatusType.StandBy)
		{
			return JsonConvert.SerializeObject(new Result
			{
				isSuccess = false,
				ErrMessage = "Run status is not stanby."
			});
		}
		List<z3BhX8A7cWWMh32cd5Y> list = new List<z3BhX8A7cWWMh32cd5Y>();
		try
		{
			foreach (z3BhX8A7cWWMh32cd5Y item in TaskFactory.bN79wk2fBf(taskJson))
			{
				if (item == null)
				{
					return JsonConvert.SerializeObject(new Result
					{
						isSuccess = false,
						ErrMessage = "task == null"
					});
				}
				list.Add(item);
			}
		}
		catch (Exception ex)
		{
			string text = ex.Message + "\r\n" + ex.StackTrace + "任务创建失败";
			uXvHKYiPu0.Error(text);
			return JsonConvert.SerializeObject(new Result
			{
				isSuccess = false,
				ErrMessage = text
			});
		}
		foreach (z3BhX8A7cWWMh32cd5Y item2 in list)
		{
			RunStatusCenter.Center.BvEarJck7S(item2);
		}
		return JsonConvert.SerializeObject(new Result
		{
			isSuccess = true,
			ErrMessage = ""
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetPosture()
	{
		return JsonConvert.SerializeObject(App.AGV.PostureAnalyser.ArmPosture);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetRunError()
	{
		LogManager.GetLogger("AGV").Info("Beging GetRunError rpc call...");
		RunErrorResult runErrorResult = new RunErrorResult
		{
			HasError = (BreakdownManager.LalQzPqFBI().RTJGilorjP().ToList()
				.Count > 0),
			Breakdowns = BreakdownManager.LalQzPqFBI().cx3GAKdZaV().ToList(),
			Version = dChHCfGUCK()
		};
		LogManager.GetLogger("AGV").Info("Create RunErrorResult");
		LogManager.GetLogger("AGV").Info($"Breakdowns {runErrorResult.Breakdowns}");
		return U9OHuxnGFq(runErrorResult);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetDevices()
	{
		return JsonConvert.SerializeObject(new Devices
		{
			ActuatorChecked = SpPHcpynI7.GetBitActuators(),
			SensorChecked = SpPHcpynI7.GetBitSensors(),
			Sensors = SpPHcpynI7.GetSensors(),
			Actuators = SpPHcpynI7.GetActuators()
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string dChHCfGUCK()
	{
		return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).ProductVersion;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string Reset()
	{
		Diagnoser.Reset();
		BreakdownManager.LalQzPqFBI().Reset();
		return JsonConvert.SerializeObject(new
		{
			Success = true
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ReStart()
	{
		if (App.AGV.KNRbkBLh4g() is AutoStatus autoStatus)
		{
			autoStatus.Bmta5lEmlc();
			return JsonConvert.SerializeObject(new
			{
				Success = true
			});
		}
		return JsonConvert.SerializeObject(new
		{
			Success = false
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string PauseTask()
	{
		if (App.AGV.KNRbkBLh4g() is AutoStatus autoStatus)
		{
			autoStatus.Pause();
			return JsonConvert.SerializeObject(new
			{
				Success = true
			});
		}
		return JsonConvert.SerializeObject(new
		{
			Success = false
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string KillTask()
	{
		if (!((App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx()) is TaskBase taskBase))
		{
			return JsonConvert.SerializeObject(new
			{
				Success = false,
				Message = "Task is null."
			});
		}
		if (!taskBase.Cancelable)
		{
			return JsonConvert.SerializeObject(new
			{
				Success = false,
				Message = "Can't Cancel this Task."
			});
		}
		taskBase.Cancel();
		return JsonConvert.SerializeObject(new
		{
			Success = true,
			Message = ""
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string KillAllTasks()
	{
		RunStatusCenter.Center.vW3aoFd7ml();
		KillTask();
		return JsonConvert.SerializeObject(new
		{
			Success = true,
			Message = ""
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ShutDown()
	{
		RunStatusCenter.Center.Halt = true;
		return JsonConvert.SerializeObject(new
		{
			Success = true
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string MuteAudio()
	{
		App.AGV.Mute = !App.AGV.Mute;
		return JsonConvert.SerializeObject(new
		{
			Success = true
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetRunStatus()
	{
		IRunStatus runStatus = App.AGV.KNRbkBLh4g();
		return JsonConvert.SerializeObject(new
		{
			Status = runStatus.RunStatusType.ToString(),
			Description = runStatus.RunStatusType.GetDescription()
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetCurrentTask()
	{
		vX0HVTWqys.Info("Enter GetCurrentTask");
		if (!((App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx()) is TaskBase taskBase))
		{
			return U9OHuxnGFq(new
			{
				Success = false,
				Message = "Task is null."
			});
		}
		return taskBase.SPl2lJ2DZ1();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetAgvStatus()
	{
		return U9OHuxnGFq(App.AGV);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetAgvParam()
	{
		return U9OHuxnGFq(App.AGV.kpDb49tlZJ());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string U9OHuxnGFq<SjW3RuCNVPLxNM9JuX>(SjW3RuCNVPLxNM9JuX SPZgIFuJIuh4lDZLQq)
	{
		try
		{
			return JsonConvert.SerializeObject(SPZgIFuJIuh4lDZLQq, Formatting.None, new JsonSerializerSettings
			{
				NullValueHandling = NullValueHandling.Ignore
			});
		}
		catch (Exception ex)
		{
			return JsonConvert.SerializeObject(new
			{
				Success = false,
				Message = ex.Message
			});
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TaskService()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TaskService()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		SpPHcpynI7 = new SensorService();
		uXvHKYiPu0 = LogManager.GetLogger("AGV");
		vX0HVTWqys = LogManager.GetLogger("AGV");
	}
}
