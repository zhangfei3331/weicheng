using System;

namespace AGV.Geometry;

public interface ISegment : IEquatable<ISegment>
{
	Point Start { get; }

	Point End { get; }

	double Length { get; }

	Radian EndDirection { get; }

	Radian StartDirection { get; }

	SegmentKind SegmentKind { get; }

	double DistanceFrom(Point point);

	Point SeekPoint(Point pointOnSegment, double length);

	bool TryGetProjectivePoint(Point point, out Point projectivePoint);

	Radian GetDirctionOfPoint(Point pointOnSegment);

	double GetLengthBetween(Point pointOnSegment1, Point pointOnSegment2);

	ISegment GetEquivalenceSegment(double distanceToDirectionalWheel);
}
