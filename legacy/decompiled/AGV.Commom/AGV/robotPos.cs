using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using QJ5uHq37n5BYdxhaCa;

namespace AGV;

public struct robotPos
{
	[XmlAttribute]
	public double x;

	[XmlAttribute]
	public double y;

	[XmlAttribute]
	public double theta;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public robotPos(Posture posture)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		x = posture.X * 1000.0;
		y = posture.Y * 1000.0;
		theta = posture.Theata;
	}
}
