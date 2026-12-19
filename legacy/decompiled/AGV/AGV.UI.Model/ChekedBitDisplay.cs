using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Sensor;
using Newtonsoft.Json;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.Model;

public class ChekedBitDisplay : BitDisplay, INotifyPropertyChanged
{
	private bool Cn7qtmt0VG;

	[CompilerGenerated]
	private PropertyChangedEventHandler BJeqN4PcI4;

	[JsonProperty("IsChecked")]
	public bool IsCheckedDisplay
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return Cn7qtmt0VG;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			Cn7qtmt0VG = value;
			OnPropertyChanged("IsCheckedDisplay");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = BJeqN4PcI4;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref BJeqN4PcI4, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = BJeqN4PcI4;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref BJeqN4PcI4, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		BJeqN4PcI4?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ChekedBitDisplay()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
	}
}
