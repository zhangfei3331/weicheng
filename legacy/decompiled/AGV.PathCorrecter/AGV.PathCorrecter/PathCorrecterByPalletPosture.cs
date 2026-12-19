using System;
using AGV.Paths;

namespace AGV.PathCorrecter;

public class PathCorrecterByPalletPosture : IPathCorrecter
{
	public Posture CorrectedLimit { get; set; }

	public PathCorrecterByPalletPosture()
	{
		CorrectedLimit = new Posture(double.NaN, double.NaN, 0.0);
	}

	public Path GetCorrectedPath(IAGVParameter agv, Path path)
	{
		CorrectPallet correctPallet = new CorrectPallet(path);
		Posture palletPosture;
		if (double.IsNaN(CorrectedLimit.X))
		{
			palletPosture = agv.PalletPosture;
		}
		else
		{
			double value = GetValue(agv.PalletPosture.X, CorrectedLimit.X);
			double value2 = GetValue(agv.PalletPosture.Y, CorrectedLimit.Y);
			double value3 = GetValue(agv.PalletPosture.Theata, CorrectedLimit.Theata);
			palletPosture = new Posture(value, value2, value3);
		}
		return correctPallet.GetCorrectPath(palletPosture);
	}

	private double GetValue(double value, double limit)
	{
		return (double)Math.Sign(value) * Math.Min(Math.Abs(value), Math.Abs(limit));
	}
}
