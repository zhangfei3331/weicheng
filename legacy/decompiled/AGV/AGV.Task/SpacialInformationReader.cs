using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Task;

internal class SpacialInformationReader : IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__13 : IEnumerator<KeyValuePair<string, string>>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private KeyValuePair<string, string> _003C_003E2__current;

		public SpacialInformationReader _003C_003E4__this;

		private IEnumerator<KeyValuePair<string, JToken>> _003C_003E7__wrap1;

		KeyValuePair<string, string> IEnumerator<KeyValuePair<string, string>>.Current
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
		public _003CGetEnumerator_003Ed__13(int _003C_003E1__state)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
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
			try
			{
				int num = _003C_003E1__state;
				SpacialInformationReader spacialInformationReader = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = spacialInformationReader.vxLJQewVIg.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				if (_003C_003E7__wrap1.MoveNext())
				{
					KeyValuePair<string, JToken> current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = new KeyValuePair<string, string>(current.Key, current.Value.ToString());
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
	}

	private JObject vxLJQewVIg;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public SpacialInformationReader(IDictionary<string, string> P_0)
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		vxLJQewVIg = new JObject();
		foreach (KeyValuePair<string, string> item in P_0)
		{
			vxLJQewVIg.Add(item.Key, item.Value);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string tFOJo6Q27Z(string P_0, string P_1)
	{
		if (vxLJQewVIg.TryGetValue(P_0, out var value))
		{
			return (string)value;
		}
		return P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public float u6sJDNnd5F(string P_0, float P_1)
	{
		if (vxLJQewVIg.TryGetValue(P_0, out var value))
		{
			return (float)value;
		}
		return P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public double SYZJ4cKr3F(string P_0, double P_1)
	{
		if (vxLJQewVIg.TryGetValue(P_0, out var value))
		{
			return (double)value;
		}
		return P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int RsHJhaIeOp(string P_0, int P_1)
	{
		if (vxLJQewVIg.TryGetValue(P_0, out var value))
		{
			return (int)value;
		}
		return P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public float? bvJJWGqwEK(string P_0)
	{
		if (vxLJQewVIg.TryGetValue(P_0, out var value))
		{
			return (float)value;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int? Eb7JYQF79p(string P_0)
	{
		if (vxLJQewVIg.TryGetValue(P_0, out var value))
		{
			return (int)value;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool mcuJgMavr8(string P_0, bool P_1)
	{
		if (vxLJQewVIg.TryGetValue(P_0, out var value))
		{
			return (bool)value;
		}
		return P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool? bBGJfcaXCd(string P_0)
	{
		if (vxLJQewVIg.TryGetValue(P_0, out var value))
		{
			return (bool)value;
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool URNJah3Hnl(string P_0)
	{
		return vxLJQewVIg.ContainsKey(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string N46JpyAwSn(string P_0)
	{
		return vxLJQewVIg[P_0].ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public object RuXJmHMfE2(Type P_0, string P_1, object P_2)
	{
		if (vxLJQewVIg.TryGetValue(P_1, out var value))
		{
			return Enum.Parse(P_0, value.ToString(), ignoreCase: true);
		}
		return P_2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__13))]
	public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
	{
		return new _003CGetEnumerator_003Ed__13(0)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
