using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.ActuatorTransform;
using AGV.Data;
using AGV.Messages;
using vtkmKOytRNBvqhRD8P;

namespace AGV.Actuator;

public abstract class ActuatorManager : IActuatorManager
{
	[CompilerGenerated]
	private static string CMfQXQCYYB;

	[CompilerGenerated]
	private static string Fi6QkP9Qr1;

	[CompilerGenerated]
	private IMessageHelper ub7QHqZGXm;

	[CompilerGenerated]
	private static IActuatorManager TfcQgLOvtK;

	[CompilerGenerated]
	private Dictionary<OutputType, IActuator> fNBQaDKcjx;

	[CompilerGenerated]
	private IList<ActuatorTransformBase> YunQwODqMP;

	[CompilerGenerated]
	private byte[] EcKQ1lPP59;

	private List<OutputCode> JWfQhFERQ3;

	private List<OutputCode> MJ1QAiK54A;

	[CompilerGenerated]
	private int CaMQn5AMi9;

	[CompilerGenerated]
	private string bCOQuiYXvl;

	[CompilerGenerated]
	private IEnumerable<IActuator> h6oQd7siTF;

	protected static string MainConfigFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return CMfQXQCYYB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			CMfQXQCYYB = value;
		}
	}

	protected static string AidConfigFile
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Fi6QkP9Qr1;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Fi6QkP9Qr1 = value;
		}
	}

	public IMessageHelper MessageHelper
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return ub7QHqZGXm;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			ub7QHqZGXm = value;
		}
	}

	public static IActuatorManager Manager
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TfcQgLOvtK;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			TfcQgLOvtK = value;
		}
	}

	protected Dictionary<OutputType, IActuator> Transacter
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return fNBQaDKcjx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			fNBQaDKcjx = value;
		}
	}

	protected IList<ActuatorTransformBase> ActuatorTransforms
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return YunQwODqMP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			YunQwODqMP = value;
		}
	}

	protected byte[] Data
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return EcKQ1lPP59;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			EcKQ1lPP59 = value;
		}
	}

	public IEnumerable<OutputCode> LastOutputCodes
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return MJ1QAiK54A;
		}
	}

	public int FrameLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return CaMQn5AMi9;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			CaMQn5AMi9 = value;
		}
	}

	public string BoardName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return bCOQuiYXvl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			bCOQuiYXvl = value;
		}
	}

	public IEnumerable<IActuator> Devices
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return h6oQd7siTF;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			h6oQd7siTF = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static ActuatorManager()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		MainConfigFile = Configurable.SearchConfigFile("Actuators");
		AidConfigFile = Configurable.SearchConfigFile("AidActuators");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected ActuatorManager()
	{
		FFUuCACdneEFOJFqE2.AQhPTVCzIMxNd();
		JWfQhFERQ3 = new List<OutputCode>();
		MJ1QAiK54A = new List<OutputCode>();
		base._002Ector();
	}

	public abstract void Initialize();

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void Load(IEnumerable<IActuator> actuators)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void MakeOutput(IEnumerable<OutputCode> outputCodes)
	{
		JWfQhFERQ3.AddRange(outputCodes);
		List<OutputCode> list = new List<OutputCode>();
		foreach (OutputCode outputCode in outputCodes)
		{
			bool flag = false;
			foreach (ActuatorTransformBase actuatorTransform in ActuatorTransforms)
			{
				if (actuatorTransform.CanTransform(outputCode))
				{
					list.AddRange(actuatorTransform.Transform(outputCode));
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(outputCode);
			}
		}
		foreach (OutputCode item in list)
		{
			if (Transacter.ContainsKey(item.OutputType))
			{
				Transacter[item.OutputType].Apply(item);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected byte[] GetOutput()
	{
		Interlocked.Exchange(ref MJ1QAiK54A, JWfQhFERQ3);
		Interlocked.Exchange(ref JWfQhFERQ3, new List<OutputCode>());
		int num = 0;
		foreach (IActuator device in Devices)
		{
			num += device.CopyTo(Data, num);
		}
		foreach (IActuator device2 in Devices)
		{
			device2.Clear();
		}
		return Data.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void Action()
	{
		foreach (ActuatorTransformBase actuatorTransform in ActuatorTransforms)
		{
			actuatorTransform.Refresh();
		}
		foreach (IActuator device in Devices)
		{
			device.Action();
		}
		byte[] output = GetOutput();
		MessageHelper.WriteMessage(output);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Close()
	{
		foreach (IActuator device in Devices)
		{
			device.Close();
		}
		Action();
	}
}
