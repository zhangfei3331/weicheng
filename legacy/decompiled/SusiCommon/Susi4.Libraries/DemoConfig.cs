using System;
using System.Drawing;
using System.IO;

namespace Susi4.Libraries;

public class DemoConfig
{
	private string OEMPath;

	private string ConfigFile;

	private string DefaultLogoFile;

	private const string SECTION_DEMO4_PAGE = "Susi4DemoPage";

	private const string SECTION_DEMO4_LOGO = "Susi4DemoLogo";

	public bool HideWDT;

	public bool HideHWM;

	public bool HideGPIO;

	public bool HideSMBus;

	public bool HideIIC;

	public bool HideSmartFan;

	public bool HideVGA;

	public bool HideStorage;

	public bool HideThermalProtection;

	public bool HideInformation;

	public bool HidePoE;

	public bool HidePIC;

	public bool HideSAB2000;

	public bool HideGSensor;

	public Image Logo;

	public Point LogoLocation;

	public Size LogoSize;

	public DemoConfig()
	{
		OEMPath = Path.Combine(Environment.GetEnvironmentVariable("windir"), "SUSI");
		ConfigFile = Path.Combine(OEMPath, "config.ini");
		DefaultLogoFile = Path.Combine(OEMPath, "Logo.png");
		if (!LoadConfig())
		{
			HideWDT = false;
			HideHWM = false;
			HideGPIO = false;
			HideSMBus = false;
			HideIIC = false;
			HideSmartFan = false;
			HideVGA = false;
			HideStorage = false;
			HideThermalProtection = false;
			HideInformation = false;
			HidePoE = false;
			HidePIC = false;
			HideSAB2000 = false;
			HideGSensor = false;
		}
		if (Logo == null && File.Exists(DefaultLogoFile))
		{
			Logo = Image.FromFile(DefaultLogoFile);
		}
	}

	private bool LoadConfig()
	{
		EZini eZini = new EZini(ConfigFile);
		if (!eZini.Exists())
		{
			return false;
		}
		eZini.Load();
		if (eZini.HasSection("Susi4DemoPage"))
		{
			if (eZini["Susi4DemoPage"].TryGetValue("HideWDT", out var value))
			{
				HideWDT = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideHWM", out value))
			{
				HideHWM = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideGPIO", out value))
			{
				HideGPIO = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideSMBus", out value))
			{
				HideSMBus = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideIIC", out value))
			{
				HideIIC = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideSmartFan", out value))
			{
				HideSmartFan = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideVGA", out value))
			{
				HideVGA = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideStorage", out value))
			{
				HideStorage = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideThermalProtection", out value))
			{
				HideThermalProtection = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideInformation", out value))
			{
				HideInformation = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HidePoE", out value))
			{
				HidePoE = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HidePIC", out value))
			{
				HidePIC = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideSAB2000", out value))
			{
				HideSAB2000 = value == "1";
			}
			if (eZini["Susi4DemoPage"].TryGetValue("HideGSensor", out value))
			{
				HideGSensor = value == "1";
			}
		}
		if (eZini.HasSection("Susi4DemoLogo"))
		{
			if (eZini["Susi4DemoPage"].TryGetValue("OEMEnable", out var value2) && value2 == "1" && eZini["Susi4DemoPage"].TryGetValue("Path", out value2) && value2 != "" && File.Exists(value2))
			{
				Logo = Image.FromFile(value2);
			}
			if (Logo != null)
			{
				try
				{
					if (eZini["Susi4DemoPage"].TryGetValue("X", out value2))
					{
						int x = Convert.ToInt32(value2);
						if (eZini["Susi4DemoPage"].TryGetValue("Y", out value2))
						{
							int y = Convert.ToInt32(value2);
							LogoLocation = new Point(x, y);
						}
					}
					if (eZini["Susi4DemoPage"].TryGetValue("Width", out value2))
					{
						int width = Convert.ToInt32(value2);
						if (eZini["Susi4DemoPage"].TryGetValue("Height", out value2))
						{
							int height = Convert.ToInt32(value2);
							LogoSize = new Size(width, height);
						}
					}
				}
				catch
				{
				}
			}
		}
		return true;
	}
}
