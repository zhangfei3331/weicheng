using System.Xml;

namespace AGV;

public interface IPostureRegionConfigItem
{
	void Load(XmlElement element);
}
