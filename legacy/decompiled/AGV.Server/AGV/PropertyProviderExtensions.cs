namespace AGV;

public static class PropertyProviderExtensions
{
	public static void ClearTemporaryProperty(this IPropertyProvider propertyProvider)
	{
		foreach (string allProperty in propertyProvider.GetAllProperties())
		{
			if (allProperty.StartsWith("$"))
			{
				propertyProvider.ClearProperty(allProperty);
			}
		}
	}
}
