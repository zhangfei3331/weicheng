namespace AGV;

public interface IItemsDisplay
{
	string DisplayName { get; }

	string[] Items { get; }

	int ItemsCount { get; }

	bool DisplayEnable { get; set; }
}
