using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Xml;
using AGV.Geometry;
using AGVMap.MapObject;
using HelixToolkit.Wpf.SharpDX;
using Newtonsoft.Json;
using QuickGraph;
using QuickGraph.TopologyGraph;
using SharpDX;
using g5L695wqDfUkqbXGhN;
using netDxf;
using netDxf.Entities;

namespace AGVMap;

public class Map : UserControl, IMap
{
	public enum eCommandType
	{
		select,
		pan,
		move,
		draw,
		edit,
		editNode
	}

	public class MissionAttribute
	{
		[CompilerGenerated]
		private string MXlS6rbL2w;

		[CompilerGenerated]
		private List<int> PyYSbNDHy6;

		[CompilerGenerated]
		private double MT5SmhmU1g;

		[CompilerGenerated]
		private double dyXSOke56f;

		[CompilerGenerated]
		private double SwNSjxrvvs;

		[CompilerGenerated]
		private double o9ZSHpO8oD;

		[CompilerGenerated]
		private bool t6pSS3W7Be;

		[CompilerGenerated]
		private bool LZhS4ukrQ8;

		[CompilerGenerated]
		private bool rHdSJXe363;

		public string TaskType
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return MXlS6rbL2w;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				MXlS6rbL2w = value;
			}
		}

		[JsonConverter(typeof(CustomizedJsonConverter))]
		public List<int> Path
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return PyYSbNDHy6;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				PyYSbNDHy6 = value;
			}
		}

		public double Z
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return MT5SmhmU1g;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				MT5SmhmU1g = value;
			}
		}

		public double OutZ
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return dyXSOke56f;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				dyXSOke56f = value;
			}
		}

		public double X
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return SwNSjxrvvs;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				SwNSjxrvvs = value;
			}
		}

		public double Y
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return o9ZSHpO8oD;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				o9ZSHpO8oD = value;
			}
		}

		public bool HeightCheck
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return t6pSS3W7Be;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				t6pSS3W7Be = value;
			}
		}

		public bool WidthCheck
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return LZhS4ukrQ8;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				LZhS4ukrQ8 = value;
			}
		}

		public bool DonotMoveFork
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return rHdSJXe363;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				rHdSJXe363 = value;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public MissionAttribute()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}
	}

	public class MissionAttributeBack
	{
		[CompilerGenerated]
		private string rqRSu1RWuP;

		[CompilerGenerated]
		private List<int> np5SWcyFll;

		[CompilerGenerated]
		private double DFDS3XsDT5;

		[CompilerGenerated]
		private double q3rSVnZnP1;

		[CompilerGenerated]
		private double n2iS2tnkmS;

		[CompilerGenerated]
		private double q6ZS5Imukd;

		[CompilerGenerated]
		private bool w2QSR9Vver;

		[CompilerGenerated]
		private bool wHfSgDJMku;

		[CompilerGenerated]
		private bool vTwSoxhkGk;

		[CompilerGenerated]
		private bool GPrSdN62av;

		[CompilerGenerated]
		private bool ztdSBKc2LR;

		[CompilerGenerated]
		private bool KINSlM9APV;

		[CompilerGenerated]
		private bool T40SyyciIj;

		public string TaskType
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return rqRSu1RWuP;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				rqRSu1RWuP = value;
			}
		}

		public List<int> Path
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return np5SWcyFll;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				np5SWcyFll = value;
			}
		}

		public double Z
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return DFDS3XsDT5;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				DFDS3XsDT5 = value;
			}
		}

		public double OutZ
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return q3rSVnZnP1;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				q3rSVnZnP1 = value;
			}
		}

		public double X
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return n2iS2tnkmS;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				n2iS2tnkmS = value;
			}
		}

		public double Y
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return q6ZS5Imukd;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				q6ZS5Imukd = value;
			}
		}

		public bool LoadingCheck
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return w2QSR9Vver;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				w2QSR9Vver = value;
			}
		}

		public bool UnloadingCheck
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return wHfSgDJMku;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				wHfSgDJMku = value;
			}
		}

		public bool DonotRecoverFork
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return vTwSoxhkGk;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				vTwSoxhkGk = value;
			}
		}

		public bool AdaptiveMode
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return GPrSdN62av;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				GPrSdN62av = value;
			}
		}

		public bool Perception
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return ztdSBKc2LR;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				ztdSBKc2LR = value;
			}
		}

		public bool AdjustFork
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return KINSlM9APV;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				KINSlM9APV = value;
			}
		}

		public bool EfficientMode
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return T40SyyciIj;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				T40SyyciIj = value;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public MissionAttributeBack()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public MainStreamLine line;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass10_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CRender_all_selected_lines_003Eb__1(MainStreamNode o)
		{
			return o.ObjectId == line.Index1;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CRender_all_selected_lines_003Eb__2(MainStreamNode o)
		{
			return o.ObjectId == line.Index2;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public MainStreamLine line;

		public Func<MainStreamNode, bool> _003C_003E9__1;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass14_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003COnMouseLeftButtonDown_003Eb__1(MainStreamNode o)
		{
			if (o.ObjectId != line.Index1)
			{
				return o.ObjectId == line.Index2;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public MainStreamNode node;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass19_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CUpDateAllMSNodesBasedOnExistingMSLine_003Eb__0(MainStreamLine o)
		{
			if (o.Index1 != node.ObjectId)
			{
				return o.Index2 == node.ObjectId;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass43_0
	{
		public LineShape obj;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass43_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CGenerateRunSpace_003Eb__0(object o)
		{
			obj.IsSelected = true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass43_1
	{
		public Park park;

		public SendOrPostCallback _003C_003E9__1;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass43_1()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void _003CGenerateRunSpace_003Eb__1(object o)
		{
			park.Touch();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public double width;

		public double height;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass46_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003Cimport_dxf_003Eb__0(Tuple<int, double> o)
		{
			if (!(Math.Abs(o.Item2 - width * 0.5) < 1.0))
			{
				return Math.Abs(o.Item2 - height * 0.5) < 1.0;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public Point curr;

		public Point prev;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass47_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CImportMainstream_003Eb__0(MainStreamNode o)
		{
			if (o.Position.X == ((Point)(ref curr)).X)
			{
				return o.Position.Y == ((Point)(ref curr)).Y;
			}
			return false;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CImportMainstream_003Eb__1(MainStreamNode o)
		{
			if (o.Position.X == ((Point)(ref prev)).X)
			{
				return o.Position.Y == ((Point)(ref prev)).Y;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass48_0
	{
		public List<Mark> NearParkMarkerList;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass48_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CRearrangeMarkerID_003Eb__2(Mark o)
		{
			return NearParkMarkerList.Contains(o);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CRearrangeMarkerID_003Eb__5(Mark o)
		{
			return !NearParkMarkerList.Contains(o);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_0
	{
		public MainStreamLine line;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass62_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CMainStreamProjection_003Eb__2(MainStreamNode o)
		{
			return o.ObjectId == line.Index1;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CMainStreamProjection_003Eb__3(MainStreamNode o)
		{
			return o.ObjectId == line.Index2;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_1
	{
		public Point start;

		public Point end;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass62_1()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CMainStreamProjection_003Eb__5(Point o)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return GeometryUtils.PtDist(start, o) < 0.001;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CMainStreamProjection_003Eb__6(Point o)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return GeometryUtils.PtDist(end, o) < 0.001;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass69_0
	{
		public List<Point> nodes_to_remove;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass69_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CExport_to_topo_graph_ByAGVPathList_003Eb__0(Point o)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			return nodes_to_remove.Contains(o);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass70_0
	{
		public TopologyGraphEdge tedge;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass70_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CGetCorrespondingAGVPath_003Eb__0(AGVPath o)
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			if (o.Forward == tedge.IsForward && o.PathItems.Count() == 2)
			{
				double x = o.PathItems[0].X;
				Point val = tedge.Start;
				if (Math.Abs(x - ((Point)(ref val)).X) < 0.0001)
				{
					double y = o.PathItems[0].Y;
					val = tedge.Start;
					if (Math.Abs(y - ((Point)(ref val)).Y) < 0.0001 && o.PathItems[0].R == 0.0)
					{
						double x2 = o.PathItems[1].X;
						val = tedge.End;
						if (Math.Abs(x2 - ((Point)(ref val)).X) < 0.0001)
						{
							double y2 = o.PathItems[1].Y;
							val = tedge.End;
							if (Math.Abs(y2 - ((Point)(ref val)).Y) < 0.0001)
							{
								return o.PathItems[1].R == tedge.Radius;
							}
						}
					}
				}
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass71_0
	{
		public AGVPathItem node;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public _003C_003Ec__DisplayClass71_0()
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal bool _003CMergeReduntantLongLine_003Eb__0(AGVPath o)
		{
			if (o.PathItems[0] == node || o.PathItems[1] == node)
			{
				return o.IsLine();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003Cget_MapObjects_003Ed__78 : IEnumerable<IMapObject>, IEnumerable, IEnumerator<IMapObject>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private IMapObject _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Map _003C_003E4__this;

		private IEnumerator<MapLayer> _003C_003E7__wrap1;

		private List<MapObjectBase>.Enumerator _003C_003E7__wrap2;

		IMapObject IEnumerator<IMapObject>.Current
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
		public _003Cget_MapObjects_003Ed__78(int _003C_003E1__state)
		{
			pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if ((uint)(num - -4) > 1u && num != 1)
			{
				return;
			}
			try
			{
				if (num != -4 && num != 1)
				{
					return;
				}
				try
				{
				}
				finally
				{
					_003C_003Em__Finally2();
				}
			}
			finally
			{
				_003C_003Em__Finally1();
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				Map map = _003C_003E4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -4;
					goto IL_00aa;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = map.Layers.GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_00cc;
				IL_00aa:
				if (_003C_003E7__wrap2.MoveNext())
				{
					MapObjectBase current = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current;
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally2();
				_003C_003E7__wrap2 = default(List<MapObjectBase>.Enumerator);
				goto IL_00cc;
				IL_00cc:
				if (_003C_003E7__wrap1.MoveNext())
				{
					MapLayer current2 = _003C_003E7__wrap1.Current;
					_003C_003E7__wrap2 = current2.MapObjects.GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_00aa;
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
		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -3;
			((IDisposable)_003C_003E7__wrap2/*cast due to .constrained prefix*/).Dispose();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator<IMapObject> IEnumerable<IMapObject>.GetEnumerator()
		{
			_003Cget_MapObjects_003Ed__78 result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new _003Cget_MapObjects_003Ed__78(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<IMapObject>)this).GetEnumerator();
		}
	}

	public eCommandType m_commandType;

	private string oXsEe6pdA;

	public Point? currNode;

	public Point? tempNode;

	public Point? RangeSelectionRootNode;

	public Point? PanRootPt;

	public bool isFixedAngleLine;

	public int StartPathID;

	public int EndPathID;

	public int StartPathItemID;

	public int EndPathItemID;

	public List<SaveStartEndpt> startEndpt;

	[CompilerGenerated]
	private List<SaveStartEndpt> I5NpYENus;

	public List<SaveStartEndpt> EndEndpt;

	[CompilerGenerated]
	private List<SaveStartEndpt> HBYtEtQQx;

	public static readonly float GUIRATIO;

	public static readonly Point InitialCenterPtGuess;

	public static readonly float pathbaseheightFor3D;

	public static readonly int ArcSegmentFrequencyFor3D;

	public static readonly float Camera_Looking_Height;

	[CompilerGenerated]
	private Size yVnn9yarP;

	[CompilerGenerated]
	private Vector AhKAPkBfA;

	private bool cvSYHHf37;

	[CompilerGenerated]
	private EventHandler<MapPointEventArgs> lSory5f6c;

	[CompilerGenerated]
	private EventHandler<MapRectangleEventArgs> zMgvwPouo;

	private bool N65cOhArP;

	private bool hvxqrbXJO;

	[CompilerGenerated]
	private Viewport3DX a0WIOPl1p;

	[CompilerGenerated]
	private bool UUAep6fdQ;

	[CompilerGenerated]
	private MapLayerCollection TyKshU6Wa;

	private ScrollViewer yyfDZ2Dga;

	private Grid vRMztdN71;

	public Canvas canvas;

	public UndoRedoBuffer m_undoredoBuffer;

	private ScaleTransform RVPb60WZve;

	protected static readonly double InitialScaleRate;

	protected static readonly double ScaleRate;

	protected double _scale;

	protected static readonly double Zoom_Delta_3D;

	private Point? pqBbbUc3Vb;

	private Point? ICYbm2XNdN;

	public Point? lastDragPoint;

	public Point? rightclickpos;

	private Point EAtbOvpcto;

	public List<SaveStartEndpt> startendpt
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return I5NpYENus;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			I5NpYENus = value;
		}
	}

	public List<SaveStartEndpt> endendpt
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return HBYtEtQQx;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			HBYtEtQQx = value;
		}
	}

	public Size Size
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return yVnn9yarP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			yVnn9yarP = value;
		}
	}

	public Vector Origin
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return AhKAPkBfA;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			AhKAPkBfA = value;
		}
	}

	public bool IsEditorMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return cvSYHHf37;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (cvSYHHf37 != value)
			{
				cvSYHHf37 = value;
				Refresh(isForcedRefresh: true);
			}
		}
	}

	public bool IsDraggable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return N65cOhArP;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			if (N65cOhArP != value)
			{
				N65cOhArP = value;
				if (IsEnable3DRendering)
				{
					view3d.IsRotationEnabled = N65cOhArP;
					view3d.IsZoomEnabled = N65cOhArP;
					view3d.IsPanEnabled = N65cOhArP;
				}
			}
		}
	}

	public Viewport3DX view3d
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return a0WIOPl1p;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			a0WIOPl1p = value;
		}
	}

	public bool IsEnable3DRendering
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return UUAep6fdQ;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			UUAep6fdQ = value;
		}
	}

	public MapLayerCollection Layers
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return TyKshU6Wa;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		private set
		{
			TyKshU6Wa = value;
		}
	}

	public Brush MapBackground
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return ((Panel)canvas).Background;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			((Panel)canvas).Background = value;
		}
	}

	public bool MoveMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			return hvxqrbXJO;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			hvxqrbXJO = value;
		}
	}

	public event EventHandler<MapPointEventArgs> PointDefined
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<MapPointEventArgs> eventHandler = lSory5f6c;
			EventHandler<MapPointEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MapPointEventArgs> value2 = (EventHandler<MapPointEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref lSory5f6c, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<MapPointEventArgs> eventHandler = lSory5f6c;
			EventHandler<MapPointEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MapPointEventArgs> value2 = (EventHandler<MapPointEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref lSory5f6c, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<MapRectangleEventArgs> RectangleDefined
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
			EventHandler<MapRectangleEventArgs> eventHandler = zMgvwPouo;
			EventHandler<MapRectangleEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MapRectangleEventArgs> value2 = (EventHandler<MapRectangleEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref zMgvwPouo, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
			EventHandler<MapRectangleEventArgs> eventHandler = zMgvwPouo;
			EventHandler<MapRectangleEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MapRectangleEventArgs> value2 = (EventHandler<MapRectangleEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref zMgvwPouo, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void YWB5qRmlI()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		currNode = null;
		tempNode = null;
		RangeSelectionRootNode = null;
		PanRootPt = null;
		m_undoredoBuffer = new UndoRedoBuffer();
		m_commandType = eCommandType.select;
		((UIElement)yyfDZ2Dga).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(rMggmLDOA);
		((UIElement)yyfDZ2Dga).MouseLeftButtonUp += new MouseButtonEventHandler(fw8Rhyjtr);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FrameworkElement selectionRangeRect(Point a, Point b)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00ba: Expected O, but got Unknown
		Rectangle val = new Rectangle
		{
			Stroke = (Brush)(object)Brushes.Green,
			StrokeThickness = 10.0
		};
		DoubleCollection val2 = new DoubleCollection();
		val2.Add(5.0);
		((Shape)val).StrokeDashArray = val2;
		((FrameworkElement)val).Height = Math.Abs(((Point)(ref b)).Y - ((Point)(ref a)).Y);
		((FrameworkElement)val).Width = Math.Abs(((Point)(ref b)).X - ((Point)(ref a)).X);
		((FrameworkElement)val).ToolTip = "Display";
		Canvas.SetLeft((UIElement)val, Math.Min(((Point)(ref a)).X, ((Point)(ref b)).X));
		Canvas.SetTop((UIElement)val, Math.Min(((Point)(ref a)).Y, ((Point)(ref b)).Y));
		return (FrameworkElement)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FrameworkElement Render_all_selected_lines(Point offset)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		Canvas val = new Canvas();
		IEnumerable<MainStreamNode> source = Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>();
		using IEnumerator<MainStreamLine> enumerator = Layers[LayerName.路径].MapObjects.OfType<MainStreamLine>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamLine o) =>
		{
			return o.IsSelected;
		}).GetEnumerator();
		while (enumerator.MoveNext())
		{
			_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass10_0();
			CS_0024_003C_003E8__locals3.line = enumerator.Current;
			MapPoint position = source.Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode o) =>
			{
				return o.ObjectId == CS_0024_003C_003E8__locals3.line.Index1;
			}).First().Position;
			MapPoint position2 = source.Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode o) =>
			{
				return o.ObjectId == CS_0024_003C_003E8__locals3.line.Index2;
			}).First().Position;
			Point a = Map2Windows(new MapPoint(position.X + ((Point)(ref offset)).X, position.Y + ((Point)(ref offset)).Y));
			Point b = Map2Windows(new MapPoint(position2.X + ((Point)(ref offset)).X, position2.Y + ((Point)(ref offset)).Y));
			FrameworkElement val2 = TempLineDisplay(a, b);
			((Panel)val).Children.Add((UIElement)(object)val2);
		}
		return (FrameworkElement)(object)val;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public FrameworkElement TempLineDisplay(Point a, Point b)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		return (FrameworkElement)new Line
		{
			X1 = ((Point)(ref a)).X,
			Y1 = ((Point)(ref a)).Y,
			X2 = ((Point)(ref b)).X,
			Y2 = ((Point)(ref b)).Y,
			Stroke = (Brush)(object)Brushes.Blue,
			StrokeThickness = 3.0,
			ToolTip = "Display"
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MoveSelectedNode(Point offset)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (MainStreamNode item in Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode o) =>
		{
			return o.IsSelected;
		}))
		{
			item.Move(offset);
			list.Add(item);
		}
		m_undoredoBuffer.AddCommand(new EditCommandMove(offset, list));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void fw8Rhyjtr(object P_0, MouseEventArgs P_1)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		Point position = P_1.GetPosition((IInputElement)(object)canvas);
		MapPoint mapPoint = Windows2Map(position);
		z5DGBCAbS(mapPoint);
		if (RangeSelectionRootNode.HasValue)
		{
			bZZKUHxw9(Windows2Map(RangeSelectionRootNode.Value), mapPoint);
		}
		if (tempNode.HasValue && ((IEnumerable)((Panel)canvas).Children).Cast<object>().Last() is Shape && (string)((FrameworkElement)/*isinst with value type is only supported in some contexts*/).ToolTip == "Display")
		{
			((Panel)canvas).Children.RemoveAt(((Panel)canvas).Children.Count - 1);
			tempNode = null;
		}
		if (m_commandType == eCommandType.select)
		{
			IEnumerable<MainStreamNode> source = Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode o) =>
			{
				return o.IsSelected;
			});
			if (source.Count() == 1)
			{
				Point offset = default(Point);
				((Point)(ref offset))._002Ector(mapPoint.X - source.First().Position.X, mapPoint.Y - source.First().Position.Y);
				MoveSelectedNode(offset);
				source.First().IsSelected = false;
			}
		}
		else if (m_commandType == eCommandType.pan)
		{
			MapPoint mapPoint2 = Windows2Map(PanRootPt.Value);
			MoveSelectedNode(new Point(mapPoint.X - mapPoint2.X, mapPoint.Y - mapPoint2.Y));
			PanRootPt = null;
			m_commandType = eCommandType.select;
			UKeBk4a9W();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void rMggmLDOA(object P_0, MouseButtonEventArgs P_1)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Point position = ((MouseEventArgs)P_1).GetPosition((IInputElement)(object)canvas);
		if (isFixedAngleLine)
		{
			Point val = Map2Windows(Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>().Last().Position);
			double num = GeometryUtils.AngleDiff(0.0, Math.Atan2(((Point)(ref position)).Y - ((Point)(ref val)).Y, ((Point)(ref position)).X - ((Point)(ref val)).X));
			if (num < Math.PI / 4.0 || num > Math.PI * 3.0 / 4.0)
			{
				((Point)(ref position)).Y = ((Point)(ref val)).Y;
			}
			else
			{
				((Point)(ref position)).X = ((Point)(ref val)).X;
			}
		}
		Windows2Map(position);
		if (P_1.ClickCount == 1)
		{
			if (m_commandType == eCommandType.draw || m_commandType != eCommandType.pan)
			{
				return;
			}
			PanRootPt = position;
			using IEnumerator<MainStreamLine> enumerator = Layers[LayerName.路径].MapObjects.OfType<MainStreamLine>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamLine o) =>
			{
				return o.IsSelected;
			}).GetEnumerator();
			while (enumerator.MoveNext())
			{
				_003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass14_0();
				CS_0024_003C_003E8__locals3.line = enumerator.Current;
				foreach (MainStreamNode item in Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode o) =>
				{
					return o.ObjectId == CS_0024_003C_003E8__locals3.line.Index1 || o.ObjectId == CS_0024_003C_003E8__locals3.line.Index2;
				}))
				{
					item.IsSelected = true;
				}
			}
			return;
		}
		if (m_commandType != eCommandType.select)
		{
			return;
		}
		foreach (MainStreamNode item2 in Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>())
		{
			_ = item2;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void s5logg7Pt(object P_0, KeyEventArgs P_1)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		((UIElement)this).OnKeyDown(P_1);
		if ((int)P_1.Key == 13)
		{
			CommandEscape();
		}
		else if ((int)Keyboard.Modifiers == 4)
		{
			isFixedAngleLine = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void fNXdDmvfU(object P_0, KeyEventArgs P_1)
	{
		isFixedAngleLine = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CommandPan()
	{
		if (m_commandType == eCommandType.select && Layers[LayerName.路径].MapObjects.OfType<MainStreamLine>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamLine o) =>
		{
			return o.IsSelected;
		}).Any())
		{
			m_commandType = eCommandType.pan;
		}
		UKeBk4a9W();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CommandSelectDrawTool(string drawobjectid)
	{
		CommandEscape();
		m_commandType = eCommandType.draw;
		oXsEe6pdA = drawobjectid;
		UKeBk4a9W();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IEnumerable<MainStreamNode> UpDateAllMSNodesBasedOnExistingMSLine()
	{
		List<int> list = new List<int>();
		List<MainStreamNode> list2 = new List<MainStreamNode>();
		using List<MainStreamNode>.Enumerator enumerator = Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>().ToList().GetEnumerator();
		while (enumerator.MoveNext())
		{
			_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass19_0();
			CS_0024_003C_003E8__locals7.node = enumerator.Current;
			if (!Layers[LayerName.路径].MapObjects.OfType<MainStreamLine>().Any() || !Layers[LayerName.路径].MapObjects.OfType<MainStreamLine>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamLine o) =>
			{
				return o.Index1 == CS_0024_003C_003E8__locals7.node.ObjectId || o.Index2 == CS_0024_003C_003E8__locals7.node.ObjectId;
			}).Any())
			{
				Layers[LayerName.路径].MapObjects.Remove(CS_0024_003C_003E8__locals7.node);
				Remove(CS_0024_003C_003E8__locals7.node);
				list2.Add(CS_0024_003C_003E8__locals7.node);
				list.Add(CS_0024_003C_003E8__locals7.node.ObjectId);
			}
		}
		return list2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void CommandEscape()
	{
		currNode = null;
		RangeSelectionRootNode = null;
		PanRootPt = null;
		if (tempNode.HasValue && ((IEnumerable)((Panel)canvas).Children).Cast<object>().Last() is Shape && (string)((FrameworkElement)/*isinst with value type is only supported in some contexts*/).ToolTip == "Display")
		{
			((Panel)canvas).Children.RemoveAt(((Panel)canvas).Children.Count - 1);
			tempNode = null;
		}
		m_commandType = eCommandType.select;
		UKeBk4a9W();
		UpDateAllMSNodesBasedOnExistingMSLine();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UKeBk4a9W()
	{
		switch (m_commandType)
		{
		case eCommandType.draw:
			((FrameworkElement)yyfDZ2Dga).Cursor = Cursors.Cross;
			break;
		case eCommandType.pan:
			((FrameworkElement)yyfDZ2Dga).Cursor = Cursors.SizeAll;
			break;
		default:
			((FrameworkElement)yyfDZ2Dga).Cursor = Cursors.Arrow;
			break;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KbAlckTMw(int P_0, out int P_1)
	{
		if (!SingleInputWindow.TryGetInput("请输入起始ID", P_0, out P_1))
		{
			throw new InvalidDataException();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ImportPathFromXML(string file)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		XmlDocument val = new XmlDocument();
		try
		{
			val.Load(file);
		}
		catch (Exception ex)
		{
			MessageBox.Show("载入配置文件错误! " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		try
		{
			int freeId = Layers[LayerName.路径].GetFreeId<AGVPath>();
			List<MapObjectBase> list = new List<MapObjectBase>();
			foreach (XmlNode childNode in ((XmlNode)val.DocumentElement).ChildNodes)
			{
				AGVPath aGVPath = new AGVPath();
				ObservableCollection<AGVPathItem> pathItem = AGVPathItem.PathItemsParse2(((XmlNode)childNode.Attributes[1]).Value);
				bool forward = ((XmlNode)childNode.Attributes[1]).Value[0] == 'F';
				aGVPath.CreateModel(freeId++, forward, pathItem, Layers[LayerName.库位]);
				Layers[LayerName.路径].MapObjects.Add(aGVPath);
				list.Add(aGVPath);
			}
			m_undoredoBuffer.AddCommand(new EditCommandAdd(list));
		}
		catch (Exception ex2)
		{
			MessageBox.Show("解析配置文件错误! " + ex2.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ImportMarkerConfig(string file)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		try
		{
			val.Load(file);
		}
		catch (Exception ex)
		{
			MessageBox.Show("载入配置文件错误! " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		try
		{
			int freeId = Layers[LayerName.Mark].GetFreeId<Mark>();
			List<MapObjectBase> list = new List<MapObjectBase>();
			foreach (XmlNode childNode in ((XmlNode)val.DocumentElement).ChildNodes)
			{
				XmlNode val2 = childNode;
				Mark mark = new Mark();
				mark.CreateModel1(position: new MapPoint(Convert.ToDouble(((XmlNode)val2.Attributes[1]).Value) / 1000.0, Convert.ToDouble(((XmlNode)val2.Attributes[2]).Value) / 1000.0), id: freeId++, angle: Convert.ToDouble(((XmlNode)val2.Attributes[3]).Value) / 57.2957795, mapLayer: Layers[LayerName.库位], markheight: Convert.ToDouble(((XmlNode)val2.Attributes[5]).Value) / 1000.0, marksize: Convert.ToInt32(((XmlNode)val2.Attributes[4]).Value));
				Layers[LayerName.Mark].MapObjects.Add(mark);
				list.Add(mark);
			}
			m_undoredoBuffer.AddCommand(new EditCommandAdd(list));
		}
		catch (Exception ex2)
		{
			MessageBox.Show("解析配置文件错误! " + ex2.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ImportMarkerDownConfig(string file)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		try
		{
			val.Load(file);
		}
		catch (Exception ex)
		{
			MessageBox.Show("载入配置文件错误! " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		try
		{
			int freeId = Layers[LayerName.Mark].GetFreeId<Mark>();
			List<MapObjectBase> list = new List<MapObjectBase>();
			foreach (XmlNode childNode in ((XmlNode)val.DocumentElement).ChildNodes)
			{
				XmlNode val2 = childNode;
				Mark mark = new Mark();
				mark.CreateModel2(position: new MapPoint(Convert.ToDouble(((XmlNode)val2.Attributes[1]).Value) / 1000.0, Convert.ToDouble(((XmlNode)val2.Attributes[2]).Value) / 1000.0), id: freeId++, angle: Convert.ToDouble(((XmlNode)val2.Attributes[3]).Value) / 57.2957795, mapLayer: Layers[LayerName.库位], marksize: Convert.ToInt32(((XmlNode)val2.Attributes[4]).Value));
				Layers[LayerName.Mark].MapObjects.Add(mark);
				list.Add(mark);
			}
			m_undoredoBuffer.AddCommand(new EditCommandAdd(list));
		}
		catch (Exception ex2)
		{
			MessageBox.Show("解析配置文件错误! " + ex2.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ImportAGVConfig(string file)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		try
		{
			val.Load(file);
		}
		catch (Exception ex)
		{
			MessageBox.Show("载入配置文件错误! " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		try
		{
			MapLayer mapLayer = Layers[LayerName.叉车模型];
			int freeId = mapLayer.GetFreeId<AGVModel>();
			List<MapObjectBase> list = new List<MapObjectBase>();
			foreach (XmlNode childNode in ((XmlNode)val.DocumentElement).ChildNodes)
			{
				XmlNode val2 = childNode;
				AGVModel aGVModel = AGVModel.CreateDefaultAGVModel(freeId++, mapLayer);
				if (((XmlNamedNodeMap)val2.Attributes).Count > 6)
				{
					MapPosture mapPosture = MapPosture.Parse(((XmlNode)val2.Attributes[6]).Value);
					aGVModel.Position = new MapPoint(mapPosture.X, mapPosture.Y);
					aGVModel.Angle = mapPosture.Theta;
				}
				else
				{
					aGVModel.Position = new MapPoint(0.0, 0.0);
					aGVModel.Angle = 0.0;
				}
				if (((XmlNamedNodeMap)val2.Attributes).Count > 7)
				{
					aGVModel.Name = ((XmlNode)val2.Attributes[7]).Value;
				}
				if (((XmlNamedNodeMap)val2.Attributes).Count > 8)
				{
					List<string> list2 = ((XmlNode)val2.Attributes[8]).Value.Split(new char[1] { ';' }).ToList();
					list2.Remove("");
					ObservableCollection<MapPoint> observableCollection = new ObservableCollection<MapPoint>();
					foreach (string item in list2)
					{
						observableCollection.Add(MapPoint.Parse(item));
					}
					aGVModel.Points = observableCollection;
				}
				list.Add(aGVModel);
			}
			mapLayer.MapObjects.AddRange(list);
			m_undoredoBuffer.AddCommand(new EditCommandAdd(list));
		}
		catch (Exception ex2)
		{
			MessageBox.Show("解析配置文件错误! " + ex2.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool ExportPath(out string content)
	{
		return AGVPath.ExportPath(SWx7rVcvn().OfType<AGVPath>(), out content);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ExportMarkerConfig(string file)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SWx7rVcvn().OfType<Mark>().Any())
		{
			MessageBox.Show("地图上没有marker!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
		else
		{
			Mark.Export(file, SWx7rVcvn().OfType<Mark>());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ExportMarkerDownConfig(string file)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SWx7rVcvn().OfType<Mark>().Any())
		{
			MessageBox.Show("地图上没有marker!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
		else
		{
			Mark.ExportDown(file, SWx7rVcvn().OfType<Mark>());
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string ExportMissionTkl(string file, List<TopologyGraphEdge> edgelists, string tasktype, double z, double outz, double x, double y, bool HeightCheck, bool WidthCheck, bool DonotMoveFork, bool LoadingCheck, bool UnloadingCheck, bool DonotRecoverFork, bool AdaptiveMode, bool Perception, bool AdjustFork, bool EfficientMode)
	{
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		bool isForward = edgelists[0].IsForward;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (edgelists[0].IsForward)
		{
			for (int i = 0; i < edgelists.Count(); i++)
			{
				if (isForward == edgelists[i].IsForward)
				{
					list.Add(Convert.ToInt32(edgelists[i].Id));
				}
				else
				{
					list2.Add(Convert.ToInt32(edgelists[i].Id));
				}
			}
		}
		else
		{
			for (int j = 0; j < edgelists.Count(); j++)
			{
				if (isForward == edgelists[j].IsForward)
				{
					list2.Add(Convert.ToInt32(edgelists[j].Id));
				}
				else
				{
					list.Add(Convert.ToInt32(edgelists[j].Id));
				}
			}
		}
		if (tasktype == "MoveLift")
		{
			MissionAttribute value = new MissionAttribute
			{
				TaskType = "MoveLift",
				Z = z,
				OutZ = outz,
				X = x,
				Y = y,
				HeightCheck = HeightCheck,
				WidthCheck = WidthCheck,
				DonotMoveFork = DonotMoveFork
			};
			JsonSerializerSettings settings = new JsonSerializerSettings
			{
				DefaultValueHandling = DefaultValueHandling.Ignore
			};
			return JsonConvert.SerializeObject(value, Formatting.Indented, settings);
		}
		if (tasktype == "MoveTo")
		{
			if (list2.Count() == 0)
			{
				MissionAttribute value2 = new MissionAttribute
				{
					TaskType = "MoveTo",
					Path = list,
					HeightCheck = HeightCheck,
					WidthCheck = WidthCheck,
					DonotMoveFork = DonotMoveFork
				};
				JsonSerializerSettings settings2 = new JsonSerializerSettings
				{
					DefaultValueHandling = DefaultValueHandling.Ignore
				};
				return JsonConvert.SerializeObject(value2, Formatting.Indented, settings2);
			}
			MissionAttribute value3 = new MissionAttribute
			{
				TaskType = "MoveTo",
				Path = list,
				HeightCheck = HeightCheck,
				WidthCheck = WidthCheck,
				DonotMoveFork = DonotMoveFork
			};
			MissionAttribute value4 = new MissionAttribute
			{
				TaskType = "MoveTo",
				Path = list2,
				HeightCheck = HeightCheck,
				WidthCheck = WidthCheck,
				DonotMoveFork = DonotMoveFork
			};
			JsonSerializerSettings settings3 = new JsonSerializerSettings
			{
				DefaultValueHandling = DefaultValueHandling.Ignore
			};
			string text = JsonConvert.SerializeObject(value3, Formatting.Indented, settings3);
			string text2 = JsonConvert.SerializeObject(value4, Formatting.Indented, settings3);
			return text + "\r\n" + text2;
		}
		if (list.Count != 0)
		{
			if (list2.Count() == 0)
			{
				MessageBox.Show("缺乏倒车路径，不能在前进时  " + tasktype);
				return "";
			}
			MissionAttribute value5 = new MissionAttribute
			{
				TaskType = "MoveTo",
				Path = list,
				HeightCheck = HeightCheck,
				WidthCheck = WidthCheck,
				DonotMoveFork = DonotMoveFork
			};
			MissionAttributeBack value6 = new MissionAttributeBack
			{
				TaskType = tasktype,
				Path = list2,
				Z = z,
				OutZ = outz,
				X = x,
				Y = y,
				LoadingCheck = LoadingCheck,
				UnloadingCheck = UnloadingCheck,
				DonotRecoverFork = DonotRecoverFork,
				AdaptiveMode = AdaptiveMode,
				Perception = Perception,
				AdjustFork = AdjustFork,
				EfficientMode = EfficientMode
			};
			JsonSerializerSettings settings4 = new JsonSerializerSettings
			{
				DefaultValueHandling = DefaultValueHandling.Ignore
			};
			string text3 = JsonConvert.SerializeObject(value5, Formatting.Indented, settings4);
			string text4 = JsonConvert.SerializeObject(value6, Formatting.Indented, settings4);
			return text3 + "\r\n" + text4;
		}
		MissionAttributeBack value7 = new MissionAttributeBack
		{
			TaskType = tasktype,
			Path = list2,
			Z = z,
			OutZ = outz,
			X = x,
			Y = y,
			LoadingCheck = LoadingCheck,
			UnloadingCheck = UnloadingCheck,
			DonotRecoverFork = DonotRecoverFork,
			AdaptiveMode = AdaptiveMode,
			Perception = Perception,
			AdjustFork = AdjustFork,
			EfficientMode = EfficientMode
		};
		JsonSerializerSettings settings5 = new JsonSerializerSettings
		{
			DefaultValueHandling = DefaultValueHandling.Ignore
		};
		return JsonConvert.SerializeObject(value7, Formatting.Indented, settings5);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void HiqyXTka7(object P_0)
	{
		try
		{
			Clipboard.SetText(P_0 as string);
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ExportAGVConfig(string file)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SWx7rVcvn().OfType<AGVModel>().Any())
		{
			MessageBox.Show("地图上没有叉车模型!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		XmlDocument val = new XmlDocument();
		XmlDeclaration val2 = val.CreateXmlDeclaration("1.0", "UTF-8", (string)null);
		((XmlNode)val).AppendChild((XmlNode)(object)val2);
		XmlElement val3 = val.CreateElement("configuration");
		((XmlNode)val).AppendChild((XmlNode)(object)val3);
		foreach (AGVModel item in SWx7rVcvn().OfType<AGVModel>().OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (AGVModel item) =>
		{
			return item.ObjectId;
		}))
		{
			XmlElement val4 = val.CreateElement("Robot");
			val4.SetAttribute("Id", item.ObjectId.ToString());
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("Image", "Carry.png");
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("ImageWithGoods", "Carry_with_goods.png");
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("Width", (item.Width * 1000.0).ToString("F3"));
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("Height", (item.Height * 1000.0).ToString("F3"));
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("Center", item.Center.X * 1000.0 + "," + item.Center.Y * 1000.0);
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("Posture", item.Position.X.ToString("F3") + "," + item.Position.Y.ToString("F3") + "," + item.Angle.ToString("F3"));
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			val4.SetAttribute("AGVname", item.Name);
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			string text = "";
			foreach (MapPoint point in item.Points)
			{
				string text2 = text;
				MapPoint mapPoint = point;
				text = text2 + mapPoint.ToString() + ";";
			}
			text.TrimEnd(new char[1] { ';' });
			val4.SetAttribute("Points", text);
			((XmlNode)val3).AppendChild((XmlNode)(object)val4);
		}
		val.Save(file);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ExportAll(string file)
	{
		ExportMarkerConfig(file + "\\down.config");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void InitializeStartEndPathID()
	{
		StartPathID = -1;
		EndPathID = -1;
		StartPathItemID = -1;
		EndPathItemID = -1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Cancelrunspaceselectedpt_Click(object sender, EventArgs e)
	{
		List<AGVPath> list = new List<AGVPath>();
		if (StartPathID >= 0)
		{
			list.Add(Layers[LayerName.路径].MapObjects.Where([MethodImpl(MethodImplOptions.NoInlining)] (MapObjectBase P_0) =>
			{
				return P_0.ObjectId == StartPathID;
			}).First() as AGVPath);
		}
		if (EndPathID >= 0)
		{
			list.Add(Layers[LayerName.路径].MapObjects.Where([MethodImpl(MethodImplOptions.NoInlining)] (MapObjectBase P_0) =>
			{
				return P_0.ObjectId == EndPathID;
			}).First() as AGVPath);
		}
		InitializeStartEndPathID();
		foreach (AGVPath item in list)
		{
			item.ForcedRefresh();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Tuple<string, List<TopologyGraphEdge>> Pt2PtPath(TopologyPathFinder topoPF, Point start, Point End, string startori, string endori)
	{
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		Dictionary<string, int> dictionary = new Dictionary<string, int>
		{
			{ "前进", 1 },
			{ "后退", 0 },
			{ "双向", -1 }
		};
		Dictionary<bool, string> dictionary2 = new Dictionary<bool, string>
		{
			{ true, "F" },
			{ false, "B" }
		};
		List<TopologyGraphEdge> list = new List<TopologyGraphEdge>();
		try
		{
			Point val = default(Point);
			Point val2 = default(Point);
			if (topoPF.FindOptimalPath(start, dictionary[startori], End, dictionary[endori], (Func<Edge<string>, double>)null, ref list, ref val, ref val2, 0.1))
			{
				Point val3 = list.ElementAt(0).Start;
				string text2 = ((Point)(ref val3)).X.ToString("F3");
				val3 = list.ElementAt(0).End;
				text = text2 + ", " + ((Point)(ref val3)).Y.ToString("F3") + " ->(";
				foreach (TopologyGraphEdge item in list)
				{
					string[] obj = new string[6]
					{
						text,
						dictionary2[item.IsForward],
						")-> ",
						null,
						null,
						null
					};
					val3 = item.End;
					obj[3] = ((Point)(ref val3)).X.ToString("F3");
					obj[4] = ", ";
					val3 = item.End;
					obj[5] = ((Point)(ref val3)).Y.ToString("F3");
					text = string.Concat(obj);
					if (TopoGraph.MapPointToVertex(item.End) != TopoGraph.MapPointToVertex(val2))
					{
						text += " ->(";
					}
				}
				return new Tuple<string, List<TopologyGraphEdge>>(text, list);
			}
			return new Tuple<string, List<TopologyGraphEdge>>("", null);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Topology module error: " + ex.ToString(), "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool GenerateRunSpace(AGVModel agvmodel, AGVPath path, bool isCheckCollision, bool isDisplay, SynchronizationContext syncContext = null, double RunSpaceDensity = 0.15)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		new List<MapPosture>();
		Point p = default(Point);
		Point q = default(Point);
		foreach (MapPosture item in path.CalculatePoints(path.PathItems, RunSpaceDensity).ToList())
		{
			AGVModel aGVModel = new AGVModel(agvmodel, new MapPoint(item.X, item.Y), item.Theta + ((!path.Forward) ? Math.PI : 0.0));
			aGVModel.MapLayer = Layers[LayerName.运行空间];
			if (isDisplay && syncContext != null)
			{
				Layers[LayerName.运行空间].MapObjects.Add(aGVModel);
			}
			if (!isCheckCollision)
			{
				continue;
			}
			foreach (List<Point> item2 in aGVModel.ConstructOuterBound())
			{
				for (int i = 0; i < item2.Count() - 1; i++)
				{
					Point val = item2[i];
					double x = ((Point)(ref val)).X;
					val = item2[i];
					Point start = new Point(x, ((Point)(ref val)).Y);
					val = item2[i + 1];
					double x2 = ((Point)(ref val)).X;
					val = item2[i + 1];
					List<Point> list = GeometryUtils.GeneratePtsOnLine(start, new Point(x2, ((Point)(ref val)).Y), 100000.0).ToList();
					for (int j = 0; j < list.Count() - 1; j++)
					{
						val = list[j];
						double x3 = ((Point)(ref val)).X;
						val = list[j];
						((Point)(ref p))._002Ector(x3, ((Point)(ref val)).Y);
						val = list[j + 1];
						double x4 = ((Point)(ref val)).X;
						val = list[j + 1];
						((Point)(ref q))._002Ector(x4, ((Point)(ref val)).Y);
						using (List<LineShape>.Enumerator enumerator3 = Layers[LayerName.背景].MapObjects.OfType<LineShape>().ToList().GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								_003C_003Ec__DisplayClass43_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass43_0();
								CS_0024_003C_003E8__locals11.obj = enumerator3.Current;
								Point p2 = Map2Windows(new MapPoint(CS_0024_003C_003E8__locals11.obj.Start.X, CS_0024_003C_003E8__locals11.obj.Start.Y));
								Point q2 = Map2Windows(new MapPoint(CS_0024_003C_003E8__locals11.obj.End.X, CS_0024_003C_003E8__locals11.obj.End.Y));
								if (!GeometryUtils.doIntersect(p, q, p2, q2))
								{
									continue;
								}
								if (isDisplay)
								{
									syncContext?.Post([MethodImpl(MethodImplOptions.NoInlining)] (object o) =>
									{
										CS_0024_003C_003E8__locals11.obj.IsSelected = true;
									}, null);
								}
								return true;
							}
						}
						using List<Park>.Enumerator enumerator4 = Layers[LayerName.库位].MapObjects.OfType<Park>().ToList().GetEnumerator();
						while (enumerator4.MoveNext())
						{
							_003C_003Ec__DisplayClass43_1 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass43_1();
							CS_0024_003C_003E8__locals12.park = enumerator4.Current;
							if (!(Math.Abs(CS_0024_003C_003E8__locals12.park.Position.X - item.X) > 0.001) || !(Math.Abs(CS_0024_003C_003E8__locals12.park.Position.Y - item.Y) > 0.001))
							{
								continue;
							}
							IList<Point> list2 = CS_0024_003C_003E8__locals12.park.ConstructOuterBound();
							for (int num = 0; num < list2.Count() - 2; num++)
							{
								if (!GeometryUtils.doIntersect(p, q, list2[num], list2[num + 1]))
								{
									continue;
								}
								if (isDisplay)
								{
									syncContext?.Post([MethodImpl(MethodImplOptions.NoInlining)] (object o) =>
									{
										CS_0024_003C_003E8__locals12.park.Touch();
									}, null);
								}
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ImportAGVPathByDxf(string fileName)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		List<MapObjectBase> list = new List<MapObjectBase>();
		DxfDocument dxfDocument;
		try
		{
			dxfDocument = DxfDocument.Load(fileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Parsing dxf file error: " + ex.ToString(), "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		MapLayer mapLayer = Layers[LayerName.路径];
		int freeId = mapLayer.GetFreeId<AGVPath>();
		KbAlckTMw(freeId, out freeId);
		List<Line> list2 = new List<Line>(dxfDocument.lines);
		for (int i = 0; i < list2.Count(); i++)
		{
			for (int j = 0; j < 2; j++)
			{
				List<AGVPathItem> list3 = new List<AGVPathItem>();
				list3.Add(new AGVPathItem(list2[i].StartPoint.X * 0.001, list2[i].StartPoint.Y * 0.001, 0.0));
				list3.Add(new AGVPathItem(list2[i].EndPoint.X * 0.001, list2[i].EndPoint.Y * 0.001, 0.0));
				if (j == 1)
				{
					AGVPathItem value = list3[0];
					list3[0] = list3[1];
					list3[1] = value;
				}
				AGVPath aGVPath = new AGVPath();
				aGVPath.CreateModel(freeId++, forward: false, list3, mapLayer);
				mapLayer.MapObjects.Add(aGVPath);
				list.Add(aGVPath);
				AGVPath aGVPath2 = new AGVPath();
				aGVPath2.CreateModel(freeId++, forward: true, list3, mapLayer);
				mapLayer.MapObjects.Add(aGVPath2);
				list.Add(aGVPath2);
			}
		}
		for (int k = 0; k < dxfDocument.Arcs.Count(); k++)
		{
			Arc arc = dxfDocument.Arcs[k];
			for (int l = 0; l < 2; l++)
			{
				List<AGVPathItem> list4 = new List<AGVPathItem>();
				double x = arc.Center.X * 0.001 + Math.Cos(arc.StartAngle.Angle2Rad()) * arc.Radius * 0.001;
				double y = arc.Center.Y * 0.001 + Math.Sin(arc.StartAngle.Angle2Rad()) * arc.Radius * 0.001;
				double x2 = arc.Center.X * 0.001 + Math.Cos(arc.EndAngle.Angle2Rad()) * arc.Radius * 0.001;
				double y2 = arc.Center.Y * 0.001 + Math.Sin(arc.EndAngle.Angle2Rad()) * arc.Radius * 0.001;
				list4.Add(new AGVPathItem(x, y, 0.0));
				list4.Add(new AGVPathItem(x2, y2, 0.0));
				if (l == 1)
				{
					AGVPathItem value2 = list4[0];
					list4[0] = list4[1];
					list4[1] = value2;
				}
				list4[1] = new AGVPathItem(list4[1].X, list4[1].Y, arc.Radius * 0.001 * (double)((l == 0) ? 1 : (-1)));
				AGVPath aGVPath3 = new AGVPath();
				aGVPath3.CreateModel(freeId++, forward: false, list4, mapLayer);
				mapLayer.MapObjects.Add(aGVPath3);
				list.Add(aGVPath3);
				AGVPath aGVPath4 = new AGVPath();
				aGVPath4.CreateModel(freeId++, forward: true, list4, mapLayer);
				mapLayer.MapObjects.Add(aGVPath4);
				list.Add(aGVPath4);
			}
		}
		Refresh();
		m_undoredoBuffer.AddCommand(new EditCommandAdd(list));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private LineShape aUdFivYF5(int P_0, Line P_1)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Point start = default(Point);
		((Point)(ref start))._002Ector(P_1.StartPoint.X * 0.001, P_1.StartPoint.Y * 0.001);
		Point end = default(Point);
		((Point)(ref end))._002Ector(P_1.EndPoint.X * 0.001, P_1.EndPoint.Y * 0.001);
		return new LineShape(P_0, start, end);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void import_dxf(string FileName)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		Loading loading = new Loading();
		((Window)loading).Show();
		List<MapObjectBase> list = new List<MapObjectBase>();
		DxfDocument dxfDocument;
		try
		{
			dxfDocument = DxfDocument.Load(FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Parsing dxf file error: " + ex.ToString(), "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		List<Line> list2 = new List<Line>(dxfDocument.lines);
		int num = 0;
		int num2 = 0;
		Point p = default(Point);
		Point prev = default(Point);
		foreach (netDxf.Entities.Point point in dxfDocument.Points)
		{
			((Point)(ref p))._002Ector(point.Position.X, point.Position.Y);
			List<Tuple<int, double>> list3 = new List<Tuple<int, double>>();
			List<Tuple<int, double>> list4 = new List<Tuple<int, double>>();
			for (int i = 0; i < list2.Count(); i++)
			{
				Point curr = new Point(list2[i].StartPoint.X, list2[i].StartPoint.Y);
				((Point)(ref prev))._002Ector(list2[i].EndPoint.X, list2[i].EndPoint.Y);
				double num3 = GeometryUtils.Dist_Pt_To_Line(curr, prev, p);
				if (num3 < 0.1 && num3 >= 0.0)
				{
					list4.Add(new Tuple<int, double>(i, num3));
				}
				if (num3 >= 0.0)
				{
					list3.Add(new Tuple<int, double>(i, num3));
				}
			}
			if (list4.Count() < 2)
			{
				continue;
			}
			_003C_003Ec__DisplayClass46_0 CS_0024_003C_003E8__locals18 = new _003C_003Ec__DisplayClass46_0();
			double num4 = -10000000000.0;
			double num5 = 10000000000.0;
			double num6 = -10000000000.0;
			double num7 = 10000000000.0;
			for (int j = 0; j < list4.Count(); j++)
			{
				int item = list4.ElementAt(j).Item1;
				if (list2.ElementAt(item).StartPoint.X > num4)
				{
					num4 = list2.ElementAt(item).StartPoint.X;
				}
				if (list2.ElementAt(item).StartPoint.X < num5)
				{
					num5 = list2.ElementAt(item).StartPoint.X;
				}
				if (list2.ElementAt(item).EndPoint.X > num4)
				{
					num4 = list2.ElementAt(item).EndPoint.X;
				}
				if (list2.ElementAt(item).EndPoint.X < num5)
				{
					num5 = list2.ElementAt(item).EndPoint.X;
				}
				if (list2.ElementAt(item).StartPoint.Y > num6)
				{
					num6 = list2.ElementAt(item).StartPoint.Y;
				}
				if (list2.ElementAt(item).StartPoint.Y < num7)
				{
					num7 = list2.ElementAt(item).StartPoint.Y;
				}
				if (list2.ElementAt(item).EndPoint.Y > num6)
				{
					num6 = list2.ElementAt(item).EndPoint.Y;
				}
				if (list2.ElementAt(item).EndPoint.Y < num7)
				{
					num7 = list2.ElementAt(item).EndPoint.Y;
				}
			}
			CS_0024_003C_003E8__locals18.width = num4 - num5;
			CS_0024_003C_003E8__locals18.height = num6 - num7;
			IEnumerable<Tuple<int, double>> enumerable = list3.Where([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<int, double> o) =>
			{
				return Math.Abs(o.Item2 - CS_0024_003C_003E8__locals18.width * 0.5) < 1.0 || Math.Abs(o.Item2 - CS_0024_003C_003E8__locals18.height * 0.5) < 1.0;
			});
			if (enumerable.Count() < 4 || !(CS_0024_003C_003E8__locals18.width * CS_0024_003C_003E8__locals18.height > 0.0))
			{
				continue;
			}
			List<Tuple<int, double>> list5 = new List<Tuple<int, double>>();
			foreach (Tuple<int, double> item7 in enumerable)
			{
				int item2 = item7.Item1;
				if ((Math.Abs(Math.Abs(list2.ElementAt(item2).Direction.X) - CS_0024_003C_003E8__locals18.width) < 1.0 && Math.Abs(item7.Item2 - CS_0024_003C_003E8__locals18.height * 0.5) < 1.0) || (Math.Abs(Math.Abs(list2.ElementAt(item2).Direction.Y) - CS_0024_003C_003E8__locals18.height) < 1.0 && Math.Abs(item7.Item2 - CS_0024_003C_003E8__locals18.width * 0.5) < 1.0))
				{
					list5.Add(item7);
				}
			}
			list5.AddRange(list4);
			List<Line> list6 = new List<Line>();
			for (int num8 = 0; num8 < list5.Count(); num8++)
			{
				int item3 = list5.ElementAt(num8).Item1;
				list6.Add(list2.ElementAt(item3));
			}
			if (CS_0024_003C_003E8__locals18.width > 500.0 && CS_0024_003C_003E8__locals18.height > 500.0)
			{
				num2++;
				dxfbox dxfbox = new dxfbox(num2, new Point(((Point)(ref p)).X * 0.001, ((Point)(ref p)).Y * 0.001), Math.Min(CS_0024_003C_003E8__locals18.width, CS_0024_003C_003E8__locals18.height) * 0.001, Math.Max(CS_0024_003C_003E8__locals18.width, CS_0024_003C_003E8__locals18.height) * 0.001, 0.0, Layers[LayerName.背景]);
				for (int num9 = 0; num9 < list5.Count(); num9++)
				{
					int item4 = list5.ElementAt(num9).Item1;
					dxfbox.Lines.Add(aUdFivYF5(num9, list2.ElementAt(item4)));
				}
				for (int num10 = 0; num10 < list5.Count(); num10++)
				{
					list2.Remove(list6.ElementAt(num10));
				}
				Layers[LayerName.背景].MapObjects.Add(dxfbox);
				list.Add(dxfbox);
			}
			else if (CS_0024_003C_003E8__locals18.width < 100.0 && CS_0024_003C_003E8__locals18.height < 100.0)
			{
				num++;
				for (int num11 = 0; num11 < list5.Count(); num11++)
				{
					list2.Remove(list6.ElementAt(num11));
				}
				Mark mark = new Mark();
				mark.CreateModel(num, new MapPoint(((Point)(ref p)).X * 0.001, ((Point)(ref p)).Y * 0.001), 0.0, Layers[LayerName.Mark]);
				Layers[LayerName.Mark].MapObjects.Add(mark);
				list.Add(mark);
			}
		}
		for (int num12 = 0; num12 < list2.Count(); num12++)
		{
			LineShape item5 = aUdFivYF5(num12, list2[num12]);
			Layers[LayerName.背景].MapObjects.Add(item5);
			list.Add(item5);
		}
		for (int num13 = 0; num13 < dxfDocument.Circles.Count(); num13++)
		{
			Circle circle = dxfDocument.Circles[num13];
			PathPoint pathPoint = new PathPoint();
			pathPoint.CreateModel(num13, new MapPoint(circle.Center.X * 0.001, circle.Center.Y * 0.001), Layers[LayerName.节点]);
			Layers[LayerName.节点].MapObjects.Add(pathPoint);
			list.Add(pathPoint);
		}
		Point center = default(Point);
		for (int num14 = 0; num14 < dxfDocument.Arcs.Count(); num14++)
		{
			Arc arc = dxfDocument.Arcs[num14];
			((Point)(ref center))._002Ector(arc.Center.X * 0.001, arc.Center.Y * 0.001);
			ArcShape item6 = new ArcShape(num14, center, arc.Radius * 0.001, arc.StartAngle.Angle2Rad(), arc.EndAngle.Angle2Rad());
			Layers[LayerName.背景].MapObjects.Add(item6);
			list.Add(item6);
		}
		Refresh();
		m_undoredoBuffer.AddCommand(new EditCommandAdd(list));
		((Window)loading).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ImportMainstream(string FileName)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		DxfDocument dxfDocument;
		try
		{
			dxfDocument = DxfDocument.Load(FileName);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Parsing dxf file error: " + ex.ToString(), "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		List<MapObjectBase> list = new List<MapObjectBase>();
		List<Point> list2 = new List<Point>();
		MapLayer mapLayer = Layers[LayerName.路径];
		int freeId = mapLayer.GetFreeId<MainStreamLine>();
		int freeId2 = mapLayer.GetFreeId<MainStreamNode>();
		if (!dxfDocument.lines.Any())
		{
			MessageBox.Show("图中没有主干道!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		for (int i = 0; i < dxfDocument.lines.Count(); i++)
		{
			_003C_003Ec__DisplayClass47_0 CS_0024_003C_003E8__locals14 = new _003C_003Ec__DisplayClass47_0();
			CS_0024_003C_003E8__locals14.curr = new Point(Math.Round(dxfDocument.lines[i].StartPoint.X * 0.001, 3), Math.Round(dxfDocument.lines[i].StartPoint.Y * 0.001, 3));
			CS_0024_003C_003E8__locals14.prev = new Point(Math.Round(dxfDocument.lines[i].EndPoint.X * 0.001, 3), Math.Round(dxfDocument.lines[i].EndPoint.Y * 0.001, 3));
			int num;
			if (!list2.Contains(CS_0024_003C_003E8__locals14.curr))
			{
				num = freeId2++;
				MainStreamNode item = new MainStreamNode(num, new MapPoint(((Point)(ref CS_0024_003C_003E8__locals14.curr)).X, ((Point)(ref CS_0024_003C_003E8__locals14.curr)).Y), mapLayer);
				list2.Add(CS_0024_003C_003E8__locals14.curr);
				list.Add(item);
			}
			else
			{
				num = list.OfType<MainStreamNode>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode o) =>
				{
					return o.Position.X == ((Point)(ref CS_0024_003C_003E8__locals14.curr)).X && o.Position.Y == ((Point)(ref CS_0024_003C_003E8__locals14.curr)).Y;
				}).First()
					.ObjectId;
			}
			int num2;
			if (!list2.Contains(CS_0024_003C_003E8__locals14.prev))
			{
				num2 = freeId2++;
				MainStreamNode item2 = new MainStreamNode(num2, new MapPoint(((Point)(ref CS_0024_003C_003E8__locals14.prev)).X, ((Point)(ref CS_0024_003C_003E8__locals14.prev)).Y), mapLayer);
				list2.Add(CS_0024_003C_003E8__locals14.prev);
				list.Add(item2);
			}
			else
			{
				num2 = list.OfType<MainStreamNode>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode o) =>
				{
					return o.Position.X == ((Point)(ref CS_0024_003C_003E8__locals14.prev)).X && o.Position.Y == ((Point)(ref CS_0024_003C_003E8__locals14.prev)).Y;
				}).First()
					.ObjectId;
			}
			MainStreamLine item3 = new MainStreamLine(freeId++, num, num2, list, mapLayer);
			list.Add(item3);
		}
		mapLayer.MapObjects.AddRange(list);
		mapLayer.Refresh();
		m_undoredoBuffer.AddCommand(new EditCommandAdd(list));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RearrangeMarkerID()
	{
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Mark> enumerable = Layers[LayerName.Mark].MapObjects.OfType<Mark>();
		if (enumerable.Any())
		{
			List<int> list = enumerable.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
			{
				return o.ObjectId;
			}).Select([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
			{
				return o.ObjectId;
			}).ToList();
			IEnumerable<Park> enumerable2 = Layers[LayerName.库位].MapObjects.OfType<Park>();
			if (enumerable2.Any())
			{
				_003C_003Ec__DisplayClass48_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass48_0();
				CS_0024_003C_003E8__locals4.NearParkMarkerList = new List<Mark>();
				foreach (Mark item in enumerable)
				{
					foreach (Park item2 in enumerable2)
					{
						if (MapPoint.MapptDist(item.Position, item2.Position) < 0.7)
						{
							CS_0024_003C_003E8__locals4.NearParkMarkerList.Add(item);
							break;
						}
					}
				}
				IOrderedEnumerable<Mark> source = enumerable.Where([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
				{
					return CS_0024_003C_003E8__locals4.NearParkMarkerList.Contains(o);
				}).OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
				{
					return 0.0 - o.Position.Y;
				}).ThenBy([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
				{
					return o.Position.X;
				});
				for (int num = 0; num < source.Count(); num++)
				{
					source.ElementAt(num).ObjectId = list[num];
				}
				int num2 = source.Count();
				IOrderedEnumerable<Mark> source2 = enumerable.Where([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
				{
					return !CS_0024_003C_003E8__locals4.NearParkMarkerList.Contains(o);
				}).OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
				{
					return 0.0 - o.Position.Y;
				}).ThenBy([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
				{
					return o.Position.X;
				});
				for (int num3 = 0; num3 < source2.Count(); num3++)
				{
					source2.ElementAt(num3).ObjectId = list[num3 + num2];
				}
				MessageBox.Show("已排列" + source.Count() + "個線庫Marker, " + source2.Count() + "個主幹道Marker", "資訊", (MessageBoxButton)0, (MessageBoxImage)64);
				return;
			}
			IOrderedEnumerable<Mark> source3 = enumerable.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
			{
				return 0.0 - o.Position.Y;
			}).ThenBy([MethodImpl(MethodImplOptions.NoInlining)] (Mark o) =>
			{
				return o.Position.X;
			});
			for (int num4 = 0; num4 < source3.Count(); num4++)
			{
				source3.ElementAt(num4).ObjectId = list[num4];
			}
			MessageBox.Show("沒有線庫Marker, 已排列" + source3.Count() + "個主幹道Marker", "資訊", (MessageBoxButton)0, (MessageBoxImage)64);
		}
		else
		{
			MessageBox.Show("地圖并没有Marker!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MarkAllBackParkPaths()
	{
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<AGVPath> enumerable = Layers[LayerName.路径].MapObjects.OfType<AGVPath>().Where([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath o) =>
		{
			return !o.Forward && string.IsNullOrWhiteSpace(o.BackParkIds);
		});
		IEnumerable<Park> enumerable2 = Layers[LayerName.库位].MapObjects.OfType<Park>();
		int num = 0;
		if (enumerable.Any())
		{
			if (enumerable2.Any())
			{
				foreach (AGVPath item in enumerable)
				{
					MapPoint mapPoint = new MapPoint(item.PathItems.Last().X, item.PathItems.Last().Y);
					foreach (Park item2 in enumerable2)
					{
						if (MapPoint.MapptDist(mapPoint, item2.Position) < 0.55)
						{
							item.BackParkIds = item2.ObjectId + ",";
							num++;
							break;
						}
						item2.path = item;
						item2.pathendpt = mapPoint;
					}
				}
				MessageBox.Show("成功標定" + num + "條倒庫路徑!", "資訊", (MessageBoxButton)0, (MessageBoxImage)64);
			}
			else
			{
				MessageBox.Show("並沒有庫位!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			}
		}
		else
		{
			MessageBox.Show("並沒有未標定的倒庫路徑!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MarkBackParkPathsStart()
	{
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<AGVPath> enumerable = Layers[LayerName.路径].MapObjects.OfType<AGVPath>();
		IEnumerable<Park> enumerable2 = Layers[3].MapObjects.OfType<Park>().Where([MethodImpl(MethodImplOptions.NoInlining)] (Park o) =>
		{
			return o.IsSelected;
		});
		if (!enumerable.Any())
		{
			return;
		}
		if (enumerable2.Any())
		{
			foreach (Park item in enumerable2)
			{
				foreach (AGVPath item2 in enumerable)
				{
					MapPoint mapPoint = new MapPoint(item2.PathItems.Last().X, item2.PathItems.Last().Y);
					if (mapPoint.Y - item.Position.Y < 0.55 && mapPoint.Y - item.Position.Y > -0.55 && mapPoint.X - item.Position.X < 0.55 && mapPoint.X - item.Position.X > -0.55)
					{
						startEndpt.Add(new SaveStartEndpt(mapPoint));
						break;
					}
				}
			}
			startendpt = startEndpt;
			MessageBox.Show("成功標定 Start ");
		}
		else
		{
			MessageBox.Show("並沒有庫位!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MarkBackParkPathsEnd()
	{
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<AGVPath> enumerable = Layers[LayerName.路径].MapObjects.OfType<AGVPath>();
		IEnumerable<Park> enumerable2 = Layers[3].MapObjects.OfType<Park>().Where([MethodImpl(MethodImplOptions.NoInlining)] (Park o) =>
		{
			return o.IsSelected;
		});
		if (!enumerable.Any())
		{
			return;
		}
		if (enumerable2.Any())
		{
			foreach (Park item in enumerable2)
			{
				foreach (AGVPath item2 in enumerable)
				{
					MapPoint mapPoint = new MapPoint(item2.PathItems.Last().X, item2.PathItems.Last().Y);
					if (mapPoint.Y - item.Position.Y < 0.55 && mapPoint.Y - item.Position.Y > -0.55 && mapPoint.X - item.Position.X < 0.55 && mapPoint.X - item.Position.X > -0.55)
					{
						EndEndpt.Add(new SaveStartEndpt(mapPoint));
						break;
					}
				}
			}
			endendpt = EndEndpt;
			MessageBox.Show("成功標定 End ");
		}
		else
		{
			MessageBox.Show("並沒有庫位!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MainStreamProjection(double radius, double parkforwardprojectiondist, bool IsAutoMarkBackParkEnd)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		if (radius <= 0.0)
		{
			MessageBox.Show("半径不能少于0!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		Loading loading = new Loading();
		((Window)loading).Show();
		InitializeStartEndPathID();
		int num = 0;
		IEnumerable<AGVPath> source = Layers[LayerName.路径].MapObjects.OfType<AGVPath>();
		if (source.Any())
		{
			num = source.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath o) =>
			{
				return o.ObjectId;
			}).Last().ObjectId + 1;
		}
		IEnumerable<AGVMap.MapObject.Text> source2 = Layers[LayerName.背景].MapObjects.OfType<AGVMap.MapObject.Text>();
		if (source2.Any())
		{
			_ = source2.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (AGVMap.MapObject.Text o) =>
			{
				return o.ObjectId;
			}).Last().ObjectId;
		}
		List<Point> list = new List<Point>();
		List<MainStreamLine> list2 = new List<MainStreamLine>();
		List<MainStreamLine> list3 = Layers[LayerName.路径].MapObjects.OfType<MainStreamLine>().ToList();
		List<MainStreamNode> list4 = Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>().ToList();
		if (!list3.Any())
		{
			MessageBox.Show("图中没有主干道!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		List<AGVPath> list5 = new List<AGVPath>();
		List<AGVPath> list6 = new List<AGVPath>();
		List<Park> list7 = new List<Park>();
		foreach (Park item2 in Layers[LayerName.库位].MapObjects.OfType<Park>())
		{
			if (item2.IsSelected)
			{
				list7.Add(item2);
			}
		}
		if (!list7.Any())
		{
			MessageBox.Show("图中没有选择库位!", "错误", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		Point val = default(Point);
		Point val2 = default(Point);
		Point val3 = default(Point);
		foreach (Park item3 in list7)
		{
			double num2 = item3.Angle;
			for (int num3 = 0; num3 < 4; num3++)
			{
				Park.ParkMode mode = item3.Mode;
				if (mode == Park.ParkMode.FourDirection || (mode == Park.ParkMode.DualDirection && num3 % 2 == 0) || (mode == Park.ParkMode.SingleDirection && num3 == 0))
				{
					((Point)(ref val))._002Ector(item3.Position.X, item3.Position.Y);
					List<Tuple<double, Point, int, Point, Point>> list8 = new List<Tuple<double, Point, int, Point, Point>>();
					using (List<MainStreamLine>.Enumerator enumerator3 = list3.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							_003C_003Ec__DisplayClass62_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass62_0();
							CS_0024_003C_003E8__locals7.line = enumerator3.Current;
							MapPoint position = list4.Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode o) =>
							{
								return o.ObjectId == CS_0024_003C_003E8__locals7.line.Index1;
							}).First().Position;
							MapPoint position2 = list4.Where([MethodImpl(MethodImplOptions.NoInlining)] (MainStreamNode o) =>
							{
								return o.ObjectId == CS_0024_003C_003E8__locals7.line.Index2;
							}).First().Position;
							((Point)(ref val2))._002Ector(position.X, position.Y);
							((Point)(ref val3))._002Ector(position2.X, position2.Y);
							Tuple<double, Point> tuple = GeometryUtils.Dist_Pt_To_Line_With_Pt(val2, val3, val);
							if (tuple.Item1 >= 0.0)
							{
								Point item = tuple.Item2;
								double y = -1.0 * (((Point)(ref item)).Y - ((Point)(ref val)).Y);
								item = tuple.Item2;
								if (GeometryUtils.AngleDiff(Math.Atan2(y, ((Point)(ref item)).X - ((Point)(ref val)).X), num2) < 0.5)
								{
									list8.Add(new Tuple<double, Point, int, Point, Point>(tuple.Item1, tuple.Item2, CS_0024_003C_003E8__locals7.line.ObjectId, val2, val3));
								}
							}
						}
					}
					if (!list8.Any())
					{
						continue;
					}
					Tuple<double, Point, int, Point, Point> tuple2 = list8.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (Tuple<double, Point, int, Point, Point> o) =>
					{
						return o.Item1;
					}).First();
					if (!(tuple2.Item1 >= radius + parkforwardprojectiondist) || !(tuple2.Item2 != tuple2.Item4) || !(tuple2.Item2 != tuple2.Item5))
					{
						continue;
					}
					Point val4 = GeometryUtils.PointOnTheWayOfLine(val, tuple2.Item2, tuple2.Item1 - radius);
					Point val5 = GeometryUtils.PointOnTheWayOfLine(val, tuple2.Item2, parkforwardprojectiondist);
					AGVPathItem aGVPathItem = new AGVPathItem(((Point)(ref val4)).X, ((Point)(ref val4)).Y, 0.0);
					Point c = GeometryUtils.PointOnTheWayOfLine(tuple2.Item2, tuple2.Item4, radius);
					int num4 = GeometryUtils.OrientationOfTri(new Point(aGVPathItem.X, aGVPathItem.Y), tuple2.Item2, c);
					Point val6 = GeometryUtils.PointOnTheWayOfLine(tuple2.Item2, tuple2.Item5, radius);
					AGVPath aGVPath = new AGVPath();
					ObservableCollection<AGVPathItem> observableCollection = new ObservableCollection<AGVPathItem>();
					observableCollection.Add(new AGVPathItem(((Point)(ref val5)).X, ((Point)(ref val5)).Y, 0.0));
					observableCollection.Add(new AGVPathItem(((Point)(ref val4)).X, ((Point)(ref val4)).Y, 0.0));
					aGVPath.PathItems = observableCollection;
					aGVPath.ObjectId = num++;
					list6.Add(aGVPath);
					for (int num5 = 1; num5 >= -1; num5 -= 2)
					{
						bool forward = num5 == 1;
						AGVPath aGVPath2 = new AGVPath();
						ObservableCollection<AGVPathItem> observableCollection2 = new ObservableCollection<AGVPathItem>();
						if (num5 == 1)
						{
							observableCollection2.Add(new AGVPathItem(aGVPathItem.X, aGVPathItem.Y, 0.0));
							observableCollection2.Add(new AGVPathItem(((Point)(ref c)).X, ((Point)(ref c)).Y, (double)(num5 * -num4) * radius));
						}
						else
						{
							observableCollection2.Add(new AGVPathItem(((Point)(ref c)).X, ((Point)(ref c)).Y, 0.0));
							observableCollection2.Add(new AGVPathItem(aGVPathItem.X, aGVPathItem.Y, (double)(num5 * -num4) * radius));
						}
						aGVPath2.CreateModel(num, forward, observableCollection2, Layers[LayerName.路径]);
						Layers[LayerName.路径].MapObjects.Add(aGVPath2);
						AGVPath aGVPath3 = new AGVPath();
						ObservableCollection<AGVPathItem> observableCollection3 = new ObservableCollection<AGVPathItem>();
						if (num5 == 1)
						{
							observableCollection3.Add(new AGVPathItem(aGVPathItem.X, aGVPathItem.Y, 0.0));
							observableCollection3.Add(new AGVPathItem(((Point)(ref val6)).X, ((Point)(ref val6)).Y, (double)(num5 * num4) * radius));
						}
						else
						{
							observableCollection3.Add(new AGVPathItem(((Point)(ref val6)).X, ((Point)(ref val6)).Y, 0.0));
							observableCollection3.Add(new AGVPathItem(aGVPathItem.X, aGVPathItem.Y, (double)(num5 * num4) * radius));
						}
						aGVPath3.CreateModel(num + 2, forward, observableCollection3, Layers[LayerName.路径]);
						Layers[LayerName.路径].MapObjects.Add(aGVPath3);
						num++;
					}
					num += 3;
				}
				num2 += Math.PI / 2.0;
			}
		}
		for (int num6 = 0; num6 < list3.Count(); num6++)
		{
			for (int num7 = num6 + 1; num7 < list3.Count(); num7++)
			{
				MainStreamLine mainStreamLine = list3[num6];
				MainStreamLine mainStreamLine2 = list3[num7];
				if (!(Math.Abs(mainStreamLine.AngleBetween(mainStreamLine2) - Math.PI / 2.0) < 0.2))
				{
					continue;
				}
				Point? val7 = mainStreamLine.Intersect(mainStreamLine2);
				if (!val7.HasValue)
				{
					continue;
				}
				Point value = val7.Value;
				list.Add(value);
				List<Point> list9 = new List<Point>();
				list9.Add(new Point(mainStreamLine.Start.X, mainStreamLine.Start.Y));
				list9.Add(new Point(mainStreamLine.End.X, mainStreamLine.End.Y));
				List<Point> list10 = new List<Point>();
				list10.Add(new Point(mainStreamLine2.Start.X, mainStreamLine2.Start.Y));
				list10.Add(new Point(mainStreamLine2.End.X, mainStreamLine2.End.Y));
				foreach (Point item4 in list9)
				{
					foreach (Point item5 in list10)
					{
						double num8 = GeometryUtils.PtDist(item4, value);
						double num9 = GeometryUtils.PtDist(item5, value);
						if (!(num8 > radius) || !(num9 >= radius))
						{
							continue;
						}
						Point val8 = GeometryUtils.PointOnTheWayOfLine(value, item4, radius);
						Point val9 = GeometryUtils.PointOnTheWayOfLine(value, item5, radius);
						int num10 = GeometryUtils.OrientationOfTri(item4, value, item5);
						for (int num11 = 0; num11 < 2; num11++)
						{
							bool forward2 = num11 == 0;
							for (int num12 = 1; num12 >= -1; num12 -= 2)
							{
								AGVPath aGVPath4 = new AGVPath();
								ObservableCollection<AGVPathItem> observableCollection4 = new ObservableCollection<AGVPathItem>();
								if (num12 == 1)
								{
									observableCollection4.Add(new AGVPathItem(((Point)(ref val8)).X, ((Point)(ref val8)).Y, 0.0));
									observableCollection4.Add(new AGVPathItem(((Point)(ref val9)).X, ((Point)(ref val9)).Y, (double)(num12 * -num10) * radius));
								}
								else
								{
									observableCollection4.Add(new AGVPathItem(((Point)(ref val9)).X, ((Point)(ref val9)).Y, 0.0));
									observableCollection4.Add(new AGVPathItem(((Point)(ref val8)).X, ((Point)(ref val8)).Y, (double)(num12 * -num10) * radius));
								}
								aGVPath4.CreateModel(num++, forward2, observableCollection4, Layers[LayerName.路径]);
								Layers[LayerName.路径].MapObjects.Add(aGVPath4);
							}
						}
					}
				}
				list9.AddRange(list10);
				foreach (Point item6 in list9)
				{
					Point current5 = item6;
					if (GeometryUtils.PtDist(current5, value) > radius)
					{
						Point val10 = GeometryUtils.PointOnTheWayOfLine(value, current5, radius);
						MainStreamLine mainStreamLine3 = new MainStreamLine();
						mainStreamLine3.Start = new MapPoint(((Point)(ref current5)).X, ((Point)(ref current5)).Y);
						mainStreamLine3.End = new MapPoint(((Point)(ref val10)).X, ((Point)(ref val10)).Y);
						list2.Add(mainStreamLine3);
					}
				}
			}
		}
		list3.AddRange(list2);
		foreach (MainStreamLine item7 in list3)
		{
			_003C_003Ec__DisplayClass62_1 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass62_1();
			CS_0024_003C_003E8__locals9.start = new Point(item7.Start.X, item7.Start.Y);
			CS_0024_003C_003E8__locals9.end = new Point(item7.End.X, item7.End.Y);
			List<Point> source3 = list.Where([MethodImpl(MethodImplOptions.NoInlining)] (Point o) =>
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				return GeometryUtils.PtDist(CS_0024_003C_003E8__locals9.start, o) < 0.001;
			}).ToList();
			List<Point> source4 = list.Where([MethodImpl(MethodImplOptions.NoInlining)] (Point o) =>
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				return GeometryUtils.PtDist(CS_0024_003C_003E8__locals9.end, o) < 0.001;
			}).ToList();
			if (!source3.Any() && !source4.Any())
			{
				AGVPath aGVPath5 = new AGVPath();
				ObservableCollection<AGVPathItem> observableCollection5 = new ObservableCollection<AGVPathItem>();
				observableCollection5.Add(new AGVPathItem(item7.Start.X, item7.Start.Y, 0.0));
				observableCollection5.Add(new AGVPathItem(item7.End.X, item7.End.Y, 0.0));
				aGVPath5.PathItems = observableCollection5;
				aGVPath5.ObjectId = num++;
				list5.Add(aGVPath5);
			}
		}
		if (list5.Any())
		{
			Transform_to_topograph_mode(list5, IsEndWithPark: false, IsManual: false);
		}
		if (list6.Any())
		{
			Transform_to_topograph_mode(list6, IsEndWithPark: true, IsManual: false);
		}
		Transform_to_topograph_mode(null, IsEndWithPark: false, IsManual: false);
		Layers[LayerName.路径].MapObjects.AddRange(list3);
		Layers[LayerName.路径].MapObjects.AddRange(list4);
		RemoveDuplicatePaths();
		if (IsAutoMarkBackParkEnd)
		{
			MarkAllBackParkPaths();
		}
		Refresh(isForcedRefresh: true);
		((Window)loading).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveDuplicatePaths()
	{
		List<AGVPath> list = Layers[LayerName.路径].MapObjects.OfType<AGVPath>().ToList();
		for (int i = 0; i < list.Count(); i++)
		{
			if (!Layers[LayerName.路径].MapObjects.Contains(list[i]))
			{
				continue;
			}
			for (int j = i + 1; j < list.Count(); j++)
			{
				if (Layers[LayerName.路径].MapObjects.Contains(list[j]) && AGVPath.CheckIfSamePhysicalAGVPath(list[i], list[j], IsConsiderStartEndDifferently: true) && list[i].Forward == list[j].Forward)
				{
					DeleteObjectsInMapAndLayer(list[j]);
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Transform_to_topograph_mode(IList<AGVPath> pathlist = null, bool IsEndWithPark = false, bool IsManual = true)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		MapLayer mapLayer = Layers[LayerName.路径];
		TopoGraph val;
		int num;
		if (pathlist == null)
		{
			val = Export_to_topo_graph();
			if (val == null)
			{
				MessageBox.Show("目前并没有路径或者错误!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
				return;
			}
			if (IsManual && val.Graph.EdgeCount == mapLayer.MapObjects.OfType<AGVPath>().Count() && (int)MessageBox.Show("本身已經是拓扑图!是否强制重建？", "資訊", (MessageBoxButton)4, (MessageBoxImage)64) == 7)
			{
				return;
			}
			Clear(mapLayer);
			num = 1;
			if (IsManual)
			{
				KbAlckTMw(num, out num);
			}
		}
		else
		{
			val = Export_to_topo_graph_ByAGVPathList(pathlist);
			num = mapLayer.GetFreeId<AGVPath>();
		}
		if (val != null)
		{
			foreach (KeyValuePair<Edge<string>, TopologyGraphEdge> item in val.EdgeDictionary)
			{
				Point val2;
				if (pathlist == null)
				{
					AGVPath aGVPath = new AGVPath();
					List<AGVPathItem> list = new List<AGVPathItem>();
					val2 = item.Value.Start;
					double x = ((Point)(ref val2)).X;
					val2 = item.Value.Start;
					list.Add(new AGVPathItem(x, ((Point)(ref val2)).Y, 0.0));
					val2 = item.Value.End;
					double x2 = ((Point)(ref val2)).X;
					val2 = item.Value.End;
					list.Add(new AGVPathItem(x2, ((Point)(ref val2)).Y, item.Value.Radius));
					List<AGVPathItem> pathItem = list;
					aGVPath.CreateModel(num++, item.Value.IsForward, pathItem, mapLayer);
					mapLayer.MapObjects.Add(aGVPath);
					continue;
				}
				for (int i = 0; i < 2; i++)
				{
					bool forward = i == 0;
					for (int j = 0; j < 2; j++)
					{
						AGVPath aGVPath2 = new AGVPath();
						List<AGVPathItem> list2 = new List<AGVPathItem>();
						val2 = item.Value.Start;
						double x3 = ((Point)(ref val2)).X;
						val2 = item.Value.Start;
						list2.Add(new AGVPathItem(x3, ((Point)(ref val2)).Y, 0.0));
						val2 = item.Value.End;
						double x4 = ((Point)(ref val2)).X;
						val2 = item.Value.End;
						list2.Add(new AGVPathItem(x4, ((Point)(ref val2)).Y, item.Value.Radius));
						List<AGVPathItem> list3 = list2;
						if (j == 1)
						{
							AGVPathItem value = list3[0];
							list3[0] = list3[1];
							list3[1] = value;
						}
						if (!IsEndWithPark || j + i != 1)
						{
							aGVPath2.CreateModel(num++, forward, list3, mapLayer);
							mapLayer.MapObjects.Add(aGVPath2);
						}
					}
				}
			}
			mapLayer.Refresh();
		}
		else
		{
			MessageBox.Show("目前并没有路径!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VtoNLJmq7()
	{
		Layers[LayerName.路径].MapObjects.RemoveAll([MethodImpl(MethodImplOptions.NoInlining)] (MapObjectBase o) =>
		{
			return o.ObjectType == ObjectType.主干道线段;
		});
		foreach (MainStreamNode item in Layers[LayerName.路径].MapObjects.OfType<MainStreamNode>().ToList())
		{
			Layers[LayerName.路径].MapObjects.Remove(item);
			Remove(item);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Tuple<ObjectType, int> mORxTEFay(Point P_0)
	{
		double num = 0.1;
		foreach (Park item in Layers[LayerName.库位].MapObjects.OfType<Park>())
		{
			if (Math.Abs(item.Position.X - ((Point)(ref P_0)).X) < num && Math.Abs(item.Position.Y - ((Point)(ref P_0)).Y) < num)
			{
				return new Tuple<ObjectType, int>((ObjectType)6, item.ObjectId);
			}
		}
		return new Tuple<ObjectType, int>((ObjectType)5, 0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TopoGraph Export_to_topo_graph()
	{
		return Export_to_topo_graph_ByAGVPathList(Layers[LayerName.路径].MapObjects.OfType<AGVPath>().ToList());
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double igfM8d9bN(Point P_0, Point P_1)
	{
		return Math.Sqrt((((Point)(ref P_0)).X - ((Point)(ref P_1)).X) * (((Point)(ref P_0)).X - ((Point)(ref P_1)).X) + (((Point)(ref P_0)).Y - ((Point)(ref P_1)).Y) * (((Point)(ref P_0)).Y - ((Point)(ref P_1)).Y));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TopoGraph Export_to_topo_graph_ByAGVPathList(IList<AGVPath> pathlist)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected O, but got Unknown
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Invalid comparison between Unknown and I4
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Invalid comparison between Unknown and I4
		TopoGraph val = new TopoGraph();
		if (pathlist.Any())
		{
			_003C_003Ec__DisplayClass69_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass69_0();
			HashSet<Point> hashSet = new HashSet<Point>();
			foreach (AGVPath item2 in pathlist)
			{
				foreach (AGVPathItem pathItem in item2.PathItems)
				{
					hashSet.Add(new Point(pathItem.X, pathItem.Y));
				}
			}
			CS_0024_003C_003E8__locals3.nodes_to_remove = new List<Point>();
			foreach (Point item3 in hashSet)
			{
				string text = TopoGraph.MapPointToVertex(item3);
				Tuple<ObjectType, int> tuple = mORxTEFay(item3);
				if (!val.VertexDictionary.ContainsKey(text))
				{
					val.Graph.AddVertex(text);
					val.VertexDictionary.Add(text, new TopologyGraphVertex(text, tuple.Item1, item3, tuple.Item2));
				}
				else
				{
					CS_0024_003C_003E8__locals3.nodes_to_remove.Add(item3);
				}
			}
			hashSet.RemoveWhere([MethodImpl(MethodImplOptions.NoInlining)] (Point o) =>
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				return CS_0024_003C_003E8__locals3.nodes_to_remove.Contains(o);
			});
			bool flag = true;
			HashSet<TopologyGraphEdge> hashSet2 = new HashSet<TopologyGraphEdge>((IEqualityComparer<TopologyGraphEdge>?)new TopologyGraphEdgeComparer());
			Point val2 = default(Point);
			Point val3 = default(Point);
			foreach (AGVPath item4 in pathlist.OrderBy([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath o) =>
			{
				return o.ObjectId;
			}))
			{
				ObservableCollection<AGVPathItem> pathItems = item4.PathItems;
				bool forward = item4.Forward;
				if (pathItems.Count > 2)
				{
					throw new NotSupportedException();
				}
				for (int num = 1; num < pathItems.Count; num++)
				{
					bool flag2 = pathItems[num].R == 0.0;
					((Point)(ref val2))._002Ector(pathItems[num - 1].X, pathItems[num - 1].Y);
					((Point)(ref val3))._002Ector(pathItems[num].X, pathItems[num].Y);
					List<TopologyGraphEdge> list = new List<TopologyGraphEdge>();
					if (flag2)
					{
						list = TopoGraph.LineSubEdgeBreakDown(hashSet, val2, val3, forward);
						if (list.Count == 1)
						{
							list[0] = new TopologyGraphEdge(item4.ObjectId.ToString(), forward, flag2, pathItems[num].R, val3, val2);
						}
						else if (flag)
						{
							MessageBoxResult val4 = MessageBox.Show($"编号:{item4.ObjectId}路径不符合拓扑关系,是否继续提示?", "提示", (MessageBoxButton)3);
							if ((int)val4 == 2)
							{
								return null;
							}
							if ((int)val4 == 7)
							{
								flag = false;
							}
						}
					}
					else
					{
						TopologyGraphEdge item = new TopologyGraphEdge(item4.ObjectId.ToString(), forward, flag2, pathItems[num].R, val3, val2);
						list.Add(item);
					}
					foreach (TopologyGraphEdge item5 in list)
					{
						hashSet2.Add(item5);
					}
				}
			}
			{
				foreach (TopologyGraphEdge item6 in hashSet2)
				{
					string text2 = TopoGraph.MapPointToVertex(item6.Start);
					string text3 = TopoGraph.MapPointToVertex(item6.End);
					Edge<string> val5 = new Edge<string>(text2, text3);
					val.Graph.AddEdge(val5);
					val.EdgeDictionary.Add(val5, item6);
				}
				return val;
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public AGVPath GetCorrespondingAGVPath(TopologyGraphEdge tedge)
	{
		_003C_003Ec__DisplayClass70_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass70_0();
		CS_0024_003C_003E8__locals7.tedge = tedge;
		IEnumerable<AGVPath> source = Layers[LayerName.路径].MapObjects.OfType<AGVPath>().Where([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath o) =>
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			if (o.Forward == CS_0024_003C_003E8__locals7.tedge.IsForward && o.PathItems.Count() == 2)
			{
				double x = o.PathItems[0].X;
				Point val = CS_0024_003C_003E8__locals7.tedge.Start;
				if (Math.Abs(x - ((Point)(ref val)).X) < 0.0001)
				{
					double y = o.PathItems[0].Y;
					val = CS_0024_003C_003E8__locals7.tedge.Start;
					if (Math.Abs(y - ((Point)(ref val)).Y) < 0.0001 && o.PathItems[0].R == 0.0)
					{
						double x2 = o.PathItems[1].X;
						val = CS_0024_003C_003E8__locals7.tedge.End;
						if (Math.Abs(x2 - ((Point)(ref val)).X) < 0.0001)
						{
							double y2 = o.PathItems[1].Y;
							val = CS_0024_003C_003E8__locals7.tedge.End;
							if (Math.Abs(y2 - ((Point)(ref val)).Y) < 0.0001)
							{
								return o.PathItems[1].R == CS_0024_003C_003E8__locals7.tedge.Radius;
							}
						}
					}
				}
			}
			return false;
		});
		if (source.Any())
		{
			return source.First();
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MergeReduntantLongLine()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		TopoGraph val = Export_to_topo_graph();
		if (val == null)
		{
			MessageBox.Show("目前并没有路径!", "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			return;
		}
		new TopologyPathFinder(val);
		foreach (KeyValuePair<string, TopologyGraphVertex> item in val.VertexDictionary)
		{
			_003C_003Ec__DisplayClass71_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass71_0();
			Point coord = item.Value._coord;
			double x = ((Point)(ref coord)).X;
			coord = item.Value._coord;
			CS_0024_003C_003E8__locals5.node = new AGVPathItem(x, ((Point)(ref coord)).Y, 0.0);
			List<AGVPath> list = Layers[LayerName.路径].MapObjects.OfType<AGVPath>().Where([MethodImpl(MethodImplOptions.NoInlining)] (AGVPath o) =>
			{
				return (o.PathItems[0] == CS_0024_003C_003E8__locals5.node || o.PathItems[1] == CS_0024_003C_003E8__locals5.node) && o.IsLine();
			}).ToList();
			List<AGVPath> list2 = new List<AGVPath>();
			List<AGVPath> list3 = new List<AGVPath>();
			if (!list.Any())
			{
				continue;
			}
			AGVPath path = list[0];
			foreach (AGVPath item2 in list)
			{
				if (AGVPath.CheckIfSamePhysicalAGVPath(item2, path))
				{
					list2.Add(item2);
				}
				else
				{
					list3.Add(item2);
				}
			}
			if (!list2.Any() || !list3.Any() || list2.Count() != list3.Count())
			{
				continue;
			}
			AGVPathItem value = ((list3[0].PathItems[0] == CS_0024_003C_003E8__locals5.node) ? list3[0].PathItems[1] : list3[0].PathItems[0]);
			foreach (AGVPath item3 in list3)
			{
				DeleteObjectsInMapAndLayer(item3);
			}
			foreach (AGVPath item4 in list2)
			{
				if (item4.PathItems[0] == CS_0024_003C_003E8__locals5.node)
				{
					item4.PathItems[0] = value;
				}
				else
				{
					item4.PathItems[1] = value;
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[SpecialName]
	[IteratorStateMachine(typeof(_003Cget_MapObjects_003Ed__78))]
	private IEnumerable<IMapObject> SWx7rVcvn()
	{
		return new _003Cget_MapObjects_003Ed__78(-2)
		{
			_003C_003E4__this = this
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void z5DGBCAbS(MapPoint P_0)
	{
		if (lSory5f6c != null)
		{
			lSory5f6c(this, new MapPointEventArgs(P_0));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void bZZKUHxw9(MapPoint P_0, MapPoint P_1)
	{
		if (zMgvwPouo != null)
		{
			zMgvwPouo(this, new MapRectangleEventArgs(P_0, P_1));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Map()
	{
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		oXsEe6pdA = string.Empty;
		startEndpt = new List<SaveStartEndpt>();
		EndEndpt = new List<SaveStartEndpt>();
		((UserControl)this)._002Ector();
		InitializeComponent();
		IsEditorMode = true;
		IsDraggable = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapObjectBase[] GetSelectedMapObjects()
	{
		return SWx7rVcvn().OfType<MapObjectBase>().Where([MethodImpl(MethodImplOptions.NoInlining)] (MapObjectBase item) =>
		{
			return item.IsSelected;
		}).ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void IfO86Lonu(MapConfig P_0)
	{
		SetMapConfigExceptLayer(P_0);
		Layers.Replace(P_0.Layers);
		foreach (MapLayer layer in Layers)
		{
			layer.Refresh();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RenderCompanyLogo()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image/companylogo.jpg");
		if (File.Exists(text))
		{
			new BitmapImage(new Uri(text, UriKind.Relative))
			{
				DecodePixelWidth = 890,
				DecodePixelHeight = 498
			};
			((Control)yyfDZ2Dga).Background = (Brush)new SolidColorBrush(Color.FromArgb((byte)50, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Camera QhRZdng1x()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Point3D position = default(Point3D);
		((Point3D)(ref position))._002Ector(0.0, (double)Camera_Looking_Height, (double)Camera_Looking_Height);
		return new PerspectiveCamera
		{
			Position = position,
			LookDirection = new Vector3D(0.0 - ((Point3D)(ref position)).X, 0.0 - ((Point3D)(ref position)).Y, 0.0 - ((Point3D)(ref position)).Z),
			UpDirection = new Vector3D(0.0, 1.0, 0.0)
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Enable3DRendering()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		Loading loading = new Loading();
		((Window)loading).Show();
		TabItem val = new TabItem
		{
			Header = "3維視圖"
		};
		view3d = new Viewport3DX();
		view3d.Camera = QhRZdng1x();
		view3d.ShowViewCube = false;
		view3d.CameraMode = CameraMode.WalkAround;
		IEnumerable<InputBinding> source = ((IEnumerable)((UIElement)view3d).InputBindings).Cast<InputBinding>().Where([MethodImpl(MethodImplOptions.NoInlining)] (InputBinding o) =>
		{
			return o is MouseBinding && o.Command == ViewportCommands.Rotate;
		});
		if (source.Any())
		{
			((UIElement)view3d).InputBindings.Remove(source.First());
			((UIElement)view3d).InputBindings.Add((InputBinding)new MouseBinding((ICommand)ViewportCommands.Rotate, new MouseGesture((MouseAction)1, (ModifierKeys)0)));
		}
		IEnumerable<InputBinding> source2 = ((IEnumerable)((UIElement)view3d).InputBindings).Cast<InputBinding>().Where([MethodImpl(MethodImplOptions.NoInlining)] (InputBinding o) =>
		{
			return o is MouseBinding && o.Command == ViewportCommands.Pan;
		});
		if (source2.Any())
		{
			((UIElement)view3d).InputBindings.Remove(source2.First());
			((UIElement)view3d).InputBindings.Add((InputBinding)new MouseBinding((ICommand)ViewportCommands.Pan, new MouseGesture((MouseAction)2, (ModifierKeys)0)));
		}
		uPkfAlxw8();
		((ContentControl)val).Content = view3d;
		IsEnable3DRendering = true;
		if (((IEnumerable)((Panel)canvas).Children).OfType<GridLayer>().Any())
		{
			RemoveGridLayer();
			AddGridLayer();
		}
		Refresh(isForcedRefresh: true);
		((Window)loading).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void uPkfAlxw8()
	{
		((ItemsControl)view3d).Items.Add((object)new AmbientLight3D());
		((ItemsControl)view3d).Items.Add((object)new DirectionalLight3D
		{
			Direction = new SharpDX.Vector3(-2f, -5f, -2f)
		});
		view3d.ReAttach();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void InitializeComponent()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		vRMztdN71 = new Grid();
		canvas = new Canvas();
		((Panel)vRMztdN71).Children.Add((UIElement)(object)canvas);
		RVPb60WZve = new ScaleTransform();
		yyfDZ2Dga = new ScrollViewer
		{
			HorizontalScrollBarVisibility = (ScrollBarVisibility)3,
			VerticalScrollBarVisibility = (ScrollBarVisibility)3,
			CanContentScroll = true,
			PanningMode = (PanningMode)3,
			LayoutTransform = (Transform)(object)RVPb60WZve
		};
		((ContentControl)yyfDZ2Dga).Content = vRMztdN71;
		((ContentControl)this).Content = yyfDZ2Dga;
		Layers = new MapLayerCollection(this);
		MapConfig mapConfig = MapConfig.CreateDefaultMapConfig();
		IfO86Lonu(mapConfig);
		zDvUWwGtq();
		YWB5qRmlI();
		InitializeStartEndPathID();
		((Control)this).Background = (Brush)new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue));
		AddGridLayer();
		RenderCompanyLogo();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddAGVModel(IEnumerable<AGV.Geometry.Point> Points)
	{
		MapLayer mapLayer = Layers[LayerName.叉车模型];
		int freeId = mapLayer.GetFreeId<AGVModel>();
		ObservableCollection<MapPoint> observableCollection = new ObservableCollection<MapPoint>();
		foreach (AGV.Geometry.Point Point in Points)
		{
			observableCollection.Add(new MapPoint(Point.X, Point.Y));
		}
		AGVModel aGVModel = new AGVModel();
		aGVModel.CreateModel(freeId, new MapPoint(0.0, 0.0), 0.0, observableCollection, Layers[LayerName.叉车模型], isimagemode: true);
		List<MapObjectBase> list = new List<MapObjectBase>();
		aGVModel.IsVisible = true;
		list.Add(aGVModel);
		mapLayer.MapObjects.Add(aGVModel);
		m_undoredoBuffer.AddCommand(new EditCommandAdd(list));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Add(MapObjectBase obj)
	{
		FrameworkElement uIElement = obj.UIElement;
		Panel.SetZIndex((UIElement)(object)uIElement, obj.MapLayer.Index);
		((Panel)canvas).Children.Add((UIElement)(object)uIElement);
		if (IsEnable3DRendering && obj is I3DObject)
		{
			((ItemsControl)view3d).Items.Add((object)(obj as I3DObject).UIelement3d);
			view3d.ReAttach();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Remove(MapObjectBase obj)
	{
		((Panel)canvas).Children.Remove((UIElement)(object)obj.UIElement);
		if (IsEnable3DRendering && obj is I3DObject)
		{
			((ItemsControl)view3d).Items.Remove((object)(obj as I3DObject).UIelement3d);
			view3d.ReAttach();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddObjectInMapAndLayer(MapObjectBase obj)
	{
		Add(obj);
		obj.MapLayer.MapObjects.Add(obj);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DeleteObjectsInMapAndLayer(MapObjectBase obj)
	{
		Remove(obj);
		obj.MapLayer.MapObjects.Remove(obj);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public virtual void ClearGraphics()
	{
		((Panel)canvas).Children.Clear();
		if (!IsEnable3DRendering)
		{
			return;
		}
		foreach (object item in ((IEnumerable)((ItemsControl)view3d).Items).Cast<object>().ToList())
		{
			if (!(item is Light3D))
			{
				((ItemsControl)view3d).Items.Remove(item);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void LoadMap(MapConfig config)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Loading loading = new Loading();
		((Window)loading).Show();
		ClearGraphics();
		IfO86Lonu(config);
		AddGridLayer();
		MoveWorldPtToScreenCenter(default(Point));
		((Window)loading).Close();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Refresh(bool isForcedRefresh = false)
	{
		foreach (MapLayer layer in Layers)
		{
			layer.Refresh(isForcedRefresh);
		}
		if (IsEnable3DRendering)
		{
			view3d.InvalidateRender();
			view3d.ReAttach();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapConfig GetMapConfig()
	{
		return new MapConfig
		{
			X = Origin.X,
			Y = Origin.Y,
			Height = ((FrameworkElement)vRMztdN71).Height / (double)GUIRATIO,
			Width = ((FrameworkElement)vRMztdN71).Width / (double)GUIRATIO,
			Layers = Layers.ToArray()
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SetMapConfigExceptLayer(MapConfig config)
	{
		Origin = new Vector(config.X, config.Y);
		Size = new Size(config.Width, config.Height);
		((FrameworkElement)vRMztdN71).Height = config.Height * (double)GUIRATIO;
		((FrameworkElement)vRMztdN71).Width = config.Width * (double)GUIRATIO;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Clear(MapLayer maplayer, bool isUnDoAble = false)
	{
		if (isUnDoAble)
		{
			m_undoredoBuffer.AddCommand(new EditCommandRemove(maplayer.MapObjects));
		}
		foreach (MapObjectBase mapObject in maplayer.MapObjects)
		{
			Remove(mapObject);
		}
		maplayer.MapObjects.Clear();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Point WindowsPoint(MouseDevice d)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return d.GetPosition((IInputElement)(object)canvas);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapPoint GetMapPoint(MouseDevice d)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return Windows2Map(d.GetPosition((IInputElement)(object)canvas));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Point Map2Windows(MapPoint map)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		return new Point((Origin.X + map.X) * (double)GUIRATIO, (Size.Height - Origin.Y - map.Y) * (double)GUIRATIO);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MapPoint Windows2Map(Point windows)
	{
		return new MapPoint(((Point)(ref windows)).X / (double)GUIRATIO - Origin.X, Size.Height - ((Point)(ref windows)).Y / (double)GUIRATIO - Origin.Y);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void AddGridLayer()
	{
		((Panel)canvas).Children.Add((UIElement)(object)new GridLayer(this));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RemoveGridLayer()
	{
		if (((IEnumerable)((Panel)canvas).Children).OfType<GridLayer>().Any())
		{
			GridLayer gridLayer = ((IEnumerable)((Panel)canvas).Children).OfType<GridLayer>().First();
			gridLayer.mb3bhDbMbl();
			((Panel)canvas).Children.Remove((UIElement)(object)gridLayer);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MoveWorldPtToScreenCenter(Point pt)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (MoveMode)
		{
			return;
		}
		if (In2DMap())
		{
			Point val = Map2Windows(new MapPoint(((Point)(ref pt)).X, ((Point)(ref pt)).Y));
			Point val2 = default(Point);
			((Point)(ref val2))._002Ector(((Point)(ref val)).X * _scale, ((Point)(ref val)).Y * _scale);
			Point initialCenterPtGuess = default(Point);
			if (((FrameworkElement)this).ActualWidth == 0.0)
			{
				initialCenterPtGuess = InitialCenterPtGuess;
			}
			else
			{
				((Point)(ref initialCenterPtGuess))._002Ector(((FrameworkElement)this).ActualWidth * 0.5, ((FrameworkElement)this).ActualHeight * 0.5);
			}
			double num = (((Point)(ref initialCenterPtGuess)).X - ((Point)(ref val2)).X) / _scale;
			double num2 = (((Point)(ref initialCenterPtGuess)).Y - ((Point)(ref val2)).Y) / _scale;
			yyfDZ2Dga.ScrollToHorizontalOffset(0.0 - num);
			yyfDZ2Dga.ScrollToVerticalOffset(0.0 - num2);
		}
		else
		{
			view3d.Camera = QhRZdng1x();
			Camera camera = view3d.Camera;
			double x = ((Point)(ref pt)).X;
			Point3D position = view3d.Camera.Position;
			camera.Position = new Point3D(x, ((Point3D)(ref position)).Y, (double)Camera_Looking_Height - ((Point)(ref pt)).Y);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void MoveToCoordinateWindow()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		ChangenodecoordWindow changenodecoordWindow = new ChangenodecoordWindow();
		((Window)changenodecoordWindow).WindowStartupLocation = (WindowStartupLocation)1;
		if (((Window)changenodecoordWindow).ShowDialog() == true)
		{
			try
			{
				Point pt = default(Point);
				((Point)(ref pt))._002Ector(Convert.ToDouble(changenodecoordWindow.xcoord.Text), Convert.ToDouble(changenodecoordWindow.ycoord.Text));
				MoveWorldPtToScreenCenter(pt);
			}
			catch (Exception ex)
			{
				MessageBox.Show("数据输入有误: " + ex.Message, "錯誤", (MessageBoxButton)0, (MessageBoxImage)16);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool In2DMap()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void LabelSelectParks()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		Park[] array = GetSelectedMapObjects().OfType<Park>().ToArray();
		if (!array.Any())
		{
			return;
		}
		Func<Park, string> func = null;
		MessageBoxResult val = MessageBox.Show("是否已库位的名称作为显示字符串?", "询问", (MessageBoxButton)3);
		if ((int)val == 2)
		{
			return;
		}
		if ((int)val != 6)
		{
			if ((int)val == 7)
			{
				func = [MethodImpl(MethodImplOptions.NoInlining)] (Park p) =>
				{
					return p.ObjectId.ToString();
				};
			}
		}
		else
		{
			func = [MethodImpl(MethodImplOptions.NoInlining)] (Park p) =>
			{
				return p.Name ?? p.ObjectId.ToString();
			};
		}
		MapLayer mapLayer = Layers[LayerName.背景];
		int freeId = mapLayer.GetFreeId<AGVMap.MapObject.Text>();
		Park[] array2 = array;
		foreach (Park park in array2)
		{
			AGVMap.MapObject.Text text = new AGVMap.MapObject.Text();
			text.CreateModel(freeId++, park.Position, 0.0, func(park), 16711680u, 100.0, mapLayer);
			mapLayer.MapObjects.Add(text);
		}
		mapLayer.Refresh();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zDvUWwGtq()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		_scale = InitialScaleRate;
		RVPb60WZve.ScaleX = _scale;
		RVPb60WZve.ScaleY = _scale;
		yyfDZ2Dga.ScrollChanged += new ScrollChangedEventHandler(O7JaJmdNS);
		((UIElement)yyfDZ2Dga).PreviewMouseWheel += new MouseWheelEventHandler(zWBP6Ps7I);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KG8wpI9PB(object P_0, MouseEventArgs P_1)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (In2DMap() && IsDraggable)
		{
			Point position = P_1.GetPosition((IInputElement)(object)yyfDZ2Dga);
			if (((Point)(ref position)).X <= yyfDZ2Dga.ViewportWidth && ((Point)(ref position)).Y < yyfDZ2Dga.ViewportHeight)
			{
				((FrameworkElement)yyfDZ2Dga).Cursor = Cursors.SizeAll;
				lastDragPoint = (rightclickpos = position);
				Mouse.Capture((IInputElement)(object)yyfDZ2Dga);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VWB9SibO6(object P_0, MouseEventArgs P_1)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (In2DMap() && IsDraggable)
		{
			if ((object)Mouse.DirectlyOver == yyfDZ2Dga && ((FrameworkElement)yyfDZ2Dga).Cursor == Cursors.SizeAll)
			{
				((FrameworkElement)yyfDZ2Dga).Cursor = Cursors.Arrow;
				((UIElement)yyfDZ2Dga).ReleaseMouseCapture();
				Point? val = rightclickpos;
				Point position = P_1.GetPosition((IInputElement)(object)yyfDZ2Dga);
				if (!val.HasValue || (val.HasValue && val.GetValueOrDefault() != position))
				{
					((RoutedEventArgs)P_1).Handled = true;
				}
				lastDragPoint = (rightclickpos = null);
			}
		}
		else
		{
			((RoutedEventArgs)P_1).Handled = true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void wM0LymdT0(object P_0, MouseEventArgs P_1)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		Point position = P_1.GetPosition((IInputElement)(object)yyfDZ2Dga);
		P_1.GetPosition((IInputElement)(object)canvas);
		if (EAtbOvpcto != position)
		{
			EAtbOvpcto = position;
			if (lastDragPoint.HasValue)
			{
				double x = ((Point)(ref position)).X;
				Point value = lastDragPoint.Value;
				double num = x - ((Point)(ref value)).X;
				double y = ((Point)(ref position)).Y;
				value = lastDragPoint.Value;
				double num2 = y - ((Point)(ref value)).Y;
				lastDragPoint = position;
				yyfDZ2Dga.ScrollToHorizontalOffset(yyfDZ2Dga.HorizontalOffset - num);
				yyfDZ2Dga.ScrollToVerticalOffset(yyfDZ2Dga.VerticalOffset - num2);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void nHEhwJobD(double P_0, Point? P_1)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (In2DMap() && IsDraggable)
		{
			Point val = (P_1.HasValue ? P_1.Value : Map2Windows(new MapPoint(0.0, 0.0)));
			_scale *= P_0;
			Point val2 = default(Point);
			((Point)(ref val2))._002Ector(yyfDZ2Dga.ViewportWidth / 2.0, yyfDZ2Dga.ViewportHeight / 2.0);
			pqBbbUc3Vb = ((UIElement)yyfDZ2Dga).TranslatePoint(val2, (UIElement)(object)canvas);
			double x = ((Point)(ref val)).X;
			Point value = pqBbbUc3Vb.Value;
			double num = x - ((Point)(ref value)).X + yyfDZ2Dga.ViewportWidth / 2.0;
			double y = ((Point)(ref val)).Y;
			value = pqBbbUc3Vb.Value;
			double num2 = y - ((Point)(ref value)).Y + yyfDZ2Dga.ViewportHeight / 2.0;
			RVPb60WZve.ScaleX = _scale;
			RVPb60WZve.ScaleY = _scale;
			double num3 = (P_0 - 1.0) * 0.9;
			yyfDZ2Dga.ScrollToHorizontalOffset(yyfDZ2Dga.HorizontalOffset + num3 * num);
			yyfDZ2Dga.ScrollToVerticalOffset(yyfDZ2Dga.VerticalOffset + num3 * num2);
		}
		else if (P_0 > 1.0)
		{
			view3d.AddZoomForce(0.0 - Zoom_Delta_3D);
		}
		else
		{
			view3d.AddZoomForce(Zoom_Delta_3D);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RCkXOM5pN(double P_0)
	{
		if (!In2DMap())
		{
			view3d.AddRotateForce(P_0 * 0.28, 0.0);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RotateViewClockwise()
	{
		RCkXOM5pN(-90.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RotateViewAntiClockwise()
	{
		RCkXOM5pN(90.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void UrKiXMkWj(double P_0, double P_1)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (In2DMap())
		{
			yyfDZ2Dga.ScrollToHorizontalOffset(yyfDZ2Dga.HorizontalOffset + P_0 * (double)GUIRATIO);
			yyfDZ2Dga.ScrollToVerticalOffset(yyfDZ2Dga.VerticalOffset + P_1 * (double)GUIRATIO);
			return;
		}
		Camera camera = view3d.Camera;
		Point3D position = view3d.Camera.Position;
		double num = ((Point3D)(ref position)).X + P_0;
		position = view3d.Camera.Position;
		double y = ((Point3D)(ref position)).Y;
		position = view3d.Camera.Position;
		camera.Position = new Point3D(num, y, ((Point3D)(ref position)).Z + P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void TranslateViewLeft(double StepSize = 1.0)
	{
		UrKiXMkWj(0.0 - StepSize, 0.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void TranslateViewRight(double StepSize = 1.0)
	{
		UrKiXMkWj(StepSize, 0.0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void TranslateViewUp(double StepSize = 1.0)
	{
		UrKiXMkWj(0.0, 0.0 - StepSize);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void TranslateViewDown(double StepSize = 1.0)
	{
		UrKiXMkWj(0.0, StepSize);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ZoomOriginal()
	{
		if (In2DMap())
		{
			nHEhwJobD(InitialScaleRate / _scale, null);
		}
		else
		{
			view3d.Camera = QhRZdng1x();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ZoomIn(Point? Center)
	{
		nHEhwJobD(ScaleRate, Center);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ZoomOut(Point? Center)
	{
		nHEhwJobD(1.0 / ScaleRate, Center);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void zWBP6Ps7I(object P_0, MouseWheelEventArgs P_1)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ICYbm2XNdN = Mouse.GetPosition((IInputElement)(object)canvas);
		if (P_1.Delta > 0)
		{
			ZoomIn(ICYbm2XNdN);
		}
		else
		{
			ZoomOut(ICYbm2XNdN);
		}
		((RoutedEventArgs)P_1).Handled = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void O7JaJmdNS(object P_0, ScrollChangedEventArgs P_1)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (P_1.ExtentHeightChange == 0.0 && P_1.ExtentWidthChange == 0.0)
		{
			return;
		}
		Point? val = null;
		Point? val2 = null;
		if (!ICYbm2XNdN.HasValue)
		{
			if (pqBbbUc3Vb.HasValue)
			{
				Point val3 = default(Point);
				((Point)(ref val3))._002Ector(yyfDZ2Dga.ViewportWidth / 2.0, yyfDZ2Dga.ViewportHeight / 2.0);
				Point value = ((UIElement)yyfDZ2Dga).TranslatePoint(val3, (UIElement)(object)canvas);
				val = pqBbbUc3Vb;
				val2 = value;
			}
		}
		else
		{
			val = ICYbm2XNdN;
			val2 = Mouse.GetPosition((IInputElement)(object)canvas);
			ICYbm2XNdN = null;
		}
		if (val.HasValue)
		{
			Point value2 = val2.Value;
			double x = ((Point)(ref value2)).X;
			value2 = val.Value;
			double num = x - ((Point)(ref value2)).X;
			value2 = val2.Value;
			double y = ((Point)(ref value2)).Y;
			value2 = val.Value;
			double num2 = y - ((Point)(ref value2)).Y;
			double num3 = P_1.ExtentWidth / ((FrameworkElement)canvas).Width;
			double num4 = P_1.ExtentHeight / ((FrameworkElement)canvas).Height;
			double num5 = yyfDZ2Dga.HorizontalOffset - num * num3;
			double num6 = yyfDZ2Dga.VerticalOffset - num2 * num4;
			if (!double.IsNaN(num5) && !double.IsNaN(num6))
			{
				yyfDZ2Dga.ScrollToHorizontalOffset(num5);
				yyfDZ2Dga.ScrollToVerticalOffset(num6);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Map()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		pNXAtvUpctoZfgtUKf.WkX8PO2zSYUm8();
		GUIRATIO = 420f;
		InitialCenterPtGuess = new Point(646.0, 410.0);
		pathbaseheightFor3D = 0.01f;
		ArcSegmentFrequencyFor3D = 60;
		Camera_Looking_Height = 14f;
		InitialScaleRate = 0.10000000149011612;
		ScaleRate = 1.100000023841858;
		Zoom_Delta_3D = 0.2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool lIa1nNEec(MapObjectBase P_0)
	{
		return P_0.ObjectId == StartPathID;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private bool ytxTt5Hja(MapObjectBase P_0)
	{
		return P_0.ObjectId == EndPathID;
	}
}
