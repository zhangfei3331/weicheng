using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using AGV.UI.Model;
using AGV.UI.Service;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.UI.ViewModel;

public class IoViewModel : INotifyPropertyChanged
{
	private List<ChekedBitDisplay> cHUkz8bHwN;

	private SensorService QYcqT42OKS;

	private bool DWhqUtlN3S;

	private string sXRqA9IncK;

	[CompilerGenerated]
	private PropertyChangedEventHandler EAkq8OUvi2;

	public List<ChekedBitDisplay> BitSensors
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return cHUkz8bHwN;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			cHUkz8bHwN = value;
			OnPropertyChanged("BitSensors");
		}
	}

	public string District
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return sXRqA9IncK;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			sXRqA9IncK = value;
			OnPropertyChanged("District");
		}
	}

	public bool HasLiftZ
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return DWhqUtlN3S;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			DWhqUtlN3S = value;
			OnPropertyChanged("HasLiftZ");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = EAkq8OUvi2;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref EAkq8OUvi2, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = EAkq8OUvi2;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref EAkq8OUvi2, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IoViewModel()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		cHUkz8bHwN = new List<ChekedBitDisplay>();
		QYcqT42OKS = new SensorService();
		base._002Ector();
		u1jkIwDB4c();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void u1jkIwDB4c()
	{
		BitSensors = QYcqT42OKS.GetBitSensors();
		BitSensors.AddRange(QYcqT42OKS.GetBitActuators());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		EAkq8OUvi2?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal void Refresh()
	{
		u1jkIwDB4c();
	}
}
