using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using AGV.Collections;
using AGV.Messages;
using ExdH0YjEWlhtWMuY6m;

namespace agv_fx4._5.AGVTest;

internal class MessageLogger
{
	private ListBox s9i9R7mRZ;

	private CachedCollection<Message> FWBO46tFI;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MessageLogger(GroupBox P_0, ListBox P_1)
	{
		K2HbfeeEo7SgNWX6jR.IhlF240zceiWr();
		FWBO46tFI = new CachedCollection<Message>();
		base._002Ector();
		((UIElement)P_0).Visibility = (Visibility)0;
		s9i9R7mRZ = P_1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void OayHedUfo()
	{
		IEnumerable<Message> cached = FWBO46tFI.GetCached();
		List<string> list = new List<string>();
		int num = ((CollectionView)((ItemsControl)s9i9R7mRZ).Items).Count + cached.Count();
		if (((CollectionView)((ItemsControl)s9i9R7mRZ).Items).Count > 0 && num > 100)
		{
			for (int i = 0; i < num - 100; i++)
			{
				if (((CollectionView)((ItemsControl)s9i9R7mRZ).Items).Count <= 0)
				{
					break;
				}
				((ItemsControl)s9i9R7mRZ).Items.RemoveAt(0);
			}
		}
		foreach (Message item in cached)
		{
			string text = item.DataTime.ToString("HH:mm:ss.ffff ") + BitConverter.ToString(item.Data);
			list.Add(text);
			((ItemsControl)s9i9R7mRZ).Items.Add((object)text);
		}
		File.AppendAllLines("message.log", list);
		if (((CollectionView)((ItemsControl)s9i9R7mRZ).Items).Count > 0 && cached.Any())
		{
			s9i9R7mRZ.ScrollIntoView(((ItemsControl)s9i9R7mRZ).Items[((CollectionView)((ItemsControl)s9i9R7mRZ).Items).Count - 1]);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void gIrX3U5I5(Message P_0)
	{
		FWBO46tFI.Add(P_0);
	}
}
