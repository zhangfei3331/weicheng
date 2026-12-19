using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using AGV.Breakdowns;
using AGV.CCMessage;
using AGV.Data;
using AGV.RunStatus;
using AGV.Task;
using XSG2XZvnYr9JGfk2nT;
using hNVhfoNY7cpAMwaF6Si;
using log4net;
using qTUR0vAZBCpqMbKDM97;

namespace AGV.ControlCenter;

internal class CommunicationWithControlCenter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public TaskOperate taskOperate;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass28_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CUpdateCtrlPath_003Eb__0(int o)
		{
			return o != taskOperate.CtrlPathNos.Last();
		}
	}

	private ILog qAeQqAbNH7;

	[CompilerGenerated]
	private double qsiQlstVxU;

	private Thread HhDQ5pyB9a;

	private CommunicationAdpterBase FeaQJjsLKH;

	private ICCUploadMessage WXoQ2DgDrL;

	private ConcurrentQueue<TaskReport> JsjQPU5yO5;

	private Func<float> Au8Q9RqZvD;

	private IBatteryManager u7wQXBaT5X;

	[CompilerGenerated]
	private string OlMQ6T8CHX;

	private ControlCenterSetting AqCQLC2Uxm;

	private ICCDownloadMessage jhLQxQxSZt;

	private IList<int> jUYQ0Igesh;

	private object KwaQr4SHDZ;

	private SortedSet<long> M9iQo5KApt;

	private List<int> nUtQDuFQmv;

	private IList<int> jIJQ4o8mA1;

	private bool T1SQh6oJKf;

	private byte[] gBhQW94a63;

	private TaskReport xJAQYJb6b1;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double X22QHZ1fXk()
	{
		return qsiQlstVxU;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void vNHQjNRduf(double P_0)
	{
		qsiQlstVxU = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public DateTime abbQwjG9VQ()
	{
		return FeaQJjsLKH.VPpmkcoCm2();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public string cCnQ3NI6ZO()
	{
		return OlMQ6T8CHX;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void dV2QOVFQjb(string P_0)
	{
		OlMQ6T8CHX = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public CommunicationWithControlCenter()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		qAeQqAbNH7 = LogManager.GetLogger("AGV");
		WXoQ2DgDrL = new CCUploadMessage();
		JsjQPU5yO5 = new ConcurrentQueue<TaskReport>();
		jhLQxQxSZt = new CCDownloadMessage();
		jUYQ0Igesh = new List<int>();
		KwaQr4SHDZ = new object();
		M9iQo5KApt = new SortedSet<long>();
		nUtQDuFQmv = new List<int>();
		jIJQ4o8mA1 = new List<int>();
		gBhQW94a63 = new byte[4096];
		base._002Ector();
		AqCQLC2Uxm = aq6mnIi1OU();
		dV2QOVFQjb(AqCQLC2Uxm.Id);
		WXoQ2DgDrL.AGVId = AqCQLC2Uxm.Id;
		if (AqCQLC2Uxm.Server.Contains(":"))
		{
			FeaQJjsLKH = new TcpCommunicationAdpter(AqCQLC2Uxm.Server);
		}
		else
		{
			FeaQJjsLKH = new PortCommunicationAdpter(AqCQLC2Uxm.Server);
		}
		u7wQXBaT5X = DeviceUtilityManager.yxk8jT0og3().Utilities.OfType<IBatteryManager>().FirstOrDefault();
		if (u7wQXBaT5X != null)
		{
			Au8Q9RqZvD = [MethodImpl(MethodImplOptions.NoInlining)] () =>
			{
				return u7wQXBaT5X.BatteryPercentage;
			};
		}
		FeaQJjsLKH.jREm5NmKB9(gC1mFNyjKf);
		TaskBase.oc72FW9kOC(dHyQisJcER);
		vNHQjNRduf(2.5);
		HhDQ5pyB9a = new Thread(DxbQUga40W);
		HhDQ5pyB9a.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void gC1mFNyjKf(object P_0, MessageEventArgs P_1)
	{
		jhLQxQxSZt.Load(P_1.Message);
		if (!jhLQxQxSZt.Ckecked())
		{
			return;
		}
		App.AGV.bTjbruwZue().Refresh(jhLQxQxSZt.ControlRegionIds);
		dsSQeQ3RxN("D", jhLQxQxSZt.ControlRegionIds);
		vNHQjNRduf(jhLQxQxSZt.MaxVelocity);
		if (JsjQPU5yO5.TryPeek(out var result) && result.TaskId == jhLQxQxSZt.ConfirmedTaskReport.TaskId && result.TaskStatus == jhLQxQxSZt.ConfirmedTaskReport.TaskStatus)
		{
			JsjQPU5yO5.TryDequeue(out result);
		}
		App.AGV.U9ib5y2E4Z().eg2VQu1iNLi(jhLQxQxSZt.ReplyEventId);
		foreach (TaskOperate task in jhLQxQxSZt.Tasks)
		{
			switch (task.TaskOperateType)
			{
			case TaskOperateType.NewTask:
				XMhmZiy7uU(task);
				break;
			case TaskOperateType.ChangeTask:
				kQAmzoXU8m(task);
				break;
			case TaskOperateType.CannelTask:
				TWFQTVP7ot(task);
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private ControlCenterSetting aq6mnIi1OU()
	{
		ControlCenterSetting settingFromFile = ControlCenterSetting.GetSettingFromFile(Configurable.SearchConfigFile("ControlCenter.config"));
		if (settingFromFile.Id.Length != 4)
		{
			throw new ArgumentException("id must 4 letters");
		}
		return settingFromFile;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool o8Am7yYU8i(IEnumerable<int> P_0, IEnumerable<int> P_1)
	{
		for (int i = 0; i < P_0.Count() - P_1.Count() + 1; i++)
		{
			bool flag = true;
			for (int j = 0; j < P_1.Count(); j++)
			{
				if (P_0.ElementAt(j + i) != P_1.ElementAt(j))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void XMhmZiy7uU(TaskOperate P_0)
	{
		long taskId = P_0.TaskId;
		if (taskId <= 0)
		{
			return;
		}
		try
		{
			if (!M9iQo5KApt.Contains(taskId))
			{
				if (qAeQqAbNH7.IsInfoEnabled)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Receive Task ");
					stringBuilder.Append(taskId.ToString());
					stringBuilder.Append("@");
					stringBuilder.Append(P_0.TaskType);
					stringBuilder.Append(":");
					foreach (int pathNo in P_0.PathNos)
					{
						stringBuilder.Append(pathNo.ToString());
						stringBuilder.Append(",");
					}
					qAeQqAbNH7.Debug(stringBuilder.ToString());
				}
				if (App.AGV.UeHb8KbKyi() != null)
				{
					throw new Exception("车辆正在执行其他任务");
				}
				if (RunStatusCenter.Center.Tdxa0SeMY9())
				{
					throw new Exception("一次只能下发一个任务");
				}
				z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y = TaskFactory.wLW9eJD6ke(taskId, P_0.TaskType, P_0.PathNos, P_0.SpecialInformation);
				jIJQ4o8mA1 = P_0.PathNos;
				RunStatusCenter.Center.BvEarJck7S(z3BhX8A7cWWMh32cd5Y);
				M9iQo5KApt.Add(taskId);
			}
			EnWmdbALJO(P_0);
		}
		catch (Exception ex)
		{
			BGLQRE50rJ(ex);
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			list.Add(new KeyValuePair<string, string>("Message", ex.Message));
			xCjQtZgwxs(taskId, TaskStatus.Error, list);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void EnWmdbALJO(TaskOperate P_0)
	{
		_003C_003Ec__DisplayClass28_0 CS_0024_003C_003E8__locals14 = new _003C_003Ec__DisplayClass28_0();
		CS_0024_003C_003E8__locals14.taskOperate = P_0;
		if (jUYQ0Igesh.SequenceEqual(CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos))
		{
			return;
		}
		qAeQqAbNH7.Debug("update control path:[" + string.Join(",", CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos) + "]");
		if (CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos.Count() == 0)
		{
			App.AGV.MotionControl.XuTVQiHktyq(null, null, _0020: true);
		}
		else if (!o8Am7yYU8i(CS_0024_003C_003E8__locals14.taskOperate.PathNos, CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos))
		{
			App.AGV.MotionControl.XuTVQiHktyq(null, PathManager.afDegGdtNy().Build(CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos), _0020: false);
		}
		else
		{
			IEnumerable<int> first = CS_0024_003C_003E8__locals14.taskOperate.PathNos.TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (int o) =>
			{
				return o != CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos.Last();
			});
			first = first.Concat(new int[1] { CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos.Last() });
			if (!first.SequenceEqual(nUtQDuFQmv))
			{
				App.AGV.MotionControl.XuTVQiHktyq(PathManager.afDegGdtNy().Build(first), PathManager.afDegGdtNy().Build(CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos), CS_0024_003C_003E8__locals14.taskOperate.PathNos.Last() == CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos.Last());
				nUtQDuFQmv = first.ToList();
			}
		}
		lock (KwaQr4SHDZ)
		{
			jUYQ0Igesh = CS_0024_003C_003E8__locals14.taskOperate.CtrlPathNos;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool Uw2mIdIVOn(IList<int> P_0)
	{
		if (P_0 == null && jIJQ4o8mA1 == null)
		{
			return true;
		}
		if ((P_0 == null && jIJQ4o8mA1 != null) || (P_0 != null && jIJQ4o8mA1 == null))
		{
			return false;
		}
		return P_0.SequenceEqual(jIJQ4o8mA1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void kQAmzoXU8m(TaskOperate P_0)
	{
		long taskId = P_0.TaskId;
		if (!(App.AGV.KNRbkBLh4g() is AutoStatus { Task: { } z3BhX8A7cWWMh32cd5Y } autoStatus) || z3BhX8A7cWWMh32cd5Y.TaskId != taskId)
		{
			return;
		}
		if (qAeQqAbNH7.IsInfoEnabled)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Change Task ");
			stringBuilder.Append(taskId.ToString());
			stringBuilder.Append("task control path:{");
			foreach (int ctrlPathNo in P_0.CtrlPathNos)
			{
				stringBuilder.Append(ctrlPathNo.ToString());
				stringBuilder.Append(",");
			}
			stringBuilder.Append("}@");
			stringBuilder.Append(P_0.TaskType);
			qAeQqAbNH7.Debug(stringBuilder.ToString());
		}
		z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y2 = null;
		try
		{
			if (!Uw2mIdIVOn(P_0.PathNos))
			{
				z3BhX8A7cWWMh32cd5Y2 = TaskFactory.wLW9eJD6ke(taskId, P_0.TaskType, P_0.PathNos, P_0.SpecialInformation);
				autoStatus.RbWaqIUevI();
				z3BhX8A7cWWMh32cd5Y.Cancel();
				RunStatusCenter.Center.BvEarJck7S(z3BhX8A7cWWMh32cd5Y2);
				jIJQ4o8mA1 = P_0.PathNos;
			}
			EnWmdbALJO(P_0);
		}
		catch (Exception ex)
		{
			BGLQRE50rJ(ex);
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			list.Add(new KeyValuePair<string, string>("Message", ex.Message));
			xCjQtZgwxs(taskId, TaskStatus.Error, list);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void TWFQTVP7ot(TaskOperate P_0)
	{
		z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y = App.AGV.UeHb8KbKyi();
		if (z3BhX8A7cWWMh32cd5Y != null && z3BhX8A7cWWMh32cd5Y.TaskId == P_0.TaskId)
		{
			App.AGV.MotionControl.XuTVQiHktyq(null, null, _0020: true);
			z3BhX8A7cWWMh32cd5Y.Cancel();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DxbQUga40W()
	{
		FeaQJjsLKH.Open();
		Thread.Sleep(500);
		while (!T1SQh6oJKf)
		{
			rZ7QAO2Bgs();
			Thread.Sleep(AqCQLC2Uxm.CommunicateInterval);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void rZ7QAO2Bgs()
	{
		WXoQ2DgDrL.ControlRegionIds.Clear();
		WXoQ2DgDrL.ErrorCodes.Clear();
		WXoQ2DgDrL.MessageIndex++;
		WXoQ2DgDrL.Posture = App.AGV.kpDb49tlZJ().ArmPosture;
		WXoQ2DgDrL.District = App.AGV.PostureAnalyser.District;
		WXoQ2DgDrL.Reliability = (float)App.AGV.PostureAnalyser.Reliability;
		if (u7wQXBaT5X != null)
		{
			WXoQ2DgDrL.IsLowBattery = u7wQXBaT5X.IsLow;
		}
		WXoQ2DgDrL.Battery = Au8Q9RqZvD();
		WXoQ2DgDrL.Velocity = (float)App.AGV.kpDb49tlZJ().Velocity;
		WXoQ2DgDrL.RunStatusType = App.AGV.KNRbkBLh4g().RunStatusType;
		if (WXoQ2DgDrL.RunStatusType != RunStatusType.Auto)
		{
			WXoQ2DgDrL.StateOfStop = StateOfStop.None;
		}
		else
		{
			WXoQ2DgDrL.StateOfStop = mD7Q88OaMC();
		}
		z3BhX8A7cWWMh32cd5Y z3BhX8A7cWWMh32cd5Y = App.AGV.UeHb8KbKyi() ?? App.AGV.MJWbihxvDx();
		if (z3BhX8A7cWWMh32cd5Y != null)
		{
			WXoQ2DgDrL.CurrentTaskId = z3BhX8A7cWWMh32cd5Y.TaskId;
		}
		else
		{
			WXoQ2DgDrL.CurrentTaskId = 0L;
		}
		if (JsjQPU5yO5.TryPeek(out var result))
		{
			xJAQYJb6b1 = result;
			WXoQ2DgDrL.TaskReport = result;
		}
		else
		{
			WXoQ2DgDrL.TaskReport = xJAQYJb6b1;
		}
		if (App.AGV.U9ib5y2E4Z().rrsVQaM4d6i(out var eventReport))
		{
			WXoQ2DgDrL.EventReport = eventReport;
		}
		else
		{
			WXoQ2DgDrL.EventReport = new EventReport();
		}
		WXoQ2DgDrL.LiftX = (float)App.AGV.kpDb49tlZJ().LiftX;
		WXoQ2DgDrL.LiftY = (float)App.AGV.kpDb49tlZJ().LiftY;
		WXoQ2DgDrL.LiftZ = (float)App.AGV.kpDb49tlZJ().LiftHeight;
		foreach (IBreakdown item in BreakdownManager.LalQzPqFBI().cx3GAKdZaV().ToList())
		{
			WXoQ2DgDrL.ErrorCodes.Add(item.EventCode);
		}
		foreach (int item2 in App.AGV.bTjbruwZue().an6VVsotLWx())
		{
			WXoQ2DgDrL.ControlRegionIds.Add(item2);
		}
		dsSQeQ3RxN("U", WXoQ2DgDrL.ControlRegionIds);
		lock (KwaQr4SHDZ)
		{
			WXoQ2DgDrL.CtrlPathNo.Clear();
			foreach (int item3 in jUYQ0Igesh)
			{
				WXoQ2DgDrL.CtrlPathNo.Add(item3);
			}
		}
		using MemoryStream memoryStream = new MemoryStream(gBhQW94a63);
		WXoQ2DgDrL.WriteTo(memoryStream);
		int num = (int)memoryStream.Position;
		FeaQJjsLKH.Nw4VVdR4TkH(gBhQW94a63, 0, num);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private StateOfStop mD7Q88OaMC()
	{
		if (X22QHZ1fXk() == 0.0)
		{
			return StateOfStop.ControlCenter;
		}
		return App.AGV.D0tbBhStQb() switch
		{
			(KWfQeLGPsL366ktBZq)2 => StateOfStop.RegionControl, 
			(KWfQeLGPsL366ktBZq)4 => StateOfStop.Laser, 
			_ => StateOfStop.None, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void dHyQisJcER(object P_0, EventArgs P_1)
	{
		TaskBase taskBase = P_0 as TaskBase;
		if (taskBase.lr9VVvbDeWl() == TaskStatus.Completed)
		{
			xCjQtZgwxs(taskBase.TaskId, taskBase.lr9VVvbDeWl(), taskBase.PNd2KBoNb8);
		}
		else
		{
			xCjQtZgwxs(taskBase.TaskId, taskBase.lr9VVvbDeWl(), Enumerable.Empty<KeyValuePair<string, string>>());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void xCjQtZgwxs(long P_0, TaskStatus P_1, IEnumerable<KeyValuePair<string, string>> P_2)
	{
		TaskReport item = new TaskReport(P_0, P_1);
		foreach (KeyValuePair<string, string> item2 in P_2)
		{
			item.Information.Add(item2.Key, item2.Value);
		}
		if (JsjQPU5yO5.Count > 10000)
		{
			JsjQPU5yO5.TryDequeue(out var _);
		}
		JsjQPU5yO5.Enqueue(item);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void tLJQN4I2sF()
	{
		T1SQh6oJKf = true;
		HhDQ5pyB9a.Join();
		FeaQJjsLKH.Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void BGLQRE50rJ(Exception P_0)
	{
		ILog logger = LogManager.GetLogger("AGV");
		if (logger.IsErrorEnabled)
		{
			logger.Error("Task Create Error", P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void dsSQeQ3RxN(string P_0, IEnumerable<int> P_1)
	{
		ILog logger = LogManager.GetLogger("CC");
		if (!logger.IsDebugEnabled)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(P_0);
		stringBuilder.Append(":");
		foreach (int item in P_1)
		{
			stringBuilder.Append(item);
			stringBuilder.Append(",");
		}
		logger.Debug(stringBuilder.ToString());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private float xv2Qbu67c1()
	{
		return u7wQXBaT5X.BatteryPercentage;
	}
}
