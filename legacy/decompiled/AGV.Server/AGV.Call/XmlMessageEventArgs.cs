using System;

namespace AGV.Call;

public class XmlMessageEventArgs : EventArgs
{
	public string XmlMessage { get; set; }

	public string XmlMessageReply { get; set; }
}
