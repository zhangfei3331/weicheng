using System;
using System.Runtime.CompilerServices;
using AGV.Sensor;
using hNVhfoNY7cpAMwaF6Si;
using zy72Pct6nXGrmtZSvYn;

namespace AGV.Mock;

internal class MockLiftTransactor
{
	[CompilerGenerated]
	private MockConfigurable H9FBYCBkl3;

	private MockAGVParameter LleBgf8y2S;

	private MockMotionControl F5yBf9Rvu2;

	private int m1kBaE5xiI;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public MockConfigurable FaQB4Gw1iC()
	{
		return H9FBYCBkl3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void uLsBhpQ5fW(MockConfigurable P_0)
	{
		H9FBYCBkl3 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockLiftTransactor(MockAGVParameter P_0, MockMotionControl P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		LleBgf8y2S = P_0;
		F5yBf9Rvu2 = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void i9xBXHCOFV()
	{
		if (Predefine.AGVType == AGVType.Carry)
		{
			Uh5B67EHmo();
		}
		else
		{
			cSQBLiaeWv();
		}
		F5yBf9Rvu2.I8DwsfDcdP(_0020: false);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Uh5B67EHmo()
	{
		if (F5yBf9Rvu2.IKOwMAw8Il())
		{
			m1kBaE5xiI = 0;
		}
		m1kBaE5xiI++;
		if (F5yBf9Rvu2.hxbwhbXqZw() == bbpavutXqf2eCtCQKPT.Top)
		{
			if ((double)m1kBaE5xiI > FaQB4Gw1iC().CarryLiftUpTime * 100.0)
			{
				F5yBf9Rvu2.mgAwDhQT2X(_0020: true);
				LleBgf8y2S.ArmTop = true;
				LleBgf8y2S.ArmButtom = false;
			}
			else
			{
				LleBgf8y2S.ArmTop = true;
				LleBgf8y2S.ArmButtom = false;
			}
		}
		else if (F5yBf9Rvu2.hxbwhbXqZw() == bbpavutXqf2eCtCQKPT.Bottom)
		{
			if ((double)m1kBaE5xiI > FaQB4Gw1iC().CarryLiftDownTime * 100.0)
			{
				F5yBf9Rvu2.mgAwDhQT2X(_0020: true);
				LleBgf8y2S.ArmTop = false;
				LleBgf8y2S.ArmButtom = true;
			}
			else
			{
				LleBgf8y2S.ArmTop = true;
				LleBgf8y2S.ArmButtom = false;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void cSQBLiaeWv()
	{
		switch (F5yBf9Rvu2.GLXwgRSw82())
		{
		case ForkChannel.X:
			uuJBxUYisw();
			break;
		case ForkChannel.Y:
			eEqB0Mkio7();
			break;
		case ForkChannel.Z:
			HGEBrLk9cY();
			break;
		case ForkChannel.C:
			H15BoUU4R4();
			break;
		case ForkChannel.P:
			aqKBD4XbtO();
			break;
		case ForkChannel.Undefined:
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void uuJBxUYisw()
	{
		double value = F5yBf9Rvu2.hbJwp8mLK8() - LleBgf8y2S.LiftX;
		double num = F5yBf9Rvu2.MaxLiftVelocity / (double)AGV.Sensor.SencerManager.Manager.Frequency;
		if (Math.Abs(value) < num)
		{
			LleBgf8y2S.LiftX = F5yBf9Rvu2.hbJwp8mLK8();
			F5yBf9Rvu2.mgAwDhQT2X(_0020: true);
		}
		else
		{
			LleBgf8y2S.LiftX += (double)Math.Sign(value) * num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void eEqB0Mkio7()
	{
		double value = F5yBf9Rvu2.hbJwp8mLK8() - LleBgf8y2S.LiftY;
		double num = F5yBf9Rvu2.MaxLiftVelocity / (double)AGV.Sensor.SencerManager.Manager.Frequency;
		if (Math.Abs(value) < num)
		{
			LleBgf8y2S.LiftY = F5yBf9Rvu2.hbJwp8mLK8();
			F5yBf9Rvu2.mgAwDhQT2X(_0020: true);
		}
		else
		{
			LleBgf8y2S.LiftY += (double)Math.Sign(value) * num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void HGEBrLk9cY()
	{
		double value = F5yBf9Rvu2.hbJwp8mLK8() - LleBgf8y2S.LiftHeight;
		double num = F5yBf9Rvu2.MaxLiftVelocity / (double)AGV.Sensor.SencerManager.Manager.Frequency;
		if (Math.Abs(value) < num)
		{
			LleBgf8y2S.LiftHeight = F5yBf9Rvu2.hbJwp8mLK8();
			F5yBf9Rvu2.mgAwDhQT2X(_0020: true);
		}
		else
		{
			LleBgf8y2S.LiftHeight += (double)Math.Sign(value) * num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void H15BoUU4R4()
	{
		double value = F5yBf9Rvu2.hbJwp8mLK8() - LleBgf8y2S.LiftC;
		double num = F5yBf9Rvu2.MaxLiftVelocity / (double)AGV.Sensor.SencerManager.Manager.Frequency;
		if (Math.Abs(value) < num)
		{
			LleBgf8y2S.LiftC = F5yBf9Rvu2.hbJwp8mLK8();
			F5yBf9Rvu2.mgAwDhQT2X(_0020: true);
		}
		else
		{
			LleBgf8y2S.LiftC += (double)Math.Sign(value) * num;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void aqKBD4XbtO()
	{
		double value = F5yBf9Rvu2.hbJwp8mLK8() - LleBgf8y2S.LiftP;
		double num = F5yBf9Rvu2.MaxLiftVelocity / (double)AGV.Sensor.SencerManager.Manager.Frequency;
		if (Math.Abs(value) < num)
		{
			LleBgf8y2S.LiftP = F5yBf9Rvu2.hbJwp8mLK8();
			F5yBf9Rvu2.mgAwDhQT2X(_0020: true);
		}
		else
		{
			LleBgf8y2S.LiftP += (double)Math.Sign(value) * num;
		}
	}
}
