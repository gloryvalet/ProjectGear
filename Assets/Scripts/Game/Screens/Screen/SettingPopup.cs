using Data;
using Manager;
using Services;
using Services.Interface;
using Screens.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class SettingPopup : BasePopup, IPopupInitializable<SettingPopupData>
	{
		public Button btnSound;

		public Button btnMusic;

		public Button btnHome;

		public Button btnClose;

		public GameObject offSound;

		public GameObject offMusic;

		private bool soundState;

		private bool musicState;

		private System.Action onHome;

		protected override void Initialize()
		{
			base.Initialize();
			InitButtons();
		}

		public void Init(SettingPopupData data)
		{
			onHome = data.OnHome;
			InitData();
			if (btnHome)
				btnHome.gameObject.SetActive(data.IsGamePlay);
			EnsureInitialized();
		}

		private void InitButtons()
		{
			if (btnHome)
			{
				btnHome.onClick.RemoveListener(OnClickHome);
				btnHome.onClick.AddListener(OnClickHome);
			}
			if (btnClose)
			{
				btnClose.onClick.RemoveListener(OnClickClose);
				btnClose.onClick.AddListener(OnClickClose);
			}
			btnSound.onClick.RemoveListener(OnClickSound);
			btnSound.onClick.AddListener(OnClickSound);
			btnMusic.onClick.RemoveListener(OnClickMusic);
			btnMusic.onClick.AddListener(OnClickMusic);
		}

		private void OnClickClose()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				CloseScreen();
		}

		private void OnClickHome()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				onHome?.Invoke();
		}

		private void OnClickSound()
		{
			if (GameDataManager.Instance.GameData.IsDoubleClick())
				return;

			UserData.SetSoundEnabled(!soundState);
			if (soundState)
				ServiceLocator.Get<IAudioService>()?.StopAllSounds();
			InitData();
		}

		private void OnClickMusic()
		{
			if (GameDataManager.Instance.GameData.IsDoubleClick())
				return;

			UserData.SetMusicEnabled(!musicState);
			ServiceLocator.Get<IAudioService>()?.CheckToActiveMusic();
			InitData();
		}

		private void InitData()
		{
			soundState = UserData.IsSoundEnabled();
			musicState = UserData.IsMusicEnabled();
			offSound.SetActive(!soundState);
			offMusic.SetActive(!musicState);
		}
	}
}
