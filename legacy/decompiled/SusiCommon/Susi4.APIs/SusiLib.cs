using System.Runtime.InteropServices;

namespace Susi4.APIs;

public static class SusiLib
{
	[DllImport("Susi4")]
	public static extern uint SusiLibInitialize();

	[DllImport("Susi4")]
	public static extern uint SusiLibUninitialize();
}
