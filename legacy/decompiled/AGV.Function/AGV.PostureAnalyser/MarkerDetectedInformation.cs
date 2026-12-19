using System.Runtime.CompilerServices;
using AGV.Function.PostureAnalyser;
using z1FV94rNLjZkpCYuYk6;

namespace AGV.PostureAnalyser;

public struct MarkerDetectedInformation
{
	public int DownMarkerId;

	public bool DownMarkerDetected;

	public bool DownMarkerMissed;

	public int UpMarkerId;

	public bool UpMarkerDetected;

	public bool UpMarkerMissed;

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal MarkerDetectedInformation(LyjPostureAnalyserMethod.Uay8tKV2yJmqmjfF9l pack)
	{
		hjkkEkrXgrTWf8TlJD7.Q9PKkoYzxgheY();
		DownMarkerId = pack.UNQmdYmi5p;
		DownMarkerDetected = pack.dpkmTXSEmy;
		DownMarkerMissed = pack.SZomD8UroM;
		UpMarkerId = pack.zaWm5Ne2PS;
		UpMarkerDetected = pack.gtamsVf5PK;
		UpMarkerMissed = pack.D61m9Lsfep;
	}
}
