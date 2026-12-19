namespace AGV.Actuator;

public interface IItemDevice : IItemsDisplay
{
	int MaxControl { get; }

	int MinControl { get; }

	int DefaultControl { get; }

	OutputType DefaultOutputType { get; }
}
