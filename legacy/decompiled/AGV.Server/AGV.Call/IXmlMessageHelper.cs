using System;

namespace AGV.Call;

internal interface IXmlMessageHelper
{
	bool IsOnline { get; }

	event EventHandler<XmlMessageEventArgs> XmlMessage;

	void SetXmlMessage(string message);

	void Start(string ip, int port);

	void Stop();
}
