using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.Data;

public class FileChangeWatch
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public Action action;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass9_0()
		{
			KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003C_002Ector_003Eb__0(object _1, EventArgs _2)
		{
			action();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public FileInfo file;

		public FileChangeWatch _003C_003E4__this;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass10_0()
		{
			KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CSetup_003Eb__0(object source, FileSystemEventArgs e)
		{
			if (e.FullPath.Equals(file.FullName, StringComparison.OrdinalIgnoreCase))
			{
				Thread.Sleep(1000);
				if (_003C_003E4__this.GIPehRSJbm != null)
				{
					_003C_003E4__this.GIPehRSJbm(_003C_003E4__this, EventArgs.Empty);
				}
			}
		}
	}

	[CompilerGenerated]
	private string lcVeKEkMQG;

	[CompilerGenerated]
	private EventHandler GIPehRSJbm;

	private FileSystemWatcher rfMeaarNfR;

	public string Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return lcVeKEkMQG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			lcVeKEkMQG = value;
		}
	}

	public event EventHandler FileChanged
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = GIPehRSJbm;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref GIPehRSJbm, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = GIPehRSJbm;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref GIPehRSJbm, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FileChangeWatch(string path)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		Path = path;
		v2geoa9BFl();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FileChangeWatch(string path, Action action)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals2.action = action;
		this._002Ector(path);
		FileChanged += [MethodImpl(MethodImplOptions.NoInlining)] (object _1, EventArgs _2) =>
		{
			CS_0024_003C_003E8__locals2.action();
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void v2geoa9BFl()
	{
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.file = new FileInfo(Path);
		rfMeaarNfR = new FileSystemWatcher();
		rfMeaarNfR.Path = CS_0024_003C_003E8__locals7.file.DirectoryName;
		rfMeaarNfR.NotifyFilter = NotifyFilters.LastWrite;
		rfMeaarNfR.Changed += [MethodImpl(MethodImplOptions.NoInlining)] (object source, FileSystemEventArgs e) =>
		{
			if (e.FullPath.Equals(CS_0024_003C_003E8__locals7.file.FullName, StringComparison.OrdinalIgnoreCase))
			{
				Thread.Sleep(1000);
				if (CS_0024_003C_003E8__locals7._003C_003E4__this.GIPehRSJbm != null)
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.GIPehRSJbm(CS_0024_003C_003E8__locals7._003C_003E4__this, EventArgs.Empty);
				}
			}
		};
		rfMeaarNfR.EnableRaisingEvents = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void StopWatch()
	{
		rfMeaarNfR.EnableRaisingEvents = false;
	}
}
