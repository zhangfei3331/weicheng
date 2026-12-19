namespace AGV.Paths;

public interface IPathCorrecter
{
	Path GetCorrectedPath(IAGVParameter agv, Path path);
}
