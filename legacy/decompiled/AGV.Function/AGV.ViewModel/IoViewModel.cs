using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.Model;
using AGV.Service;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.ViewModel;

public class IoViewModel : INotifyPropertyChanged
{
	private List<ChekedBitDisplay> v9ixs2wsB;

	private ISensorService fOkEXf2gU;

	private bool yHN7Gk6cd;

	[CompilerGenerated]
	private PropertyChangedEventHandler kPs1kMFIe;

	public List<ChekedBitDisplay> BitSensors
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return v9ixs2wsB;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			v9ixs2wsB = value;
			OnPropertyChanged("BitSensors");
		}
	}

	public bool HasLiftZ
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return yHN7Gk6cd;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			yHN7Gk6cd = value;
			OnPropertyChanged("HasLiftZ");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = kPs1kMFIe;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref kPs1kMFIe, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = kPs1kMFIe;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref kPs1kMFIe, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IoViewModel()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		v9ixs2wsB = new List<ChekedBitDisplay>();
		fOkEXf2gU = new SensorService();
		base._002Ector();
		hf7uwq0hm();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void hf7uwq0hm()
	{
		v9ixs2wsB.Clear();
		v9ixs2wsB = fOkEXf2gU.GetBitSensors();
		v9ixs2wsB.AddRange(fOkEXf2gU.GetBitActuators());
		OnPropertyChanged("BitSensors");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		kPs1kMFIe?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void JNyRDuamx()
	{
		hf7uwq0hm();
	}
}
