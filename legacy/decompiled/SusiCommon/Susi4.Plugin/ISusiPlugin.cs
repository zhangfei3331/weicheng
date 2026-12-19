using System.Drawing;
using System.Windows.Forms;

namespace Susi4.Plugin;

public interface ISusiPlugin
{
	ISusiHost Host { get; set; }

	string Name { get; }

	string Description { get; }

	string PluginVersion { get; }

	string InterfaceVersion { get; }

	Image Icon { get; }

	bool Enable { get; }

	UserControl MainInterface { get; }

	void OnCreate();

	void OnClose();

	void OnStart();

	void OnStop();
}
