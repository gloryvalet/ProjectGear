using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Other;
using Screens.Common;
using UnityEngine.SceneManagement;

namespace Screens.Manager
{
	public class ScreenManager : MonoSingleton<ScreenManager>
	{
		private readonly Dictionary<string, BaseScreen> screens = new();
		private readonly Dictionary<string, BaseScreen> popups = new();
		private readonly List<string> activePopups = new();

		private string CurrentScreen { get; set; }
		private int sceneVersion;

		public async UniTask OpenScreen<T>() where T : BaseScreen
		{
			string screenName = typeof(T).Name;
			int version = sceneVersion;
			var prefab = await AddressableHelper.LoadComponent<BaseScreen>(screenName);
			if (!prefab || version != sceneVersion)
				return;

			CloseCurrentScreen();
			if (!screens.TryGetValue(screenName, out var screen) || !screen)
			{
				screen = Instantiate(prefab);
				screens[screenName] = screen;
			}
			CurrentScreen = screenName;
			screen.OpenScreen();
		}

		public void TriggerScreen<T>() where T : BaseScreen
		{
			if (screens.TryGetValue(typeof(T).Name, out var screen) && screen)
				screen.TriggerScreen();
		}

		private void OnEnable()
		{
			SceneManager.sceneLoaded += OnSceneLoaded;
		}

		private void OnDisable()
		{
			SceneManager.sceneLoaded -= OnSceneLoaded;
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			sceneVersion++;
			CurrentScreen = null;
			screens.Clear();
			popups.Clear();
			activePopups.Clear();
		}

		public void CloseCurrentScreen()
		{
			if (CurrentScreen != null && screens.TryGetValue(CurrentScreen, out var screen) && screen)
				screen.CloseScreen();
		}

		public void CloseScreen<T>() where T : BaseScreen
		{
			if (screens.TryGetValue(typeof(T).Name, out var screen) && screen)
				screen.CloseScreen();
		}

		public async UniTask OpenPopup<T>() where T : BaseScreen
		{
			var popup = await GetPopup<T>();
			if (popup)
				popup.OpenScreen();
		}

		public async UniTask<TScreen> OpenPopup<TScreen, TParam>(TParam param)
			where TScreen : BaseScreen, IPopupInitializable<TParam>
		{
			var popup = await GetPopup<TScreen>();
			if (popup)
			{
				popup.Init(param);
				popup.OpenScreen();
			}
			return popup;
		}

		private async UniTask<T> GetPopup<T>() where T : BaseScreen
		{
			string name = typeof(T).Name;
			int version = sceneVersion;
			var prefab = await AddressableHelper.LoadComponent<T>(name);
			if (!prefab || version != sceneVersion)
				return null;

			if (!popups.TryGetValue(name, out var popup) || !popup)
			{
				popup = Instantiate(prefab);
				popups[name] = popup;
			}
			if (!activePopups.Contains(name))
				activePopups.Add(name);
			return (T)popup;
		}

		public bool IsPopupOpen<T>() where T : BaseScreen
		{
			return popups.TryGetValue(typeof(T).Name, out var popup) && popup && popup.gameObject.activeSelf;
		}

		public void ClosePopup<T>() where T : BaseScreen
		{
			if (popups.TryGetValue(typeof(T).Name, out var popup) && popup)
				popup.CloseScreen();
		}

		public void CloseAllPopups()
		{
			foreach (string name in activePopups)
			{
				if (popups.TryGetValue(name, out var popup) && popup)
					popup.CloseScreen();
			}
			activePopups.Clear();
		}
	}
}
