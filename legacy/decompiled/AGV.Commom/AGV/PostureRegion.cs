using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Geometry;
using QJ5uHq37n5BYdxhaCa;

namespace AGV;

public class PostureRegion
{
	[CompilerGenerated]
	private Region SGShoOWVG;

	[CompilerGenerated]
	private double qpVa84MlF;

	[CompilerGenerated]
	private double YHJ2gDAQY;

	private Region Region
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return SGShoOWVG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			SGShoOWVG = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private double CYYsLfM4K()
	{
		return qpVa84MlF;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void eOjPKXGHl(double value)
	{
		qpVa84MlF = value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private double p0noIIrPg()
	{
		return YHJ2gDAQY;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[CompilerGenerated]
	private void Sy5ux26fi(double value)
	{
		YHJ2gDAQY = value;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PostureRegion(Region region, double theataStart, double theataEnd)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		Region = region;
		eOjPKXGHl(theataStart);
		Sy5ux26fi(theataEnd);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Contains(Posture posture)
	{
		if (Region.Contains(posture.GetPosition()) && posture.Theata >= CYYsLfM4K())
		{
			return posture.Theata <= p0noIIrPg();
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static PostureRegion Parse(string value)
	{
		string value2 = value.Substring(value.IndexOf('(') + 1, value.IndexOf(')') - value.IndexOf('(') - 1);
		string text = value.Substring(value.IndexOf('[') + 1, value.IndexOf(']') - value.IndexOf('[') - 1);
		Region region = Region.Parse(value2);
		double[] array = text.Split(new char[1] { ',' }).Select([MethodImpl(MethodImplOptions.NoInlining)] (string item) =>
		{
			return double.Parse(item);
		}).ToArray();
		return new PostureRegion(region, array[0], array[1]);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(");
		stringBuilder.Append(Region.ToString());
		stringBuilder.Append(")");
		stringBuilder.Append("[");
		stringBuilder.Append(CYYsLfM4K().ToString());
		stringBuilder.Append(",");
		stringBuilder.Append(p0noIIrPg().ToString());
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
