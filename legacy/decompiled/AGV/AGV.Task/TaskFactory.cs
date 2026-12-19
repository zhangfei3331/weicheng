using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using AGV.Paths;
using AGV.Task.ConfigurableTask;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using hNVhfoNY7cpAMwaF6Si;
using log4net;
using qTUR0vAZBCpqMbKDM97;

namespace AGV.Task;

internal static class TaskFactory
{
	private delegate z3BhX8A7cWWMh32cd5Y zto8i2NRCC98dYckoaN(long taskId, AGV.Paths.Path path, IDictionary<string, string> sp);

	private class TaskFactory_nested
	{
		[CompilerGenerated]
		private bool D6NsTaA6Qx;

		[CompilerGenerated]
		private zto8i2NRCC98dYckoaN lqTsUAxui3;

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public bool XJIMnTscqN()
		{
			return D6NsTaA6Qx;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public void QedM7qqGMu(bool P_0)
		{
			D6NsTaA6Qx = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public zto8i2NRCC98dYckoaN ijsMdR346e()
		{
			return lqTsUAxui3;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[SpecialName]
		[CompilerGenerated]
		public void EwBMIRPD4J(zto8i2NRCC98dYckoaN P_0)
		{
			lqTsUAxui3 = P_0;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public TaskFactory_nested()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public Dictionary<string, string> si;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass7_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CAddParamsFromParkConfig_003Eb__0(TaskParkParam o)
		{
			if (!si.ContainsKey(o.Type))
			{
				si.Add(o.Type, o.Config);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CCreate_003Ed__11 : IEnumerable<z3BhX8A7cWWMh32cd5Y>, IEnumerable, IEnumerator<z3BhX8A7cWWMh32cd5Y>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private z3BhX8A7cWWMh32cd5Y _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string values;

		public string _003C_003E3__values;

		private JsonTextReader _003Creader_003E5__2;

		z3BhX8A7cWWMh32cd5Y IEnumerator<z3BhX8A7cWWMh32cd5Y>.Current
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
		public _003CCreate_003Ed__11(int _003C_003E1__state)
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Creader_003E5__2 = new JsonTextReader(new StringReader(values))
				{
					SupportMultipleContent = true
				};
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Creader_003E5__2.Read())
			{
				JObject jObject = JObject.Load(_003Creader_003E5__2);
				_003C_003E2__current = W0W9OhcPAN(jObject);
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<z3BhX8A7cWWMh32cd5Y> IEnumerable<z3BhX8A7cWWMh32cd5Y>.GetEnumerator()
		{
			_003CCreate_003Ed__11 _003CCreate_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CCreate_003Ed__ = this;
			}
			else
			{
				_003CCreate_003Ed__ = new _003CCreate_003Ed__11(0);
			}
			_003CCreate_003Ed__.values = _003C_003E3__values;
			return _003CCreate_003Ed__;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<z3BhX8A7cWWMh32cd5Y>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public IEnumerable<int> ctrl_path;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass13_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CUpdateCtrlPath_003Eb__0(int o)
		{
			return o != ctrl_path.Last();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public ConstructorInfo con;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass15_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal z3BhX8A7cWWMh32cd5Y _003CBuildCreatersByTaskType_003Eb__0(long taskId, AGV.Paths.Path path, IDictionary<string, string> sp)
		{
			return con.Invoke(new object[3] { taskId, path, sp }) as z3BhX8A7cWWMh32cd5Y;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public ConstructorInfo con;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass16_0()
		{
			Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal z3BhX8A7cWWMh32cd5Y _003CBuildCreatersByTaskClassName_003Eb__0(long taskId, AGV.Paths.Path path, IDictionary<string, string> sp)
		{
			return con.Invoke(new object[3] { taskId, path, sp }) as z3BhX8A7cWWMh32cd5Y;
		}
	}

	private static readonly Dictionary<TaskType, TaskFactory_nested> SnM9lFjgnP;

	private static readonly Dictionary<string, TaskFactory_nested> PXy95phnrl;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static z3BhX8A7cWWMh32cd5Y wLW9eJD6ke(long P_0, TaskType P_1, IEnumerable<int> P_2, IDictionary<string, string> P_3)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (P_0 != 0L)
		{
			dictionary.Add("TaskId", P_0.ToString());
		}
		foreach (KeyValuePair<string, string> item in P_3)
		{
			dictionary.Add(item.Key, item.Value);
		}
		if (P_2.Any())
		{
			dictionary.Add("Path", "[" + string.Join(",", P_2) + "]");
		}
		if (!P_2.Any() && P_3.ContainsKey("PathNos"))
		{
			P_2 = P_3["PathNos"].TrimEnd(new char[0]).Split(new char[1] { ',' }).Select([MethodImpl(MethodImplOptions.NoInlining)] (string item) =>
			{
				return int.Parse(item);
			})
				.ToArray();
		}
		rnp9bTXfvB(P_3, dictionary);
		TaskFactory_nested value = null;
		if (P_1 == TaskType.TaskClassNameSpecific)
		{
			if (P_3.TryGetValue("TaskClassName", out var value2))
			{
				PXy95phnrl.TryGetValue(value2, out value);
			}
		}
		else
		{
			SnM9lFjgnP.TryGetValue(P_1, out value);
		}
		if (value != null)
		{
			AGV.Paths.Path path = null;
			if (value.XJIMnTscqN() || P_2.Any())
			{
				if (!PathManager.afDegGdtNy().Check(P_2))
				{
					throw new Exception("路径信息错误");
				}
				path = PathManager.afDegGdtNy().Build(P_2);
			}
			ILog logger = LogManager.GetLogger("AGV");
			if (logger.IsDebugEnabled)
			{
				logger.Debug(dictionary);
			}
			try
			{
				return value.ijsMdR346e()(P_0, path, dictionary);
			}
			catch (Exception ex)
			{
				Pex9B5I45D(ex);
				if (ex is TargetInvocationException { InnerException: not null })
				{
					throw ex.InnerException;
				}
				throw ex;
			}
		}
		throw new NotSupportedException("任务类型不支持");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void rnp9bTXfvB(IDictionary<string, string> P_0, Dictionary<string, string> P_1)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals3.si = P_1;
		if (!l4Z9H5Xu6s(P_0))
		{
			return;
		}
		string text = P_0.lwG9jfJPLq("Park");
		string text2 = P_0.lwG9jfJPLq("Function");
		string text3 = P_0.lwG9jfJPLq("Method");
		Parks.ParkConfig.Find(text + text2 + text3)?.parkParams.ForEach([MethodImpl(MethodImplOptions.NoInlining)] (TaskParkParam o) =>
		{
			if (!CS_0024_003C_003E8__locals3.si.ContainsKey(o.Type))
			{
				CS_0024_003C_003E8__locals3.si.Add(o.Type, o.Config);
			}
		});
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool l4Z9H5Xu6s(IDictionary<string, string> P_0)
	{
		if (!P_0.ContainsKey("Park") && !P_0.ContainsKey("Function"))
		{
			return P_0.ContainsKey("Method");
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string lwG9jfJPLq(this IDictionary<string, string> P_0, string P_1)
	{
		if (!P_0.ContainsKey(P_1))
		{
			return string.Empty;
		}
		return P_0[P_1];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void Pex9B5I45D(Exception P_0)
	{
		List<Exception> list = new List<Exception>();
		StringBuilder stringBuilder = new StringBuilder("TaskFactory.Create:");
		while (P_0 != null)
		{
			list.Add(P_0);
			P_0 = P_0.InnerException;
		}
		list.Reverse();
		foreach (Exception item in list)
		{
			stringBuilder.AppendLine(item.Message);
			stringBuilder.AppendLine(item.StackTrace);
		}
		LogManager.GetLogger("AGV").Error(stringBuilder.ToString());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[IteratorStateMachine(typeof(_003CCreate_003Ed__11))]
	public static IEnumerable<z3BhX8A7cWWMh32cd5Y> bN79wk2fBf(string P_0)
	{
		return new _003CCreate_003Ed__11(-2)
		{
			_003C_003E3__values = P_0
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool WJo9yPi9AP(IEnumerable<int> P_0, IEnumerable<int> P_1)
	{
		bool result = false;
		int num = 0;
		if (num < P_0.Count() - P_1.Count() + 1)
		{
			for (int i = 0; i < P_1.Count() && P_0.ElementAt(i) == P_1.ElementAt(i); i++)
			{
			}
			result = true;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void kWB93eWewy(IEnumerable<int> P_0, IEnumerable<int> P_1)
	{
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals8.ctrl_path = P_1;
		LogManager.GetLogger("AGV").Debug("update control path:[" + string.Join(",", CS_0024_003C_003E8__locals8.ctrl_path) + "]");
		if (CS_0024_003C_003E8__locals8.ctrl_path.Count() == 0)
		{
			App.AGV.MotionControl.XuTVQiHktyq(null, null, _0020: true);
			return;
		}
		if (!WJo9yPi9AP(P_0, CS_0024_003C_003E8__locals8.ctrl_path))
		{
			throw new Exception("控制路径应该是路径的子路径");
		}
		IEnumerable<int> first = P_0.TakeWhile([MethodImpl(MethodImplOptions.NoInlining)] (int o) =>
		{
			return o != CS_0024_003C_003E8__locals8.ctrl_path.Last();
		});
		first = first.Concat(new int[1] { CS_0024_003C_003E8__locals8.ctrl_path.Last() });
		App.AGV.MotionControl.XuTVQiHktyq(PathManager.afDegGdtNy().Build(first), PathManager.afDegGdtNy().Build(CS_0024_003C_003E8__locals8.ctrl_path), P_0.Last() == CS_0024_003C_003E8__locals8.ctrl_path.Last());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static z3BhX8A7cWWMh32cd5Y W0W9OhcPAN(JObject P_0)
	{
		string value = P_0["TaskType"].ToString();
		TaskType taskType = (TaskType)Enum.Parse(typeof(TaskType), value);
		IEnumerable<int> enumerable = Enumerable.Empty<int>();
		IEnumerable<int> enumerable2 = Enumerable.Empty<int>();
		if (P_0.ContainsKey("Path"))
		{
			enumerable = (P_0["Path"] as JArray).Select([MethodImpl(MethodImplOptions.NoInlining)] (JToken item) =>
			{
				return (int)item;
			}).ToArray();
		}
		if (P_0.ContainsKey("CtrlPath"))
		{
			enumerable2 = (P_0["CtrlPath"] as JArray).Select([MethodImpl(MethodImplOptions.NoInlining)] (JToken item) =>
			{
				return (int)item;
			}).ToArray();
		}
		kWB93eWewy(enumerable, enumerable2);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (JProperty item in P_0.Properties())
		{
			if (item.Name != "TaskType" && item.Name != "Path")
			{
				dictionary.Add(item.Name, item.Value.ToString());
			}
		}
		return wLW9eJD6ke(TaskBase.dHS2ZIv3tl, taskType, enumerable, dictionary);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Dictionary<TaskType, TaskFactory_nested> pTs9kauMId()
	{
		Dictionary<TaskType, TaskFactory_nested> dictionary = new Dictionary<TaskType, TaskFactory_nested>();
		Assembly assembly = typeof(TaskFactory).Assembly;
		Type[] types = new Type[3]
		{
			typeof(long),
			typeof(AGV.Paths.Path),
			typeof(IDictionary<string, string>)
		};
		Type[] types2 = assembly.GetTypes();
		foreach (Type type in types2)
		{
			if (type.IsAbstract || !type.IsSubclassOf(typeof(TaskBase)))
			{
				continue;
			}
			foreach (TaskFactoryAttribute item in type.GetCustomAttributes(typeof(TaskFactoryAttribute), inherit: false).OfType<TaskFactoryAttribute>())
			{
				if (item.AGVType != Predefine.AGVType)
				{
					continue;
				}
				_003C_003Ec__DisplayClass15_0 _003C_003Ec__DisplayClass15_ = new _003C_003Ec__DisplayClass15_0();
				_003C_003Ec__DisplayClass15_.con = type.GetConstructor(types);
				zto8i2NRCC98dYckoaN zto8i2NRCC98dYckoaN = [MethodImpl(MethodImplOptions.NoInlining)] (long taskId, AGV.Paths.Path path, IDictionary<string, string> sp) =>
				{
					return _003C_003Ec__DisplayClass15_.con.Invoke(new object[3] { taskId, path, sp }) as z3BhX8A7cWWMh32cd5Y;
				};
				TaskType taskType = item.TaskType;
				TaskFactory_nested taskFactory_nested = new TaskFactory_nested();
				taskFactory_nested.QedM7qqGMu(item.PathIsRequired);
				taskFactory_nested.EwBMIRPD4J(zto8i2NRCC98dYckoaN);
				dictionary.Add(taskType, taskFactory_nested);
			}
		}
		return dictionary;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Dictionary<string, TaskFactory_nested> plN9qZtx1t()
	{
		Dictionary<string, TaskFactory_nested> dictionary = new Dictionary<string, TaskFactory_nested>();
		Assembly assembly = typeof(TaskFactory).Assembly;
		Type[] types = new Type[3]
		{
			typeof(long),
			typeof(AGV.Paths.Path),
			typeof(IDictionary<string, string>)
		};
		Type[] types2 = assembly.GetTypes();
		foreach (Type type in types2)
		{
			if (type.IsAbstract || !type.IsSubclassOf(typeof(TaskBase)))
			{
				continue;
			}
			foreach (TaskClassNameAttribute item in type.GetCustomAttributes(typeof(TaskClassNameAttribute), inherit: false).OfType<TaskClassNameAttribute>())
			{
				_003C_003Ec__DisplayClass16_0 _003C_003Ec__DisplayClass16_ = new _003C_003Ec__DisplayClass16_0();
				_003C_003Ec__DisplayClass16_.con = type.GetConstructor(types);
				zto8i2NRCC98dYckoaN zto8i2NRCC98dYckoaN = [MethodImpl(MethodImplOptions.NoInlining)] (long taskId, AGV.Paths.Path path, IDictionary<string, string> sp) =>
				{
					return _003C_003Ec__DisplayClass16_.con.Invoke(new object[3] { taskId, path, sp }) as z3BhX8A7cWWMh32cd5Y;
				};
				string taskClassName = item.TaskClassName;
				TaskFactory_nested taskFactory_nested = new TaskFactory_nested();
				taskFactory_nested.QedM7qqGMu(item.PathIsRequired);
				taskFactory_nested.EwBMIRPD4J(zto8i2NRCC98dYckoaN);
				dictionary.Add(taskClassName, taskFactory_nested);
			}
		}
		return dictionary;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TaskFactory()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		SnM9lFjgnP = pTs9kauMId();
		PXy95phnrl = plN9qZtx1t();
	}
}
