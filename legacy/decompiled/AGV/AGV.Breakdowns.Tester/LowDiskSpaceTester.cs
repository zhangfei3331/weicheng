using System;
using System.IO;
using System.Runtime.CompilerServices;
using hNVhfoNY7cpAMwaF6Si;

namespace AGV.Breakdowns.Tester;

public class LowDiskSpaceTester : BreakdownTester
{
	private static readonly long b7DGV4ki5q;

	private DriveInfo A3kGSGnSiu;

	private int ShfGFjHci7;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public LowDiskSpaceTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		base._002Ector();
		DirectoryInfo directoryInfo = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
		DriveInfo[] drives = DriveInfo.GetDrives();
		foreach (DriveInfo driveInfo in drives)
		{
			if (driveInfo.Name == directoryInfo.Root.Name)
			{
				A3kGSGnSiu = driveInfo;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override IBreakdown Test()
	{
		if (++ShfGFjHci7 > 200)
		{
			ShfGFjHci7 = 0;
			if (A3kGSGnSiu.TotalFreeSpace < b7DGV4ki5q)
			{
				return new Breakdown(37748761, Emergency.Unrecoverable);
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static LowDiskSpaceTester()
	{
		Ov3JZANWnQvHhf8kgnD.RZZES13zCCWni();
		b7DGV4ki5q = 1073741824L;
	}
}
