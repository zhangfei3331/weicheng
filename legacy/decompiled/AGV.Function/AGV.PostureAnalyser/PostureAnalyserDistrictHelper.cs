using System.Runtime.CompilerServices;
using System.Xml;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.PostureAnalyser;

public class PostureAnalyserDistrictHelper
{
	private class PostureAnalyserDistrictHelper_nested : IPostureRegionConfigItem
	{
		[CompilerGenerated]
		private string kAuNmZEFbe;

		public string District
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			get
			{
				return kAuNmZEFbe;
			}
			[MethodImpl(MethodImplOptions.NoInlining)]
			[CompilerGenerated]
			set
			{
				kAuNmZEFbe = text;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void Load(XmlElement P_0)
		{
			District = this.GetStringFromSubStrings(P_0, "District");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public PostureAnalyserDistrictHelper_nested()
		{
			hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
			base._002Ector();
		}
	}

	private PostureRegionConfigs<PostureAnalyserDistrictHelper_nested> I6pBtqKi63;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PostureAnalyserDistrictHelper()
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		I6pBtqKi63 = new PostureRegionConfigs<PostureAnalyserDistrictHelper_nested>("config\\PostureRegionDistrict.config");
		base._002Ector();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public string GetDistrict(IPostureAnalyser postureAnalyser)
	{
		if (I6pBtqKi63.TryGetValue(postureAnalyser.ArmPosture, out var value))
		{
			return value.District;
		}
		return "";
	}
}
