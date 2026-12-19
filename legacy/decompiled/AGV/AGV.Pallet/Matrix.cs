using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Pallet;

[DefaultMember("Item")]
internal class Matrix
{
	private double[,] vZwO8xhrqt;

	private int RZqOioj5c9;

	private int rrxOtF68Hh;

	public int Width
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return rrxOtF68Hh;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Matrix(int P_0, int P_1)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		RZqOioj5c9 = P_0;
		rrxOtF68Hh = P_1;
		vZwO8xhrqt = new double[P_0, P_1];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public double c4N3nTR3BZ(int P_0, int P_1)
	{
		return vZwO8xhrqt[P_0, P_1];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public void HRE376B4YA(int P_0, int P_1, double P_2)
	{
		vZwO8xhrqt[P_0, P_1] = P_2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public double[,] dDL3daF6Ar()
	{
		return vZwO8xhrqt;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public void hn93IsWjyy(double[,] P_0)
	{
		vZwO8xhrqt = P_0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Matrix(double[,] P_0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		RZqOioj5c9 = P_0.GetLength(0);
		rrxOtF68Hh = P_0.GetLength(1);
		vZwO8xhrqt = new double[P_0.GetLength(0), P_0.GetLength(1)];
		for (int i = 0; i < P_0.GetLength(0); i++)
		{
			for (int j = 0; j < P_0.GetLength(1); j++)
			{
				vZwO8xhrqt[i, j] = P_0[i, j];
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	public int QOEOTufQsh()
	{
		return RZqOioj5c9;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix operator +(Matrix P_0, Matrix P_1)
	{
		if (P_0.Width != P_1.Width || P_0.QOEOTufQsh() != P_1.QOEOTufQsh())
		{
			return null;
		}
		Matrix matrix = new Matrix(P_0.QOEOTufQsh(), P_0.Width);
		for (int i = 0; i < P_0.QOEOTufQsh(); i++)
		{
			for (int j = 0; j < P_0.Width; j++)
			{
				matrix.HRE376B4YA(i, j, P_0.c4N3nTR3BZ(i, j) + P_1.c4N3nTR3BZ(i, j));
			}
		}
		return matrix;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix operator -(Matrix P_0, Matrix P_1)
	{
		if (P_0.RZqOioj5c9 != P_1.RZqOioj5c9 || P_0.rrxOtF68Hh != P_1.rrxOtF68Hh)
		{
			throw new Exception("维数不匹配！");
		}
		Matrix matrix = new Matrix(P_0.RZqOioj5c9, P_0.rrxOtF68Hh);
		for (int i = 0; i < P_0.RZqOioj5c9; i++)
		{
			for (int j = 0; j < P_0.rrxOtF68Hh; j++)
			{
				matrix.HRE376B4YA(i, j, P_0.c4N3nTR3BZ(i, j) - P_1.c4N3nTR3BZ(i, j));
			}
		}
		return matrix;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix operator *(Matrix P_0, Matrix P_1)
	{
		if (P_0.rrxOtF68Hh != P_1.RZqOioj5c9)
		{
			throw new Exception("维数不符合要求！");
		}
		Matrix matrix = new Matrix(P_0.RZqOioj5c9, P_1.rrxOtF68Hh);
		for (int i = 0; i < P_0.RZqOioj5c9; i++)
		{
			for (int j = 0; j < P_1.rrxOtF68Hh; j++)
			{
				matrix.HRE376B4YA(i, j, 0.0);
				for (int k = 0; k < P_1.RZqOioj5c9; k++)
				{
					Matrix matrix2 = matrix;
					int num = i;
					int num2 = j;
					matrix2.HRE376B4YA(num, num2, matrix2.c4N3nTR3BZ(num, num2) + P_0.c4N3nTR3BZ(i, k) * P_1.c4N3nTR3BZ(k, j));
				}
			}
		}
		return matrix;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix operator *(Matrix P_0, double P_1)
	{
		Matrix matrix = new Matrix(P_0.RZqOioj5c9, P_0.rrxOtF68Hh);
		for (int i = 0; i < P_0.RZqOioj5c9; i++)
		{
			for (int j = 0; j < P_0.rrxOtF68Hh; j++)
			{
				matrix.HRE376B4YA(i, j, P_0.c4N3nTR3BZ(i, j) * P_1);
			}
		}
		return matrix;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix VKe3pjWUpC(double[] P_0)
	{
		int num = P_0.Length;
		double[,] array = new double[num, num];
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				array[i, j] = 0.0;
				if (i == j)
				{
					array[i, j] = P_0[num2];
					num2++;
				}
			}
		}
		return new Matrix(array);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix wXO3mI9Vvt(Matrix P_0)
	{
		Matrix matrix = new Matrix(P_0.rrxOtF68Hh, P_0.RZqOioj5c9);
		for (int i = 0; i < P_0.rrxOtF68Hh; i++)
		{
			for (int j = 0; j < P_0.RZqOioj5c9; j++)
			{
				matrix.HRE376B4YA(i, j, P_0.c4N3nTR3BZ(j, i));
			}
		}
		return matrix;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double[] wHR3QHJGds(Matrix P_0)
	{
		double[] array = new double[P_0.rrxOtF68Hh];
		int num = 0;
		for (int i = 0; i < P_0.RZqOioj5c9; i++)
		{
			for (int j = 0; j < P_0.rrxOtF68Hh; j++)
			{
				if (i == j)
				{
					array[num] = P_0.c4N3nTR3BZ(i, j);
					num++;
				}
			}
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix xB33GUhhoj(int P_0)
	{
		if (P_0 < 1)
		{
			throw new Exception("Identity matrix must be at least of size 1.");
		}
		Matrix matrix = new Matrix(P_0, P_0);
		for (int i = 0; i < P_0; i++)
		{
			matrix.HRE376B4YA(i, i, 1.0);
		}
		return matrix;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix Wut3v5ajdt(int P_0)
	{
		double[,] array = new double[P_0, P_0];
		for (int i = 0; i < P_0; i++)
		{
			for (int j = 0; j < P_0; j++)
			{
				array[i, j] = 1.0;
			}
		}
		return new Matrix(array);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix Up23MdETP7(double[] P_0)
	{
		double[,] array = new double[P_0.Length, 1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i, 0] = P_0[i];
		}
		return new Matrix(array);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix SvY3s9mgl1(Matrix P_0)
	{
		if (P_0.QOEOTufQsh() != P_0.Width)
		{
			return null;
		}
		Matrix matrix = new Matrix(P_0.QOEOTufQsh(), P_0.Width);
		for (int i = 0; i < matrix.QOEOTufQsh(); i++)
		{
			for (int j = 0; j < matrix.Width; j++)
			{
				matrix.HRE376B4YA(i, j, P_0.c4N3nTR3BZ(i, j));
			}
		}
		Matrix matrix2 = new Matrix(matrix.QOEOTufQsh(), matrix.Width);
		for (int k = 0; k < matrix.QOEOTufQsh(); k++)
		{
			for (int l = 0; l < matrix.Width; l++)
			{
				if (k == l)
				{
					matrix2.HRE376B4YA(k, l, 1.0);
				}
				else
				{
					matrix2.HRE376B4YA(k, l, 0.0);
				}
			}
		}
		for (int m = 0; m < matrix.QOEOTufQsh(); m++)
		{
			bool flag = false;
			for (int n = m; n < matrix.QOEOTufQsh(); n++)
			{
				if (matrix.c4N3nTR3BZ(n, m) == 0.0)
				{
					continue;
				}
				flag = true;
				if (n != m)
				{
					for (int num = 0; num < matrix.QOEOTufQsh(); num++)
					{
						double num2 = matrix.c4N3nTR3BZ(m, num);
						matrix.HRE376B4YA(m, num, matrix.c4N3nTR3BZ(n, num));
						matrix.HRE376B4YA(n, num, num2);
						num2 = matrix2.c4N3nTR3BZ(m, num);
						matrix2.HRE376B4YA(m, num, matrix2.c4N3nTR3BZ(n, num));
						matrix2.HRE376B4YA(n, num, num2);
					}
				}
				double num3 = matrix.c4N3nTR3BZ(m, m);
				for (int num4 = 0; num4 < matrix.QOEOTufQsh(); num4++)
				{
					matrix.HRE376B4YA(m, num4, matrix.c4N3nTR3BZ(m, num4) / num3);
					matrix2.HRE376B4YA(m, num4, matrix2.c4N3nTR3BZ(m, num4) / num3);
				}
				num3 = matrix.c4N3nTR3BZ(m, m);
				for (int num5 = 0; num5 < matrix.QOEOTufQsh(); num5++)
				{
					if (num5 != m)
					{
						double num6 = matrix.c4N3nTR3BZ(num5, m);
						for (int num7 = 0; num7 < matrix.QOEOTufQsh(); num7++)
						{
							Matrix matrix3 = matrix;
							int num8 = num5;
							int num9 = num7;
							matrix3.HRE376B4YA(num8, num9, matrix3.c4N3nTR3BZ(num8, num9) - num6 / num3 * matrix.c4N3nTR3BZ(m, num7));
							matrix3 = matrix2;
							num9 = num5;
							num8 = num7;
							matrix3.HRE376B4YA(num9, num8, matrix3.c4N3nTR3BZ(num9, num8) - num6 / num3 * matrix2.c4N3nTR3BZ(m, num7));
						}
					}
				}
			}
			if (!flag)
			{
				throw new Exception("行列式不可为0");
			}
		}
		return matrix2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double[,] Ho331QSWQG(Matrix P_0)
	{
		double[,] array = new double[P_0.RZqOioj5c9, P_0.rrxOtF68Hh];
		for (int i = 0; i < P_0.RZqOioj5c9; i++)
		{
			for (int j = 0; j < P_0.rrxOtF68Hh; j++)
			{
				array[i, j] = P_0.c4N3nTR3BZ(i, j);
			}
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double[] ulR3EpAo1h(Matrix P_0)
	{
		double[] array = new double[P_0.QOEOTufQsh() * P_0.Width];
		int num = 0;
		for (int i = 0; i < P_0.QOEOTufQsh(); i++)
		{
			for (int j = 0; j < P_0.Width; j++)
			{
				array[num++] = P_0.c4N3nTR3BZ(i, j);
			}
		}
		return array;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix KQH3Ch4R89(double[,] P_0, int[] P_1, int P_2, int P_3)
	{
		int num = 0;
		for (int i = 0; i < P_2; i++)
		{
			if (num < P_1.Length && i == P_1[num])
			{
				for (int j = 0; j < P_3; j++)
				{
					P_0[j, i] = 0.0;
				}
				num++;
			}
		}
		return new Matrix(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix OTO3udlygc(Matrix P_0, int[] P_1, int P_2)
	{
		if (P_2 >= P_0.rrxOtF68Hh)
		{
			throw new Exception("Can't delete column " + P_2 + " from matrix, it only has " + P_0.rrxOtF68Hh + " columns.");
		}
		double[,] array = new double[P_0.RZqOioj5c9, P_0.rrxOtF68Hh - P_2];
		int num = 0;
		for (int i = 0; i < P_0.rrxOtF68Hh; i++)
		{
			int num2 = 0;
			for (int j = 0; i != P_1[j] && j < P_2; j++)
			{
				num2++;
			}
			if (num2 == P_2)
			{
				for (int k = 0; k < P_0.RZqOioj5c9; k++)
				{
					array[k, num] = P_0.c4N3nTR3BZ(k, i);
				}
				num++;
			}
		}
		return new Matrix(array);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix YVK3cAPg3J(Matrix P_0, int[] P_1)
	{
		int length = P_1.GetLength(0);
		int rZqOioj5c = P_0.RZqOioj5c9;
		double[,] array = new double[rZqOioj5c, length];
		for (int i = 0; i < rZqOioj5c; i++)
		{
			int num = 0;
			for (int j = 0; j < length; j++)
			{
				array[i, j] = P_0.c4N3nTR3BZ(i, P_1[num]);
				num++;
			}
		}
		return new Matrix(array);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix oKA3KNFVdM(Matrix P_0, int[] P_1)
	{
		int length = P_1.GetLength(0);
		int num = P_0.rrxOtF68Hh;
		double[,] array = new double[length, num];
		for (int i = 0; i < num; i++)
		{
			int num2 = 0;
			for (int j = 0; j < length; j++)
			{
				array[j, i] = P_0.c4N3nTR3BZ(P_1[num2], i);
				num2++;
			}
		}
		return new Matrix(array);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix Wl33VWYWyr(Matrix P_0)
	{
		int rZqOioj5c = P_0.RZqOioj5c9;
		int num = P_0.rrxOtF68Hh;
		int num2 = rZqOioj5c + num;
		double[,] array = new double[rZqOioj5c, num];
		double[,] array2 = new double[rZqOioj5c, rZqOioj5c];
		double[,] array3 = new double[rZqOioj5c, num2];
		for (int i = 0; i < rZqOioj5c; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				array3[i, j] = 0.0;
			}
		}
		for (int k = 0; k < rZqOioj5c; k++)
		{
			for (int l = 0; l < num; l++)
			{
				array3[k, l] = P_0.c4N3nTR3BZ(k, l);
			}
		}
		for (int m = 0; m < P_0.RZqOioj5c9; m++)
		{
			array3[m, num + m] = 1.0;
		}
		int num3 = 0;
		for (int n = 0; n < num; n++)
		{
			if (array3[num3, n] != 0.0)
			{
				double num4 = array3[num3, n];
				for (int num5 = 0; num5 < num2; num5++)
				{
					array3[num3, num5] /= num4;
				}
				for (int num6 = num3 + 1; num6 < rZqOioj5c; num6++)
				{
					if (array3[num6, n] != 0.0)
					{
						double num7 = array3[num6, n] / array3[num3, n] * -1.0;
						for (int num8 = 0; num8 < num2; num8++)
						{
							array3[num6, num8] += num7 * array3[num3, num8];
						}
					}
				}
				num3++;
				continue;
			}
			for (int num9 = num3 + 1; num9 < rZqOioj5c; num9++)
			{
				if (array3[num9, n] != 0.0)
				{
					double num11;
					for (int num10 = 0; num10 < num2; num10++)
					{
						num11 = array3[num3, num10];
						array3[num3, num10] = array3[num9, num10];
						array3[num9, num10] = num11;
					}
					num11 = array3[num3, n];
					for (int num12 = 0; num12 < num2; num12++)
					{
						array3[num3, num12] /= num11;
					}
					for (int num13 = num3 + 1; num13 < rZqOioj5c; num13++)
					{
						if (array3[num13, n] != 0.0)
						{
							double num7 = array3[num13, n] / array3[num3, n] * -1.0;
							for (int num14 = 0; num14 < num2; num14++)
							{
								array3[num13, num14] += num7 * array3[num3, num14];
							}
						}
					}
					num3++;
					break;
				}
				num3 = n;
			}
		}
		num3 = 1;
		for (int num15 = 1; num15 < num; num15++)
		{
			if (array3[num3, num15] == 1.0)
			{
				for (int num16 = num3 - 1; num16 > -1; num16--)
				{
					if (array3[num16, num15] != 0.0)
					{
						double num17 = array3[num16, num15] / array3[num3, num15] * -1.0;
						for (int num18 = 0; num18 < num2; num18++)
						{
							array3[num16, num18] += num17 * array3[num3, num18];
						}
					}
				}
				num3++;
			}
			else
			{
				num3 = num15;
			}
		}
		int num19 = 0;
		for (int num20 = 0; num20 < rZqOioj5c; num20++)
		{
			for (int num21 = 0; num21 < num; num21++)
			{
				array[num20, num21] = array3[num20, num21];
			}
		}
		for (int num22 = 0; num22 < rZqOioj5c; num22++)
		{
			num19 = 0;
			for (int num23 = num; num23 < num2; num23++)
			{
				array2[num22, num19] = array3[num22, num23];
				num19++;
			}
		}
		int num24 = 0;
		num19 = 0;
		for (int num25 = 0; num25 < rZqOioj5c; num25++)
		{
			num19 = 0;
			for (int num26 = 0; num26 < num; num26++)
			{
				if (array[num25, num26] != 0.0)
				{
					num19++;
				}
			}
			if (num19 > 0)
			{
				num24++;
			}
		}
		Matrix matrix = P5e3FbnfiE(new Matrix(array), num24);
		Matrix matrix2 = Q8r3SMr5Vd(SvY3s9mgl1(new Matrix(array2)), num24);
		Matrix matrix3 = wXO3mI9Vvt(matrix2);
		Matrix matrix4 = SvY3s9mgl1(matrix3 * matrix2) * matrix3;
		Matrix matrix5 = wXO3mI9Vvt(matrix);
		Matrix matrix6 = SvY3s9mgl1(matrix * matrix5);
		return matrix5 * matrix6 * matrix4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix Q8r3SMr5Vd(Matrix P_0, int P_1)
	{
		double[,] array = new double[P_0.RZqOioj5c9, P_1];
		for (int i = 0; i < P_0.RZqOioj5c9; i++)
		{
			for (int j = 0; j < P_1; j++)
			{
				array[i, j] = P_0.c4N3nTR3BZ(i, j);
			}
		}
		return new Matrix(array);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static Matrix P5e3FbnfiE(Matrix P_0, int P_1)
	{
		double[,] array = new double[P_1, P_0.rrxOtF68Hh];
		for (int i = 0; i < P_1; i++)
		{
			for (int j = 0; j < P_0.rrxOtF68Hh; j++)
			{
				array[i, j] = P_0.c4N3nTR3BZ(i, j);
			}
		}
		return new Matrix(array);
	}
}
