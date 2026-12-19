using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using AGV.Data;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Mock;

internal class MockConfigurable : Configurable
{
	[CompilerGenerated]
	private Posture u3XBkinqqG;

	[CompilerGenerated]
	private double OnJBqxbDaC;

	[CompilerGenerated]
	private double Dq1BlHl3oh;

	[CompilerGenerated]
	private double tOQB5vkgbl;

	[CompilerGenerated]
	private int dxABJlYxcI;

	[CompilerGenerated]
	private double LMYB2dC4I6;

	[CompilerGenerated]
	private byte[] hF8BPckuhI;

	private string Qc1B9X72y9;

	public Posture OriginalPosture
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return u3XBkinqqG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			u3XBkinqqG = posture;
		}
	}

	public double TurningVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return OnJBqxbDaC;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			OnJBqxbDaC = onJBqxbDaC;
		}
	}

	public double StraightVelocity
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Dq1BlHl3oh;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Dq1BlHl3oh = dq1BlHl3oh;
		}
	}

	public double CarryLiftUpTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tOQB5vkgbl;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			tOQB5vkgbl = num;
		}
	}

	public int FrequencyMutiplier
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return dxABJlYxcI;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			dxABJlYxcI = num;
		}
	}

	public double CarryLiftDownTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return LMYB2dC4I6;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			LMYB2dC4I6 = lMYB2dC4I;
		}
	}

	public byte[] MessageData
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return hF8BPckuhI;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			hF8BPckuhI = array;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MockConfigurable()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void LoadConfigFile(string P_0)
	{
		Qc1B9X72y9 = P_0;
		base.LoadConfigFile(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void LoadConfig(IDictionary<string, string> P_0)
	{
		base.LoadConfig(P_0);
		OriginalPosture = Posture.Parse(Configurable.GetStringValue(P_0, "OriginalPosture"));
		TurningVelocity = Configurable.GetDoubleValue(P_0, "TurningVelocity");
		StraightVelocity = Configurable.GetDoubleValue(P_0, "StraightVelocity");
		CarryLiftUpTime = Configurable.GetDoubleValue(P_0, "CarryLiftUpTime");
		CarryLiftDownTime = Configurable.GetDoubleValue(P_0, "CarryLiftDownTime");
		FrequencyMutiplier = (int)Configurable.GetDoubleValue(P_0, "FrequencyMutiplier");
		string stringValue = Configurable.GetStringValue(P_0, "MessageData");
		byte[] array = new byte[stringValue.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = byte.Parse(stringValue.Substring(2 * i, 2), NumberStyles.HexNumber);
		}
		MessageData = array;
	}
}
