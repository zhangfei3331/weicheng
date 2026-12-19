using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml;
using AGV.Geometry;
using QJ5uHq37n5BYdxhaCa;

namespace AGV.ControlCenter;

public class ControlRegion : IComparable<ControlRegion>
{
	public class Setting
	{
		[CompilerGenerated]
		private string As2NOL8J4R;

		[CompilerGenerated]
		private string UQfNVOTh6X;

		public string Name
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return As2NOL8J4R;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				As2NOL8J4R = value;
			}
		}

		public string Value
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return UQfNVOTh6X;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				UQfNVOTh6X = value;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Setting()
		{
			KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoad_003Ed__24 : IEnumerable<ControlRegion>, IEnumerable, IEnumerator<ControlRegion>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private ControlRegion _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string file;

		public string _003C_003E3__file;

		private IEnumerator<XmlElement> _003C_003E7__wrap1;

		ControlRegion IEnumerator<ControlRegion>.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		public _003CLoad_003Ed__24(int _003C_003E1__state)
		{
			KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Thread.CurrentThread.ManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					XmlDocument val = new XmlDocument();
					val.Load(file);
					_003C_003E7__wrap1 = ((IEnumerable)((XmlNode)val.DocumentElement).ChildNodes).OfType<XmlElement>().GetEnumerator();
					_003C_003E1__state = -3;
					break;
				}
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap1.MoveNext())
				{
					XmlElement current = _003C_003E7__wrap1.Current;
					if (!(((XmlNode)current).Name == "ControlRegion"))
					{
						continue;
					}
					int id = int.Parse(current.GetAttribute("Id"));
					Region region = Region.Parse(current.GetAttribute("Region"));
					string attribute = current.GetAttribute("District");
					ControlRegion controlRegion = new ControlRegion(id, region, attribute);
					List<Setting> list = new List<Setting>();
					foreach (XmlElement item2 in ((IEnumerable)current.GetElementsByTagName("Setting")).OfType<XmlElement>())
					{
						Setting item = new Setting
						{
							Name = item2.GetAttribute("Name"),
							Value = item2.GetAttribute("Value")
						};
						list.Add(item);
					}
					controlRegion.Settings = list.AsReadOnly();
					_003C_003E2__current = controlRegion;
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap1 = null;
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 != null)
			{
				_003C_003E7__wrap1.Dispose();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<ControlRegion> IEnumerable<ControlRegion>.GetEnumerator()
		{
			_003CLoad_003Ed__24 _003CLoad_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CLoad_003Ed__ = this;
			}
			else
			{
				_003CLoad_003Ed__ = new _003CLoad_003Ed__24(0);
			}
			_003CLoad_003Ed__.file = _003C_003E3__file;
			return _003CLoad_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ControlRegion>)this).GetEnumerator();
		}
	}

	private int hbdedQ9LqA;

	[CompilerGenerated]
	private Region mBDeDrLIHp;

	[CompilerGenerated]
	private string sevel8bAeU;

	[CompilerGenerated]
	private IEnumerable<Setting> tAZe1G3ntq;

	[CompilerGenerated]
	private bool aTCeTMukBM;

	public int Id
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return hbdedQ9LqA;
		}
	}

	public Region Region
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return mBDeDrLIHp;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			mBDeDrLIHp = value;
		}
	}

	public string District
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return sevel8bAeU;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			sevel8bAeU = value;
		}
	}

	public IEnumerable<Setting> Settings
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return tAZe1G3ntq;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			tAZe1G3ntq = value;
		}
	}

	public bool Disable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return aTCeTMukBM;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			aTCeTMukBM = value;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ControlRegion(ControlRegion cr)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		this._002Ector(cr.hbdedQ9LqA, cr.Region, cr.District);
		Settings = cr.Settings.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public ControlRegion(int id, Region region, string district)
	{
		KCDwhEMnVB6X9rXPFh.UTt7uTZzRk2iq();
		base._002Ector();
		hbdedQ9LqA = id;
		Region = region;
		District = district;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Refresh(ControlRegion cr)
	{
		if (cr.Id == Id)
		{
			Region = cr.Region;
			District = cr.District;
			Settings = cr.Settings.ToArray();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool DoIntersect(Region border, string district)
	{
		if (string.IsNullOrEmpty(District) || District == district)
		{
			return border.IntersectWith(Region);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		return hbdedQ9LqA.GetHashCode();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IEnumerable<ControlRegion> Load(string file)
	{
		return new _003CLoad_003Ed__24(-2)
		{
			_003C_003E3__file = file
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int CompareTo(ControlRegion other)
	{
		return Id.CompareTo(other.Id);
	}
}
