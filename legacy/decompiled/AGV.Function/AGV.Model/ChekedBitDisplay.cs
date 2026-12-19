using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Sensor;
using Newtonsoft.Json;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.Model;

public class ChekedBitDisplay : BitDisplay, INotifyPropertyChanged
{
	private bool bfujtgfCi;

	[CompilerGenerated]
	private PropertyChangedEventHandler fQ9FCAbmB;

	[JsonProperty("IsChecked")]
	public bool IsCheckedDisplay
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return bfujtgfCi;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			bfujtgfCi = value;
			OnPropertyChanged("IsCheckedDisplay");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = fQ9FCAbmB;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref fQ9FCAbmB, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = fQ9FCAbmB;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref fQ9FCAbmB, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		fQ9FCAbmB?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ChekedBitDisplay()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		base._002Ector();
	}
}
