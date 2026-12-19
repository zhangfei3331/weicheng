using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml;
using QJ5uHq37n5BYdxhaCa;

namespace AGV;

public static class IPostureRegionConfigItemExtensions
{
	[CompilerGenerated]
	private sealed class _003CGetStringsFromSubStrings_003Ed__8 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private XmlElement element;

		public XmlElement _003C_003E3__element;

		private string tag;

		public string _003C_003E3__tag;

		private IEnumerator _003C_003E7__wrap1;

		string IEnumerator<string>.Current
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
		public _003CGetStringsFromSubStrings_003Ed__8(int _003C_003E1__state)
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
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Expected O, but got Unknown
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = element.GetElementsByTagName(tag).GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					XmlElement val = (XmlElement)_003C_003E7__wrap1.Current;
					_003C_003E2__current = ((XmlNode)val).InnerText;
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
			if (_003C_003E7__wrap1 is IDisposable disposable)
			{
				disposable.Dispose();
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
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			_003CGetStringsFromSubStrings_003Ed__8 _003CGetStringsFromSubStrings_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CGetStringsFromSubStrings_003Ed__ = this;
			}
			else
			{
				_003CGetStringsFromSubStrings_003Ed__ = new _003CGetStringsFromSubStrings_003Ed__8(0);
			}
			_003CGetStringsFromSubStrings_003Ed__.element = _003C_003E3__element;
			_003CGetStringsFromSubStrings_003Ed__.tag = _003C_003E3__tag;
			return _003CGetStringsFromSubStrings_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool? GetBooleanOrNullFromAttribute(this IPostureRegionConfigItem item, XmlElement element, string tag)
	{
		if (element.HasAttribute(tag))
		{
			return H4DMLTcOe(element.GetAttribute(tag).ToLower());
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool? GetBooleanOrNullFromSubElements(this IPostureRegionConfigItem item, XmlElement element, string tag)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IEnumerator enumerator = element.GetElementsByTagName(tag).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				return H4DMLTcOe(((XmlNode)(XmlElement)enumerator.Current).InnerText);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetBooleanFromSubElements(this IPostureRegionConfigItem item, XmlElement element, string tag)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IEnumerator enumerator = element.GetElementsByTagName(tag).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				return H4DMLTcOe(((XmlNode)(XmlElement)enumerator.Current).InnerText);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		throw new ArgumentException("miss element for tag " + tag);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool H4DMLTcOe(string P_0)
	{
		switch (P_0.ToLower())
		{
		case "true":
		case "是":
		case "1":
			return true;
		case "false":
		case "否":
		case "0":
			return false;
		default:
			throw new NotSupportedException(P_0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double GetDoubleFromSubElements(this IPostureRegionConfigItem item, XmlElement element, string tag)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IEnumerator enumerator = element.GetElementsByTagName(tag).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				return double.Parse(((XmlNode)(XmlElement)enumerator.Current).InnerText);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		throw new ArgumentException("miss element for tag " + tag);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static double? GetDoubleOrNullFromSubElements(this IPostureRegionConfigItem item, XmlElement element, string tag)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IEnumerator enumerator = element.GetElementsByTagName(tag).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				return double.Parse(((XmlNode)(XmlElement)enumerator.Current).InnerText);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int GetIntegerFromSubElement(this IPostureRegionConfigItem item, XmlElement element, string tag)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IEnumerator enumerator = element.GetElementsByTagName(tag).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				return int.Parse(((XmlNode)(XmlElement)enumerator.Current).InnerText);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		throw new ArgumentException("miss element for tag " + tag);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static float? GetSingleOrNullFromSubElement(this IPostureRegionConfigItem item, XmlElement element, string tag)
	{
		XmlNodeList elementsByTagName = element.GetElementsByTagName(tag);
		if (elementsByTagName.Count == 0)
		{
			return null;
		}
		return float.Parse(elementsByTagName[0].InnerText);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static IEnumerable<string> GetStringsFromSubStrings(this IPostureRegionConfigItem item, XmlElement element, string tag)
	{
		return new _003CGetStringsFromSubStrings_003Ed__8(-2)
		{
			_003C_003E3__element = element,
			_003C_003E3__tag = tag
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string GetStringFromSubStrings(this IPostureRegionConfigItem item, XmlElement element, string tag)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IEnumerator enumerator = element.GetElementsByTagName(tag).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				return ((XmlNode)(XmlElement)enumerator.Current).InnerText;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return null;
	}
}
