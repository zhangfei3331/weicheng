using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AGV.Actuator;
using AGV.Sensor;
using d9AIPZABwDrr7NJMIx4;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Pallet;

internal class PalletDetectByTwoLaser : wBrLFEAjQdnR7NTQ2UG
{
	public struct Point
	{
		public double WmdM60IWwK;

		public double FbFMLUDlwk;
	}

	[CompilerGenerated]
	private bool XBJOkrE57I;

	[CompilerGenerated]
	private bool zUROqdceL3;

	[CompilerGenerated]
	private Posture I1sOlWCwBc;

	private LaserDistance PIuO5lSck2;

	private LaserDistance bx1OJxBahX;

	private Posture cYaO2vVCej;

	private bool cJYOP48pqJ;

	private Posture MBtO9YUgFt;

	private bool eMYOXjqeGj;

	private Posture lKfO6tLicY;

	private double rLAOL9qk3K;

	private Posture KQaOxd1Jjg;

	private double SZxO0ij26x;

	private Posture blOOr4UgNv;

	private double dDyOovqvLk;

	private Posture MSTODpv4VE;

	private double dMwO4wZFxu;

	private Posture W1YOh203Lv;

	private Posture igbOWhXm7A;

	private double kGEOYOQwZp;

	private double dMQOg5lnrt;

	private double lOyOfPQmm0;

	private double WjQOa8FB8h;

	private Point GRXOpNyZHE;

	private Point z5COmYPSm8;

	private Point xpPOQQDSjB;

	private Point z8xOGT3D8d;

	private bool XZtOv3N6Bc;

	private bool DNNOMJs9yT;

	private double WMOOsr4lUK;

	private double xsZO1CBr5R;

	private double OJcOEch6Dk;

	private double ybeOCRlff4;

	private double qNsOuQqjZb;

	private double BmKOc0vaw5;

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool RGAVQ9ibi8w()
	{
		return XBJOkrE57I;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void vLnOBCbJRx(bool P_0)
	{
		XBJOkrE57I = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public bool yhDVQ1V6YWw()
	{
		return zUROqdceL3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void TegOwrKUZS(bool P_0)
	{
		zUROqdceL3 = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public Posture R7kOykECk2()
	{
		return I1sOlWCwBc;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	public void cmUO3yVGU7(Posture P_0)
	{
		I1sOlWCwBc = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PalletDetectByTwoLaser()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		WMOOsr4lUK = -1.865;
		xsZO1CBr5R = -0.0805;
		OJcOEch6Dk = -0.8711;
		ybeOCRlff4 = -1.861;
		qNsOuQqjZb = 0.1102;
		BmKOc0vaw5 = -2.3575;
		base._002Ector();
		PIuO5lSck2 = AGV.Sensor.SencerManager.Manager.Devices.OfType<LaserDistance>().First([MethodImpl(MethodImplOptions.NoInlining)] (LaserDistance item) =>
		{
			return item.Function.StartsWith("RB");
		});
		bx1OJxBahX = AGV.Sensor.SencerManager.Manager.Devices.OfType<LaserDistance>().First([MethodImpl(MethodImplOptions.NoInlining)] (LaserDistance item) =>
		{
			return item.Function.StartsWith("LB");
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<OutputCode> Refresh(IAGVParameter agv)
	{
		double num = (double)PIuO5lSck2.Value * 0.0006092 - 0.5029;
		double num2 = (double)bx1OJxBahX.Value * 0.0006066 - 0.5279;
		dMQOg5lnrt = num - kGEOYOQwZp;
		WjQOa8FB8h = num2 - lOyOfPQmm0;
		if (cJYOP48pqJ)
		{
			double num3 = Math.Sqrt((agv.Posture.X - cYaO2vVCej.X) * (agv.Posture.X - cYaO2vVCej.X) + (agv.Posture.Y - cYaO2vVCej.Y) * (agv.Posture.Y - cYaO2vVCej.Y));
			if (num3 < 0.05)
			{
				if (dMQOg5lnrt > 0.012 && dMQOg5lnrt < 0.04)
				{
					cYaO2vVCej = agv.Posture;
				}
				else if (dMQOg5lnrt > 0.04 && dMQOg5lnrt < -0.015)
				{
					cJYOP48pqJ = false;
				}
			}
			if (num3 > 0.06 && num3 < 0.15 && dMQOg5lnrt > 0.05 && kGEOYOQwZp < 1.1 && kGEOYOQwZp > 0.4 && !XZtOv3N6Bc)
			{
				lKfO6tLicY = W1YOh203Lv;
				rLAOL9qk3K = kGEOYOQwZp;
				XZtOv3N6Bc = true;
			}
			if (num3 > 1.28 && num3 < 1.55 && dMQOg5lnrt < -0.05 && num < 1.1 && num > 0.4)
			{
				KQaOxd1Jjg = agv.Posture;
				SZxO0ij26x = num;
			}
		}
		else if (dMQOg5lnrt > 0.012 && dMQOg5lnrt < 0.04 && kGEOYOQwZp > 0.4 && kGEOYOQwZp < 1.1)
		{
			cJYOP48pqJ = true;
			cYaO2vVCej = agv.Posture;
		}
		if (eMYOXjqeGj)
		{
			double num4 = Math.Sqrt((agv.Posture.X - MBtO9YUgFt.X) * (agv.Posture.X - MBtO9YUgFt.X) + (agv.Posture.Y - MBtO9YUgFt.Y) * (agv.Posture.Y - MBtO9YUgFt.Y));
			if (num4 < 0.05)
			{
				if (WjQOa8FB8h > 0.012 && WjQOa8FB8h < 0.04)
				{
					MBtO9YUgFt = agv.Posture;
				}
				else if (WjQOa8FB8h > 0.04 && WjQOa8FB8h < -0.015)
				{
					eMYOXjqeGj = false;
				}
			}
			if (num4 > 0.06 && num4 < 0.15 && WjQOa8FB8h > 0.05 && lOyOfPQmm0 > 0.4 && lOyOfPQmm0 < 1.1 && !DNNOMJs9yT)
			{
				blOOr4UgNv = W1YOh203Lv;
				dDyOovqvLk = lOyOfPQmm0;
				DNNOMJs9yT = true;
			}
			if (num4 > 1.28 && num4 < 1.55 && WjQOa8FB8h < -0.05 && num2 > 0.4 && num2 < 1.1)
			{
				MSTODpv4VE = agv.Posture;
				dMwO4wZFxu = num2;
			}
		}
		else if (WjQOa8FB8h > 0.012 && WjQOa8FB8h < 0.04 && lOyOfPQmm0 > 0.4 && lOyOfPQmm0 < 1.1)
		{
			eMYOXjqeGj = true;
			MBtO9YUgFt = agv.Posture;
		}
		if (num > 0.02)
		{
			kGEOYOQwZp = num;
		}
		if (num2 > 0.02)
		{
			lOyOfPQmm0 = num2;
		}
		W1YOh203Lv = agv.Posture;
		return Enumerable.Empty<OutputCode>();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Reset()
	{
		vLnOBCbJRx(_0020: false);
		cmUO3yVGU7(default(Posture));
		kGEOYOQwZp = 2.0;
		lOyOfPQmm0 = 2.0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Posture Stop(IAGVParameter P_0)
	{
		igbOWhXm7A = P_0.Posture;
		GRXOpNyZHE = FF2ORxSQGl(lKfO6tLicY, igbOWhXm7A, rLAOL9qk3K);
		xpPOQQDSjB = FF2ORxSQGl(KQaOxd1Jjg, igbOWhXm7A, SZxO0ij26x);
		z5COmYPSm8 = t2XONXkT3h(blOOr4UgNv, igbOWhXm7A, dDyOovqvLk);
		z8xOGT3D8d = t2XONXkT3h(MSTODpv4VE, igbOWhXm7A, dMwO4wZFxu);
		int[] array = TdtObjCC1H();
		if (array == null)
		{
			cmUO3yVGU7(new Posture(0.0, 0.0, 0.0));
		}
		else
		{
			Matrix matrix = agNOeMc9Kp(array);
			double num = matrix.c4N3nTR3BZ(0, 0) - -0.64;
			double num2 = matrix.c4N3nTR3BZ(1, 0) - 0.015;
			double num3 = Math.Asin(matrix.c4N3nTR3BZ(2, 0));
			if (num > 0.08 || num2 > 0.15 || num2 < -0.15 || num3 > 0.25 || num3 < -0.25)
			{
				cmUO3yVGU7(new Posture(0.0, 0.0, 0.0));
			}
			else
			{
				cmUO3yVGU7(new Posture(num, num2, num3));
			}
		}
		return R7kOykECk2();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Point t2XONXkT3h(Posture P_0, Posture P_1, double P_2)
	{
		Point result = default(Point);
		double num = WMOOsr4lUK + P_2 * Math.Sin(OJcOEch6Dk);
		double num2 = xsZO1CBr5R + P_2 * Math.Cos(OJcOEch6Dk);
		result.WmdM60IWwK = (P_0.X - P_1.X) * Math.Cos(P_1.Theata) + (P_0.Y - P_1.Y) * Math.Sin(P_1.Theata) + num * Math.Cos(P_1.Theata - P_0.Theata) + num2 * Math.Sin(P_1.Theata - P_0.Theata);
		result.FbFMLUDlwk = (0.0 - (P_0.X - P_1.X)) * Math.Sin(P_1.Theata) + (P_0.Y - P_1.Y) * Math.Cos(P_1.Theata) - num * Math.Sin(P_1.Theata - P_0.Theata) + num2 * Math.Cos(P_1.Theata - P_0.Theata);
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Point FF2ORxSQGl(Posture P_0, Posture P_1, double P_2)
	{
		double num = ybeOCRlff4 + P_2 * Math.Sin(BmKOc0vaw5);
		double num2 = qNsOuQqjZb + P_2 * Math.Cos(BmKOc0vaw5);
		Point result = default(Point);
		result.WmdM60IWwK = (P_0.X - P_1.X) * Math.Cos(P_1.Theata) + (P_0.Y - P_1.Y) * Math.Sin(P_1.Theata) + num * Math.Cos(P_1.Theata - P_0.Theata) + num2 * Math.Sin(P_1.Theata - P_0.Theata);
		result.FbFMLUDlwk = (0.0 - (P_0.X - P_1.X)) * Math.Sin(P_1.Theata) + (P_0.Y - P_1.Y) * Math.Cos(P_1.Theata) - num * Math.Sin(P_1.Theata - P_0.Theata) + num2 * Math.Cos(P_1.Theata - P_0.Theata);
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Matrix agNOeMc9Kp(int[] P_0)
	{
		double num = 0.93;
		double num2 = 0.16;
		double num3 = 1.42;
		double[,] obj = new double[8, 4]
		{
			{ 1.0, 0.0, 0.0, 0.0 },
			{ 0.0, 1.0, 0.0, 0.0 },
			{ 1.0, 0.0, 0.0, 0.0 },
			{ 0.0, 1.0, 0.0, 0.0 },
			{ 1.0, 0.0, 0.0, 0.0 },
			{ 0.0, 1.0, 0.0, 0.0 },
			{ 1.0, 0.0, 0.0, 0.0 },
			{ 0.0, 1.0, 0.0, 0.0 }
		};
		obj[0, 2] = num / 2.0;
		obj[0, 3] = 0.0 - num2;
		obj[1, 2] = 0.0 - num2;
		obj[1, 3] = (0.0 - num) / 2.0;
		obj[2, 2] = (0.0 - num) / 2.0;
		obj[2, 3] = 0.0 - num2;
		obj[3, 2] = 0.0 - num2;
		obj[3, 3] = num / 2.0;
		obj[4, 2] = num / 2.0;
		obj[4, 3] = 0.0 - num3;
		obj[5, 2] = 0.0 - num3;
		obj[5, 3] = (0.0 - num) / 2.0;
		obj[6, 2] = (0.0 - num) / 2.0;
		obj[6, 3] = 0.0 - num3;
		obj[7, 2] = 0.0 - num3;
		obj[7, 3] = num / 2.0;
		double[,] array = obj;
		double[,] array2 = new double[8, 1]
		{
			{ GRXOpNyZHE.WmdM60IWwK },
			{ GRXOpNyZHE.FbFMLUDlwk },
			{ z5COmYPSm8.WmdM60IWwK },
			{ z5COmYPSm8.FbFMLUDlwk },
			{ xpPOQQDSjB.WmdM60IWwK },
			{ xpPOQQDSjB.FbFMLUDlwk },
			{ z8xOGT3D8d.WmdM60IWwK },
			{ z8xOGT3D8d.FbFMLUDlwk }
		};
		new Matrix(4, 1);
		Matrix matrix = new Matrix(array);
		Matrix matrix2 = new Matrix(array2);
		Matrix matrix3 = Matrix.oKA3KNFVdM(matrix, P_0);
		matrix2 = Matrix.oKA3KNFVdM(matrix2, P_0);
		return Matrix.Wl33VWYWyr(matrix3) * matrix2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private int[] TdtObjCC1H()
	{
		double num = mYFOjZWGHB(GRXOpNyZHE, z5COmYPSm8);
		double num2 = mYFOjZWGHB(GRXOpNyZHE, xpPOQQDSjB);
		double num3 = mYFOjZWGHB(GRXOpNyZHE, z8xOGT3D8d);
		double num4 = mYFOjZWGHB(z5COmYPSm8, xpPOQQDSjB);
		double num5 = mYFOjZWGHB(z5COmYPSm8, z8xOGT3D8d);
		double num6 = mYFOjZWGHB(xpPOQQDSjB, z8xOGT3D8d);
		if (LyDOHIVy7q(num, 0.93) && LyDOHIVy7q(num5, 1.26) && LyDOHIVy7q(num3, 1.56))
		{
			if (LyDOHIVy7q(num2, 1.26) && LyDOHIVy7q(num6, 0.92))
			{
				return new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 };
			}
			return new int[6] { 0, 1, 2, 3, 6, 7 };
		}
		if (LyDOHIVy7q(num, 0.92) && LyDOHIVy7q(num2, 1.26) && LyDOHIVy7q(num4, 1.56))
		{
			return new int[6] { 0, 1, 2, 3, 4, 5 };
		}
		if (LyDOHIVy7q(num2, 1.26) && LyDOHIVy7q(num3, 1.56) && LyDOHIVy7q(num6, 0.92))
		{
			return new int[6] { 0, 1, 4, 5, 6, 7 };
		}
		if (LyDOHIVy7q(num4, 1.56) && LyDOHIVy7q(num5, 1.26) && LyDOHIVy7q(num6, 0.92))
		{
			return new int[6] { 2, 3, 4, 5, 6, 7 };
		}
		if (LyDOHIVy7q(num, 0.92))
		{
			return new int[4] { 0, 1, 2, 3 };
		}
		if (LyDOHIVy7q(num2, 1.26))
		{
			return new int[4] { 0, 1, 4, 5 };
		}
		if (LyDOHIVy7q(num5, 1.26))
		{
			return new int[4] { 2, 3, 6, 7 };
		}
		if (LyDOHIVy7q(num6, 0.92))
		{
			return new int[4] { 4, 5, 6, 7 };
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool LyDOHIVy7q(double P_0, double P_1)
	{
		if (P_0 > P_1 - 0.05)
		{
			return P_0 < P_1 + 0.05;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double mYFOjZWGHB(Point P_0, Point P_1)
	{
		return Math.Sqrt((P_0.WmdM60IWwK - P_1.WmdM60IWwK) * (P_0.WmdM60IWwK - P_1.WmdM60IWwK) + (P_0.FbFMLUDlwk - P_1.FbFMLUDlwk) * (P_0.FbFMLUDlwk - P_1.FbFMLUDlwk));
	}
}
