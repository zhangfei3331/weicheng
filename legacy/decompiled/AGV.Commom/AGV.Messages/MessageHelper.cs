using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using AGV.Data;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Messages;

public class MessageHelper : IMessageHelper
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public MessageHelper _003C_003E4__this;

		public Message result;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass49_0()
		{
			KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CReadMessage_003Eb__0()
		{
			return _003C_003E4__this.onkr7KAiQZ.TryDequeue(out result);
		}
	}

	protected const byte MessageHeader = 170;

	protected const byte MessageTail = 85;

	[CompilerGenerated]
	private EventHandler<MessageReceivedEventArgs> MSRrZIW3yf;

	private int ct5rEm4yw7;

	[CompilerGenerated]
	private int R6xrSK44CQ;

	[CompilerGenerated]
	private IDataAdapter Xo7rJQrhU6;

	[CompilerGenerated]
	private DateTime nkkrpqLwP6;

	private bool JmHrfSb7sY;

	private Thread cNyriqLmXj;

	private byte[] tixr5p08fX;

	private ConcurrentQueue<Message> onkr7KAiQZ;

	private int DmarFDWkXN;

	[CompilerGenerated]
	private int sscrR6fxrS;

	[CompilerGenerated]
	private int rUnrCU4hTd;

	[CompilerGenerated]
	private bool TySrnXDqfE;

	[CompilerGenerated]
	private bool nxarIZDj3F;

	[CompilerGenerated]
	private string Df3rwnwPtd;

	public int MessageLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return R6xrSK44CQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			R6xrSK44CQ = value;
		}
	}

	public IDataAdapter DataProvider
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Xo7rJQrhU6;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			Xo7rJQrhU6 = value;
		}
	}

	public DateTime LatestMessageTimeStamp
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return nkkrpqLwP6;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			nkkrpqLwP6 = value;
		}
	}

	public int CacheCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return DmarFDWkXN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			DmarFDWkXN = value;
			tixr5p08fX = new byte[MessageLength * CacheCount];
		}
	}

	public int HeaderLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return sscrR6fxrS;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			sscrR6fxrS = value;
		}
	}

	public int TailLength
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return rUnrCU4hTd;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			rUnrCU4hTd = value;
		}
	}

	public bool CRCEnable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TySrnXDqfE;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			TySrnXDqfE = value;
		}
	}

	public bool CacheMessage
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return nxarIZDj3F;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			nxarIZDj3F = value;
		}
	}

	public string BoardName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return Df3rwnwPtd;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		protected set
		{
			Df3rwnwPtd = value;
		}
	}

	public event EventHandler<MessageReceivedEventArgs> MessageReceived
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<MessageReceivedEventArgs> eventHandler = MSRrZIW3yf;
			EventHandler<MessageReceivedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MessageReceivedEventArgs> value2 = (EventHandler<MessageReceivedEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref MSRrZIW3yf, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<MessageReceivedEventArgs> eventHandler = MSRrZIW3yf;
			EventHandler<MessageReceivedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MessageReceivedEventArgs> value2 = (EventHandler<MessageReceivedEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref MSRrZIW3yf, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[DllImport("winmm", EntryPoint = "timeBeginPeriod")]
	private static extern void sk4ruKBApi(int P_0);

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MessageHelper()
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		sk4ruKBApi(1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MessageHelper(IDataAdapter provider, int readTimeout, int messageLength)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		onkr7KAiQZ = new ConcurrentQueue<Message>();
		DmarFDWkXN = 2;
		base._002Ector();
		CacheMessage = true;
		MessageLength = messageLength;
		ct5rEm4yw7 = readTimeout;
		CacheCount = CacheCount;
		HeaderLength = 1;
		TailLength = 1;
		CRCEnable = true;
		DataProvider = provider;
		cNyriqLmXj = new Thread(xtgrKT7xgH);
		cNyriqLmXj.Priority = ThreadPriority.Highest;
		cNyriqLmXj.Start();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Message ReadMessage()
	{
		_003C_003Ec__DisplayClass49_0 _003C_003Ec__DisplayClass49_ = new _003C_003Ec__DisplayClass49_0();
		_003C_003Ec__DisplayClass49_._003C_003E4__this = this;
		_003C_003Ec__DisplayClass49_.result = null;
		SpinWait.SpinUntil([MethodImpl(MethodImplOptions.NoInlining)] () =>
		{
			return _003C_003Ec__DisplayClass49_._003C_003E4__this.onkr7KAiQZ.TryDequeue(out _003C_003Ec__DisplayClass49_.result);
		}, ct5rEm4yw7);
		return _003C_003Ec__DisplayClass49_.result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void xtgrKT7xgH()
	{
		int num = 0;
		bool flag = false;
		while (!JmHrfSb7sY)
		{
			if (!DataProvider.IsOpened)
			{
				DataProvider.Open();
				Thread.Sleep(10);
				continue;
			}
			flag = false;
			int num2 = DataProvider.Read(tixr5p08fX, num, tixr5p08fX.Length - num) + num;
			for (int i = 0; i <= num2 - MessageLength; i++)
			{
				if (CheckMessage(tixr5p08fX, i))
				{
					byte[] array = new byte[MessageLength];
					Message message = new Message(array);
					Array.Copy(tixr5p08fX, i, array, 0, array.Length);
					LatestMessageTimeStamp = DateTime.Now;
					OnMessageReceive(message);
					if (CacheMessage)
					{
						onkr7KAiQZ.Enqueue(message);
					}
					num = num2 - i - MessageLength;
					L12rh1xQY1(num2, i + MessageLength);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (num2 >= MessageLength)
				{
					num = MessageLength - 1;
					L12rh1xQY1(num2, num2 - MessageLength + 1);
				}
				else
				{
					num = num2;
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void L12rh1xQY1(int P_0, int P_1)
	{
		for (int i = 0; i < P_0 - P_1; i++)
		{
			tixr5p08fX[i] = tixr5p08fX[i + P_1];
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnMessageReceive(Message message)
	{
		if (MSRrZIW3yf != null)
		{
			MSRrZIW3yf(this, new MessageReceivedEventArgs(message));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void WriteMessage(byte[] data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		WriteMessage(data, 0, data.Length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void WriteMessage(byte[] data, int offset, int length)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		DataProvider.Write(data, offset, length);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual bool CheckMessage(byte[] message, int offset)
	{
		if (message == null || offset + MessageLength > message.Length || message[offset] != 170 || message[offset + MessageLength - 1] != 85)
		{
			return false;
		}
		if (CRCEnable)
		{
			uint num = CRC.Calculate(message, offset, MessageLength - 3);
			if ((message[offset + MessageLength - 3] << 8) + message[offset + MessageLength - 2] != num)
			{
				return false;
			}
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Close()
	{
		JmHrfSb7sY = true;
		cNyriqLmXj.Join(500);
		DataProvider.Close();
	}
}
