using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.Threading;
using System.Threading.Tasks;
using AGV.Actuator;
using AGV.Breakdowns;
using AGV.Breakdowns.Tester;
using AGV.ControlCenter;
using AGV.Diagnosis;
using AGV.ErrorCode;
using AGV.Messages;
using AGV.Mock;
using AGV.MotionControl;
using AGV.Multilingual;
using AGV.PostureAnalyser;
using AGV.Recorder;
using AGV.RunStatus;
using AGV.Sensor;
using AGV.Wcf;
using FqjEL4trGdXtWx5Wo3H;
using XSG2XZvnYr9JGfk2nT;
using eIY1k4Uq0gXyHUKKPrb;
using hNVhfoNY7cpAMwaF6Si;
using log4net;
using m3Ql6etsDTmHbl1VM0j;
using qTUR0vAZBCpqMbKDM97;

namespace AGV;

internal class AutomatedGuidedVehicle
{
	[CompilerGenerated]
	private double Y1DbMZ0vqO;

	private double snebsTmXBZ;

	[CompilerGenerated]
	private KWfQeLGPsL366ktBZq M9db15krv8;

	private KWfQeLGPsL366ktBZq jS8bENP4Yt;

	[CompilerGenerated]
	private double dNebCv4jo2;

	private OutputCode[] T0tbunZNgE;

	private Thread aWqbcv21Ko;

	private ConcurrentStack<IRunStatus> BbHbKhi53D;

	[CompilerGenerated]
	private IRunStatus O7ibVpY5GT;

	[CompilerGenerated]
	private E3KYgCUkbxu1Z1M34ih IFrbSBjRNs;

	[CompilerGenerated]
	private CommunicationWithControlCenter J6WbF4ERN2;

	[CompilerGenerated]
	private IPostureAnalyser tYKbnKYiQe;

	[CompilerGenerated]
	private WK16wAt0psfo4gNrXWF Cj0b750IFp;

	[CompilerGenerated]
	private dgVeKktMM6KMHdLnV4m kJfbZTCaCk;

	[CompilerGenerated]
	private IAGVParameter UAwbd6FUZS;

	[CompilerGenerated]
	private LaserSetting p9WbIkp9qw;

	private SafetyHelper cKUbzNf3sn;

	[CompilerGenerated]
	private RearLaserSetting RTQHTlP0dj;

	[CompilerGenerated]
	private Dictionary<string, string> uxNHU6HY24;

	public bool Mute;

	private static Uri AcaHAasCB0;

	private ServiceHost DXXH83FYLY;

	private ILog eneHipNMiR;

	private AutoActuator QfwHtKASkS;

	private int CdJHNJAFMq;

	private Stopwatch hK7HRdJ2WO;

	public double MaxLiftVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dNebCv4jo2;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			dNebCv4jo2 = num;
		}
	}

	public IPostureAnalyser PostureAnalyser
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tYKbnKYiQe;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			tYKbnKYiQe = postureAnalyser;
		}
	}

	public WK16wAt0psfo4gNrXWF MotionControl
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Cj0b750IFp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Cj0b750IFp = cj0b750IFp;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public double eiMbbiUOyH()
	{
		return Y1DbMZ0vqO;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void nyNbHxPfRm(double P_0)
	{
		Y1DbMZ0vqO = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public KWfQeLGPsL366ktBZq D0tbBhStQb()
	{
		return M9db15krv8;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void YlAbwdaQ11(KWfQeLGPsL366ktBZq P_0)
	{
		M9db15krv8 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void OdPeFi3U7S(double P_0, KWfQeLGPsL366ktBZq P_1)
	{
		P_0 = Math.Abs(P_0);
		if (snebsTmXBZ > P_0)
		{
			jS8bENP4Yt = P_1;
			snebsTmXBZ = P_0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void XN3enYutZQ(double P_0)
	{
		P_0 = Math.Abs(P_0);
		if (MaxLiftVelocity > P_0)
		{
			MaxLiftVelocity = P_0;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IRunStatus KNRbkBLh4g()
	{
		return O7ibVpY5GT;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void TCfbqIOFUT(IRunStatus P_0)
	{
		O7ibVpY5GT = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public E3KYgCUkbxu1Z1M34ih U9ib5y2E4Z()
	{
		return IFrbSBjRNs;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void NhJbJTTx9F(E3KYgCUkbxu1Z1M34ih P_0)
	{
		IFrbSBjRNs = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public CommunicationWithControlCenter ygfbPDXtbV()
	{
		return J6WbF4ERN2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void NrLb9Q0rZM(CommunicationWithControlCenter P_0)
	{
		J6WbF4ERN2 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public dgVeKktMM6KMHdLnV4m bTjbruwZue()
	{
		return kJfbZTCaCk;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void YTlboFWkSt(dgVeKktMM6KMHdLnV4m P_0)
	{
		kJfbZTCaCk = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public IAGVParameter kpDb49tlZJ()
	{
		return UAwbd6FUZS;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void lX6bhP3B4a(IAGVParameter P_0)
	{
		UAwbd6FUZS = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public LaserSetting KCDbYm0r8u()
	{
		return p9WbIkp9qw;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void rMJbgIVCZD(LaserSetting P_0)
	{
		p9WbIkp9qw = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public RearLaserSetting gXsba3nkvJ()
	{
		return RTQHTlP0dj;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void w7MbpbKQF5(RearLaserSetting P_0)
	{
		RTQHTlP0dj = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public Dictionary<string, string> cDdbQv0IBt()
	{
		return uxNHU6HY24;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	internal void qb9bGwOTGd(Dictionary<string, string> P_0)
	{
		uxNHU6HY24 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AutomatedGuidedVehicle()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		BbHbKhi53D = new ConcurrentStack<IRunStatus>();
		eneHipNMiR = LogManager.GetLogger("AGV");
		QfwHtKASkS = new AutoActuator();
		hK7HRdJ2WO = new Stopwatch();
		base._002Ector();
		rMJbgIVCZD(new LaserSetting());
		w7MbpbKQF5(new RearLaserSetting());
		if (PathManager.afDegGdtNy().FYZeWs8isZ())
		{
			aWZbenWbGH("PathManager initialized");
		}
		else
		{
			eneHipNMiR.Error("PathManager initialize fail");
		}
		if (MockCenter.kZCj7KQNs1())
		{
			MockCenter mockCenter = new MockCenter();
			PostureAnalyser = mockCenter.PostureAnalyser;
			MotionControl = mockCenter.MotionControl;
			lX6bhP3B4a(mockCenter.QkTjuXmJLf());
		}
		else
		{
			PostureAnalyserBase.Frequency = AGV.Sensor.SencerManager.Manager.Frequency;
			PostureAnalyser = PostureAnalyserBase.Create(Predefine.MoseQkpfFD().PostureAnalyser);
			if (PostureAnalyser is PostureAnalyserBase)
			{
				foreach (int errorCode in (PostureAnalyser as PostureAnalyserBase).ErrorCodes)
				{
					BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp(errorCode));
				}
			}
			MotionControl = MotionControlFactory.GXVpKBNUcf();
			lX6bhP3B4a(new AGVParameter());
		}
		YTlboFWkSt(new BeforehandRegionControl());
		NhJbJTTx9F(new SimpleRecorder());
		U9ib5y2E4Z().Config();
		PrepareStatus prepareStatus = new PrepareStatus();
		T0tbunZNgE = prepareStatus.vaDp8AW6AP().ToArray();
		TCfbqIOFUT(prepareStatus);
		MultilingualHelper.CreateInstance().DynamicSwitchingLanguage(Language.Chinese);
		NrLb9Q0rZM(new CommunicationWithControlCenter());
		cKUbzNf3sn = new SafetyHelper();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Snse71nuic()
	{
		TcpServer.Init();
		aWqbcv21Ko = new Thread(m2eeZiQeYp);
		aWqbcv21Ko.Start();
		System.Threading.Tasks.Task.Run([MethodImpl(MethodImplOptions.NoInlining)] [AsyncStateMachine(typeof(R449rUNJw8QWhxXMfDl))] () =>
		{
			_003C_003Ec.AutomatedGuidedVehicle_nested stateMachine = default(_003C_003Ec.AutomatedGuidedVehicle_nested);
			stateMachine.wBy16y6neA = AsyncTaskMethodBuilder.Create();
			stateMachine.zkh1XOhZTK = -1;
			stateMachine.wBy16y6neA.Start(ref stateMachine);
			return stateMachine.wBy16y6neA.Task;
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void m2eeZiQeYp()
	{
		aWZbenWbGH("State:Loop Start");
		IMessageHelper messageHelper = AGV.Actuator.ActuatorManager.Manager.MessageHelper;
		Diagnoser.Initialize();
		AGV.Actuator.ActuatorManager.Manager.Action();
		if (Predefine.MoseQkpfFD().UseWcf)
		{
			YOledkN4fc();
		}
		while (true)
		{
			QGkbRec5Tg();
			Y3pbUcM2BB();
			Message message = messageHelper.ReadMessage();
			utMbACtJbR("read message", 20);
			if (message == null)
			{
				if (jm7ezcjidC())
				{
					break;
				}
			}
			else if (z9MeIouRIV(message))
			{
				break;
			}
		}
		aWZbenWbGH("Start Close");
		BreakdownManager.LalQzPqFBI().fD2QSR57Zn();
		AGV.Sensor.SencerManager.Manager.Close();
		aWZbenWbGH("SencerManager Closed");
		AGV.Actuator.ActuatorManager.Manager.Close();
		aWZbenWbGH("ActuatorManager Closed");
		messageHelper.Close();
		aWZbenWbGH("MessageHelper Closed");
		PostureAnalyser.Stop();
		aWZbenWbGH("PostureAnalyser Stop");
		aWZbenWbGH("Environment Exiting");
		Environment.Exit(0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void YOledkN4fc()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		DXXH83FYLY = new ServiceHost(typeof(TaskService), new Uri[1] { AcaHAasCB0 });
		ServiceMetadataBehavior val = new ServiceMetadataBehavior();
		val.HttpGetEnabled = true;
		val.MetadataExporter.PolicyVersion = PolicyVersion.Policy15;
		((Collection<IServiceBehavior>)(object)((ServiceHostBase)DXXH83FYLY).Description.Behaviors).Add((IServiceBehavior)(object)val);
		((CommunicationObject)DXXH83FYLY).Open();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool z9MeIouRIV(Message P_0)
	{
		CdJHNJAFMq = 0;
		snebsTmXBZ = ygfbPDXtbV().X22QHZ1fXk();
		jS8bENP4Yt = (KWfQeLGPsL366ktBZq)1;
		MaxLiftVelocity = 0.5;
		cKUbzNf3sn.LoopInit();
		cKUbzNf3sn.refresh();
		Y3pbUcM2BB();
		AGV.Sensor.SencerManager.Manager.Refresh(P_0);
		utMbACtJbR("refresh sensor manager", 10);
		Y3pbUcM2BB();
		DiagnosisBreakdownTester.Test(Diagnoser.Diagnose());
		BreakdownManager.LalQzPqFBI().Refresh();
		BreakdownManager.LalQzPqFBI().dc5QImKuVc();
		utMbACtJbR("refresh breakdown manager", 10);
		Y3pbUcM2BB();
		PostureAnalyser.Refresh(P_0.DataTime, kpDb49tlZJ());
		if (PostureAnalyser is PostureAnalyserBase)
		{
			foreach (int errorCode in (PostureAnalyser as PostureAnalyserBase).ErrorCodes)
			{
				BreakdownManager.LalQzPqFBI().Ih8Q7suDqD(ErrorCodeDictionary.Dictionary.LookUp(errorCode));
			}
		}
		utMbACtJbR("refresh posture analyser", 10);
		Y3pbUcM2BB();
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(QfwHtKASkS.SoZeBRcN7H());
		utMbACtJbR("refresh auto actuator", 10);
		Y3pbUcM2BB();
		bool num = yoibTEKiig();
		utMbACtJbR("refresh state machine", 10);
		if (num)
		{
			return true;
		}
		Y3pbUcM2BB();
		bTjbruwZue().Refresh(KNRbkBLh4g().RunStatusType, PostureAnalyser.ArmPosture, PostureAnalyser.District);
		nyNbHxPfRm(snebsTmXBZ);
		YlAbwdaQ11(jS8bENP4Yt);
		utMbACtJbR("refresh region control", 10);
		Y3pbUcM2BB();
		IEnumerable<OutputCode> outputCodes = MotionControl.NnxVQ3f0xS1(KNRbkBLh4g().RunStatusType, kpDb49tlZJ(), snebsTmXBZ);
		utMbACtJbR("refresh motion control", 10);
		Y3pbUcM2BB();
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(outputCodes);
		KCDbYm0r8u().SfUH6WWou8();
		gXsba3nkvJ().jkBtJyxllm();
		if (Mute)
		{
			List<OutputCode> list = new List<OutputCode>();
			list.Add(new OutputCode
			{
				OutputType = OutputType.PlaySound,
				Value = 0.0
			});
			AGV.Actuator.ActuatorManager.Manager.MakeOutput(list);
		}
		AGV.Actuator.ActuatorManager.Manager.Action();
		utMbACtJbR("refresh actuators", 10);
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool jm7ezcjidC()
	{
		CdJHNJAFMq++;
		if (CdJHNJAFMq > 100)
		{
			eneHipNMiR.Error("无法接收到单片机信息，发送空消息");
			if (Mute)
			{
				List<OutputCode> list = new List<OutputCode>();
				list.Add(new OutputCode
				{
					OutputType = OutputType.PlaySound,
					Value = 0.0
				});
				AGV.Actuator.ActuatorManager.Manager.MakeOutput(list);
			}
			AGV.Actuator.ActuatorManager.Manager.Action();
			CdJHNJAFMq = 2;
		}
		if (CdJHNJAFMq > 2)
		{
			eneHipNMiR.Error("abnormal loop");
			Y3pbUcM2BB();
			DiagnosisBreakdownTester.Test(Diagnoser.Diagnose());
			BreakdownManager.LalQzPqFBI().Refresh();
			utMbACtJbR("refresh breakdown manager", 10);
			Y3pbUcM2BB();
			bool num = yoibTEKiig();
			utMbACtJbR("refresh state machine", 10);
			if (num)
			{
				return true;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool yoibTEKiig()
	{
		IRunStatus runStatus;
		if ((runStatus = KNRbkBLh4g().Interrupt()) != null)
		{
			MotionControl.qntpJhVr8i();
			BbHbKhi53D.Push(KNRbkBLh4g());
			TCfbqIOFUT(runStatus);
		}
		else if ((runStatus = KNRbkBLh4g().TransForm()) != null)
		{
			MotionControl.qntpJhVr8i();
			TCfbqIOFUT(runStatus);
		}
		if (KNRbkBLh4g().TryComplete())
		{
			MotionControl.qntpJhVr8i();
			if (KNRbkBLh4g().RunStatusType == RunStatusType.Halt || !BbHbKhi53D.TryPop(out var result))
			{
				return true;
			}
			TCfbqIOFUT(result);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Y3pbUcM2BB()
	{
		hK7HRdJ2WO.Reset();
		hK7HRdJ2WO.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void utMbACtJbR(string P_0, int P_1 = 0)
	{
		hK7HRdJ2WO.Stop();
		if (hK7HRdJ2WO.ElapsedMilliseconds >= P_1 && Predefine.MoseQkpfFD().ProcessTimeVerbose)
		{
			eneHipNMiR.Error(P_0 + $", {hK7HRdJ2WO.ElapsedMilliseconds},ms");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public z3BhX8A7cWWMh32cd5Y UeHb8KbKyi()
	{
		if (KNRbkBLh4g() is AutoStatus autoStatus)
		{
			return autoStatus.Task;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public z3BhX8A7cWWMh32cd5Y MJWbihxvDx()
	{
		if (KNRbkBLh4g().RunStatusType == RunStatusType.Breakdown)
		{
			AutoStatus autoStatus = BbHbKhi53D.OfType<AutoStatus>().FirstOrDefault();
			if (autoStatus != null)
			{
				return autoStatus.Task;
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public z3BhX8A7cWWMh32cd5Y Y40bt9954L()
	{
		if (KNRbkBLh4g().RunStatusType == RunStatusType.Manual)
		{
			AutoStatus autoStatus = BbHbKhi53D.OfType<AutoStatus>().FirstOrDefault();
			if (autoStatus != null)
			{
				return autoStatus.Task;
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AutoStatus c3EbN3JMqK()
	{
		if (KNRbkBLh4g().RunStatusType == RunStatusType.Breakdown)
		{
			return BbHbKhi53D.OfType<AutoStatus>().FirstOrDefault();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void QGkbRec5Tg()
	{
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(T0tbunZNgE);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void aWZbenWbGH(string P_0)
	{
		if (eneHipNMiR.IsDebugEnabled)
		{
			eneHipNMiR.Debug(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static AutomatedGuidedVehicle()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		AcaHAasCB0 = new Uri("http://localhost:8080/api");
	}
}
