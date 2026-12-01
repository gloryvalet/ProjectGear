using AppsFlyerSDK;
using Other;
using UnityEngine;

namespace Manager
{
	public class AppsflyerManager : MonoSingleton<AppsflyerManager>, IAppsFlyerConversionData
	{
		[SerializeField]
		private string androidAppId;

		[SerializeField]
		private string iosAppId;

		[SerializeField]
		private bool isDebug;

		private string _sessionId;

		private float _sessionStartTime;

		private bool _playtimeSentThisSession;

		protected override void Awake()
		{
		}

		private void OnApplicationPause(bool isPaused)
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void SendPlaytimeEvent()
		{
		}

		public void LogPurchase(string productId, float revenue, string currency = "USD")
		{
		}

		public void onConversionDataSuccess(string conversionData)
		{
		}

		public void onConversionDataFail(string error)
		{
		}

		public void onAppOpenAttribution(string attributionData)
		{
		}

		public void onAppOpenAttributionFailure(string error)
		{
		}
	}
}
