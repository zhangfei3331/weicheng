using System.Drawing;
using System.Windows.Forms;

namespace Susi4.Plugin;

public abstract class SusiPluginTemplate : ISusiPlugin
{
	protected string PluginPath = "";

	private ISusiHost myHost;

	protected string myName = "Template";

	protected string myDescription = "";

	protected string myPluginVersion = "1.0.0.0";

	private string myInterfaceVersion = "1.0.0.0";

	protected bool myEnable = true;

	protected UserControl myMainInterface;

	protected Image myIcon;

	public string Name => myName;

	public string Description => myDescription;

	public string PluginVersion => myPluginVersion;

	public string InterfaceVersion => myInterfaceVersion;

	public ISusiHost Host
	{
		get
		{
			return myHost;
		}
		set
		{
			myHost = value;
		}
	}

	public UserControl MainInterface => myMainInterface;

	public bool Enable => myEnable;

	public Image Icon => myIcon;

	public SusiPluginTemplate(string path)
	{
		PluginPath = path;
	}

	public virtual void OnCreate()
	{
	}

	public virtual void OnClose()
	{
	}

	public virtual void OnStart()
	{
	}

	public virtual void OnStop()
	{
	}
}
