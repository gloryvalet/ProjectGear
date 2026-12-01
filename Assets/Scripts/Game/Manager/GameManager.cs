using Data;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using GameAction;
using Other;
using Plugins.Tick;
using UnityEngine;

namespace Manager
{
	public class GameManager : MonoSingleton<GameManager>
	{
		public TickManager tickManager = new TickManager();

		private bool initTickDone;

		private bool isChangingScene;

		public async void AddTick(object tickable)
		{
			await UniTask.WaitUntil(() => initTickDone);
			if (this)
				tickManager.Add(tickable);
		}

		public void RemoveTick(object tickable)
		{
			tickManager?.Remove(tickable);
		}

		private void Update()
		{
			tickManager.Tick();
		}

		private void FixedUpdate()
		{
			tickManager.FixedTick();
		}

		private void LateUpdate()
		{
			tickManager.LateTick();
		}

		protected override void Awake()
		{
			base.Awake();
			if (Instance != this)
				return;

			Application.targetFrameRate = 300;
			DOTween.SetTweensCapacity(4000, 500);
		}

		public void Start()
		{
			global::GameAction.GameAction.Subscribe<StartGameSignal>(OnStartGame);
			global::GameAction.GameAction.Subscribe<EndGameSignal>(OnEndGame);
			initTickDone = true;
		}

		private void OnDestroy()
		{
			global::GameAction.GameAction.Unsubscribe<StartGameSignal>(OnStartGame);
			global::GameAction.GameAction.Unsubscribe<EndGameSignal>(OnEndGame);
			tickManager = null;
		}

		private void OnStartGame(StartGameSignal obj)
		{
			if (isChangingScene)
				return;

			UserData.PayCurrency(1, "Energy");
			GoGamePlayScene();
		}

		private void OnEndGame(EndGameSignal obj)
		{
			AddressableHelper.ReleaseAllAsset();
			PoolHelper.ClearPool();
			UserData.Save();
		}

		public void GoGamePlayScene()
		{
			if (!isChangingScene)
				ChangeScene("3.GamePlayScene").Forget();
		}

#if UNITY_EDITOR
		public bool StartGmLevel(GoogleSheetData.Scripts.Configuration.LevelRecord level)
		{
			if (isChangingScene || level?.Phases?.Count is not > 0 ||
				UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "2.MainScene")
				return false;

			Screens.Manager.ScreenManager.Instance.CloseAllPopups();
			var manager = GameDataManager.Instance;
			manager.PrepareLevel(level);
			manager.GamePlaySessionData.Initialize();
			GoGamePlayScene();
			return true;
		}
#endif

		public void GoHomeScene()
		{
			if (isChangingScene)
				return;

			ChangeScene("2.MainScene", clearBattlePool: true).Forget();
		}

		private async UniTask ChangeScene(string sceneName, bool clearBattlePool = false)
		{
			isChangingScene = true;
			try
			{
				await TransitionManager.Instance.Intro(1f);
				await MyExtensions.LoadScene(sceneName);
				if (clearBattlePool)
					PoolHelper.ClearPool();
			}
			finally
			{
				isChangingScene = false;
			}
		}
	}
}
