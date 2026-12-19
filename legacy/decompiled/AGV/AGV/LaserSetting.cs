using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml;
using AGV.Actuator;
using AGV.Data;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV;

internal class LaserSetting
{
	private class LaserChannel : RunStatusCondition
	{
		[CompilerGenerated]
		private int Tg8Mkp0tGp;

		[CompilerGenerated]
		private int HOCMqAglZP;

		[CompilerGenerated]
		private int cWEMln6Upb;

		[CompilerGenerated]
		private int I6fM5rgemG;

		private string sQVMJ55bIO;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public int qCrMt3o9Wr()
		{
			return Tg8Mkp0tGp;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void nauMNsRw9B(int P_0)
		{
			Tg8Mkp0tGp = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public int OZiMeIBtDR()
		{
			return HOCMqAglZP;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void ixkMbiPI6t(int P_0)
		{
			HOCMqAglZP = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public int SH1MjMVvEP()
		{
			return cWEMln6Upb;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void ctOMBgtXOf(int P_0)
		{
			cWEMln6Upb = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public int wFdMyZ3M1a()
		{
			return I6fM5rgemG;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		private void ISBM3e2HDJ(int P_0)
		{
			I6fM5rgemG = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected override void LoadSpecial(XmlElement P_0)
		{
			nauMNsRw9B(this.GetIntegerFromSubElement(P_0, "左激光通道"));
			ixkMbiPI6t(this.GetIntegerFromSubElement(P_0, "右激光通道"));
			ctOMBgtXOf(this.GetIntegerFromSubElement(P_0, "前激光通道"));
			ISBM3e2HDJ(this.GetIntegerFromSubElement(P_0, "后激光通道"));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public override string ToString()
		{
			if (sQVMJ55bIO == null)
			{
				sQVMJ55bIO = qCrMt3o9Wr() + "," + OZiMeIBtDR() + "," + SH1MjMVvEP() + "," + wFdMyZ3M1a();
			}
			return sQVMJ55bIO;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public LaserChannel()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	private FileChangeWatch aENHxWCxhK;

	private PostureRegionConfigs<LaserChannel> PBsH0q6LDH;

	private LaserChannel aMGHrvYrPZ;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LaserSetting()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		Ci5H9ZionA();
		aENHxWCxhK = new FileChangeWatch("Config\\激光通道.config", [MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			Ci5H9ZionA();
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Ci5H9ZionA()
	{
		PostureRegionConfigs<LaserChannel> value = new PostureRegionConfigs<LaserChannel>("Config\\激光通道.config");
		Interlocked.Exchange(ref PBsH0q6LDH, value);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string X4BHXlvdQW()
	{
		if (aMGHrvYrPZ == null)
		{
			return "";
		}
		return aMGHrvYrPZ.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SfUH6WWou8()
	{
		if (!PBsH0q6LDH.GhwejCucwC(out var first))
		{
			first = PBsH0q6LDH.First;
		}
		aMGHrvYrPZ = first;
		OutputCode[] outputCodes = new OutputCode[4]
		{
			new OutputCode
			{
				OutputType = OutputType.LaserLeft,
				Value = aMGHrvYrPZ.qCrMt3o9Wr()
			},
			new OutputCode
			{
				OutputType = OutputType.LaserRight,
				Value = aMGHrvYrPZ.OZiMeIBtDR()
			},
			new OutputCode
			{
				OutputType = OutputType.LaserFront,
				Value = aMGHrvYrPZ.SH1MjMVvEP()
			},
			new OutputCode
			{
				OutputType = OutputType.LaserBack,
				Value = aMGHrvYrPZ.wFdMyZ3M1a()
			}
		};
		AGV.Actuator.ActuatorManager.Manager.MakeOutput(outputCodes);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void KILHLFPlv8()
	{
		Ci5H9ZionA();
	}
}
