using AGV.Geometry;

namespace AGV.Motion;

internal interface ICorrectMethod
{
	double GetAngle(double distance, Radian rad);
}
