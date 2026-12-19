using System;

namespace AGV.Messages;

public interface IMessageHelper
{
	DateTime LatestMessageTimeStamp { get; }

	string BoardName { get; }

	event EventHandler<MessageReceivedEventArgs> MessageReceived;

	void Close();

	Message ReadMessage();

	void WriteMessage(byte[] data);

	void WriteMessage(byte[] data, int offset, int length);
}
