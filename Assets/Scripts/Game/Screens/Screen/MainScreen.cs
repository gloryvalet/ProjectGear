using System.Linq;
using Cysharp.Threading.Tasks;
using Data;
using Manager;
using GoogleSheetData.Scripts.Configuration;
using Other;
using Screens.Common;
using Screens.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class MainScreen : BaseScreen
	{
		private const string StartTutorial = "Start_Tutorial";
		private const string FirstBattleTutorial = "go_game_tut";
		private const string IceTutorial = "Ice_Tutorial";

		public MainLevelUIItem[] levelUIItems;

		[SerializeField] private Sprite normalLevelMarker;
		[SerializeField] private Sprite hardLevelMarker;
		[SerializeField] private Sprite easyLevelMarker;
		[SerializeField] private Sprite insaneLevelMarker;
		[SerializeField] private Sprite lockedLevelMarker;
		[SerializeField] private Image mapRailFill;
		[SerializeField] private Image mapBackground;
		[SerializeField] private Color eliteMapTint = new Color32(255, 197, 169, 255);

		public Sprite easyButtonIcon;

		public Sprite normalButtonIcon;

		public Sprite hardButtonIcon;

		public Sprite insaneButtonIcon;

		public Image imgButtonPlay;

		public TextMeshProUGUI tmpLevel;

		public TextMeshProUGUI tmpDifficulty;

		public Button btnPlay;

		public Button btnShop;

		public Button btnSetting;


		public Button btnNormalMode;

		public Button btnEliteMode;

		public Button btnDailyQuest;

		public Button btnFreeGem;

		public Button btnUpgrade;

		public Button btnStarterPack;

		public GameObject activeNormal;

		public GameObject activeElite;

		public GameObject dailyDot;

		public GameObject upgradeDot;

		private bool isElite;

		public TextMeshProUGUI tmpDailyTaskReward;

		public TextMeshProUGUI tmpDailyTaskDes;

		public Button btnPlayTut;

		public GameObject tutGamePlay;

		public Button btnTutIce;

		public GameObject tutIce;

		private bool isStartingLevel;

		protected override void Initialize()
		{
			InitButtons();
		}

		public override void OpenScreen()
		{
			base.OpenScreen();
			EnsureInitialized();
			if (!UserData.IsTutorial(FirstBattleTutorial))
			{
				UserData.TutorialDone(StartTutorial);
				UserData.TutorialDone(FirstBattleTutorial);
				InitLevel();
				StartBattle();
				UserData.Save();
				return;
			}

			TransitionManager.Instance.OutroBlack(1f).Forget();
			TransitionManager.Instance.Outro(1f).Forget();
			InitLevel();
			CheckToActiveDailyDot();
			CheckToActiveUpgradeDot();
			UpdateLevelGatedButtons();
		}

		private void UpdateLevelGatedButtons()
		{
			int order = UserData.GetUserLevelOrder();
			btnFreeGem.gameObject.SetActive(order >= 5);
			btnDailyQuest.gameObject.SetActive(order >= 2);
			btnStarterPack.gameObject.SetActive(order >= 2);
		}

		private void InitLevel()
		{
			var manager = GameDataManager.Instance;
			if (manager.LevelData == null || manager.LevelData.data.Count == 0)
				return;

			LevelRecord level = manager.GetLevelByOrder(UserData.GetUserLevelOrder());
			manager.SetCurrentLevel(level.Id);
			if (imgButtonPlay)
				imgButtonPlay.sprite = GetButtonSpriteByDifficulty(level.DifficultyType);
			if (tmpLevel)
				tmpLevel.text = $"PLAY · LEVEL {level.Order}";
			if (tmpDifficulty)
				tmpDifficulty.text = level.DifficultyType;

			RefreshLevelMap(level);
		}

		private void RefreshLevelMap(LevelRecord current)
		{
			if (levelUIItems == null || levelUIItems.Length == 0 || !levelUIItems[0])
				return;

			var orderedLevels = GameDataManager.Instance.LevelData.data.OrderBy(level => level.Order).ToList();
			int selectedIndex = orderedLevels.IndexOf(current);
			int count = Mathf.Min(orderedLevels.Count, levelUIItems.Length);
			int start = Mathf.Clamp(selectedIndex - count / 2, 0, orderedLevels.Count - count);
			int nextRegularMarker = 1;
			float activePosition = 0f;

			for (int slot = 0; slot < count; slot++)
			{
				var level = orderedLevels[start + slot];
				bool selected = level == current;
				var marker = levelUIItems[selected ? 0 : nextRegularMarker++];
				if (!marker)
					continue;
				marker.gameObject.SetActive(true);
				marker.Setup(level);

				float position = (slot + 0.5f) / count;
				var markerRect = (RectTransform)marker.transform;
				var layoutRect = selected ? (RectTransform)markerRect.parent : markerRect;
				layoutRect.anchorMin = layoutRect.anchorMax = new Vector2(0.5f, position);
				layoutRect.anchoredPosition = Vector2.zero;
				float size = selected ? 191f : 154f;
				layoutRect.sizeDelta = new Vector2(size, size);
				if (selected)
				{
					activePosition = position;
					markerRect.anchoredPosition = Vector2.zero;
					markerRect.sizeDelta = new Vector2(168f, 168f);
				}

				if (!marker.imgIcon)
					continue;
				marker.imgIcon.sprite = level.Order > current.Order && lockedLevelMarker ? lockedLevelMarker : level.DifficultyType switch
				{
					"Normal" => normalLevelMarker,
					"Hard" => hardLevelMarker,
					"Very Hard" or "Insane" => insaneLevelMarker,
					_ => easyLevelMarker
				};
			}

			for (int index = nextRegularMarker; index < levelUIItems.Length; index++)
				if (levelUIItems[index])
					levelUIItems[index].gameObject.SetActive(false);

			if (mapRailFill)
				mapRailFill.fillAmount = activePosition;
		}

		private void InitButtons()
		{
			if (btnSetting)
			{
				btnSetting.onClick.RemoveListener(OnClickSetting);
				btnSetting.onClick.AddListener(OnClickSetting);
			}
			if (btnPlay)
			{
				btnPlay.onClick.RemoveListener(OnClickPlay);
				btnPlay.onClick.AddListener(OnClickPlay);
			}
			if (btnDailyQuest)
			{
				btnDailyQuest.onClick.RemoveListener(OnClickDailyQuest);
				btnDailyQuest.onClick.AddListener(OnClickDailyQuest);
			}
			if (btnUpgrade)
			{
				btnUpgrade.onClick.RemoveListener(OnClickUpgrade);
				btnUpgrade.onClick.AddListener(OnClickUpgrade);
			}
			btnShop.onClick.RemoveListener(OnClickShop);
			btnShop.onClick.AddListener(OnClickShop);
			btnFreeGem.onClick.RemoveListener(OnClickFreeGem);
			btnFreeGem.onClick.AddListener(OnClickFreeGem);
			btnStarterPack.onClick.RemoveListener(OnClickStarterPack);
			btnStarterPack.onClick.AddListener(OnClickStarterPack);
			btnNormalMode.onClick.RemoveListener(OnClickNormalMode);
			btnNormalMode.onClick.AddListener(OnClickNormalMode);
			btnEliteMode.onClick.RemoveListener(OnClickEliteMode);
			btnEliteMode.onClick.AddListener(OnClickEliteMode);
			btnTutIce.onClick.RemoveListener(OnClickUpgrade);
			btnTutIce.onClick.AddListener(OnClickUpgrade);
			SetSelectedMode(false);

			tutGamePlay.SetActive(false);
			tutIce.SetActive(UserData.IsTutorial(StartTutorial) && UserData.GetUserLevelOrder() >= 2 &&
				!UserData.IsTutorial(IceTutorial));
		}

		private void OnClickStarterPack()
		{
			var manager = ScreenManager.Instance;
			if (!isStartingLevel && !manager.IsPopupOpen<StarterPackPopup>() &&
				!GameDataManager.Instance.GameData.IsDoubleClick())
				manager.OpenPopup<StarterPackPopup>().Forget();
		}

		private void OnClickUpgrade()
		{
			OpenUpgradeScreen(checkDoubleClick: true);
		}

		private void OpenUpgradeScreen(bool checkDoubleClick)
		{
			if (isStartingLevel || (checkDoubleClick && GameDataManager.Instance.GameData.IsDoubleClick()))
				return;

			tutIce.SetActive(false);
			ScreenManager.Instance.OpenScreen<UpgradeScreen>().Forget();
		}

		private void OnClickPlay()
		{
			OpenBattleBoosterPopup(checkDoubleClick: true);
		}

		private void OpenBattleBoosterPopup(bool checkDoubleClick)
		{
			var dataManager = GameDataManager.Instance;
			var manager = ScreenManager.Instance;
			if (isStartingLevel || manager.IsPopupOpen<BuyAdsBuffPopup>() ||
				dataManager.LevelData == null || dataManager.LevelData.data.Count == 0)
				return;
			if (checkDoubleClick && dataManager.GameData.IsDoubleClick())
				return;

			manager.OpenPopup<BuyAdsBuffPopup, System.Action>(StartBattle).Forget();
		}

		private void StartBattle()
		{
			if (isStartingLevel)
				return;
			isStartingLevel = true;
			global::GameAction.GameAction.Fire(new global::GameAction.StartGameSignal());
		}

		private void OnClickShop()
		{
			if (!isStartingLevel && !GameDataManager.Instance.GameData.IsDoubleClick())
				ScreenManager.Instance.OpenScreen<StoreScreen>().Forget();
		}

		private void OnClickSetting()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				ScreenManager.Instance.OpenPopup<SettingPopup, SettingPopupData>(
					new SettingPopupData { IsGamePlay = false }).Forget();
		}

		private void OnClickNormalMode()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				SetSelectedMode(false);
		}

		private void OnClickEliteMode()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				SetSelectedMode(true);
		}

		private void SetSelectedMode(bool elite)
		{
			isElite = elite;
			activeElite.SetActive(isElite);
			activeNormal.SetActive(!isElite);
			if (mapBackground)
				mapBackground.color = isElite ? eliteMapTint : Color.white;
		}

		private void OnClickDailyQuest()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				ScreenManager.Instance.OpenPopup<DailyTaskPopup, DailyTaskPopupData>(
					new DailyTaskPopupData { OnClickClose = CheckToActiveDailyDot, OnClickGo = GoToDailyTask }).Forget();
		}

		private void GoToDailyTask(string type)
		{
			switch (type)
			{
				case nameof(GameData.UpgradeCount):
					OpenUpgradeScreen(checkDoubleClick: false);
					break;
				case nameof(GameData.MergeCount):
				case nameof(GameData.WinCount):
				case nameof(GameData.UserBoosterCount):
				case nameof(GameData.UpgradeGearToMaxCount):
				case nameof(GameData.EnemyKilled):
					OpenBattleBoosterPopup(checkDoubleClick: false);
					break;
			}
		}

		private void OnClickFreeGem()
		{
			if (!isStartingLevel && !GameDataManager.Instance.GameData.IsDoubleClick())
				ScreenManager.Instance.OpenPopup<FreeGemsPopup>().Forget();
		}

		private Sprite GetButtonSpriteByDifficulty(string difficulty)
		{
			return difficulty switch
			{
				"Hard" => normalButtonIcon,
				"Very Hard" => hardButtonIcon,
				_ => easyButtonIcon
			};
		}

		public override void TriggerScreen()
		{
		}

		private void CheckToActiveDailyDot()
		{
			var manager = GameDataManager.Instance;
			var records = manager.dailyTaskData.data;
			var ready = records.Find(record => !manager.GameData.ClaimedDailyTasks.Contains(record.Id) && CheckProgressByType(record));
			dailyDot.SetActive(ready != null);
			var displayed = ready ?? records[0];
			tmpDailyTaskDes.text = displayed.Name;
			tmpDailyTaskReward.text = displayed.RewardAmount.ToString();
		}

		internal void CheckToActiveUpgradeDot()
		{
			var records = GameDataManager.Instance.FragmentData.data;
			upgradeDot.SetActive(records.Exists(record =>
			{
				int level = UserData.GetFragmentLevel(record.Id);
				int balance = UserData.GetFragment(record.Id);
				return MyExtensions.FindFragmentState(record, level) switch
				{
					FragmentState.Lock => balance >= record.UnlockRequirement,
					FragmentState.Progress => balance >= record.GetRequireFragment(level),
					_ => false
				};
			}));
		}

		private bool CheckProgressByType(DailyTaskRecord record)
		{
			return GameDataManager.Instance.GameData.GetDailyTaskProgress(record.QuestType) >= record.RequireAmount;
		}
	}
}
