using Cysharp.Threading.Tasks;
using DG.Tweening;
using Data;
using GameAction;
using GamePlay;
using Gear;
using GoogleSheetData.Scripts.Configuration;
using Other;
using Screens.Manager;
using Screens.Screen;
using Services;
using Services.Interface;
using UnityEngine;

namespace Manager
{
	public class GamePlayManager : MonoBehaviour
	{
		public static GamePlayManager Instance;

		public GridManager gridManager;

		public EnemyManager enemyManager;

		public GamePlayUIView gamePlayUIView;

		private GameDataManager gameDataManager;

		private GamePlaySessionData gamePlaySessionData;

		public AddGearPopup addGearPopup;

		public IntroLevel introLevel;


		private Tween showGridTween;

		private bool isShowGrid;

		private bool isShowFirstUpdate;

		private bool isUpgradePopupShowing;

		private bool isLossResultShowing;
		private bool isWinResultShowing;

		private void Awake()
		{
			Instance = this;
			gameDataManager = GameDataManager.Instance;
			gamePlaySessionData = gameDataManager.GamePlaySessionData;
		}

		private void Start()
		{
			TransitionManager.Instance.OutroBlack(1f).Forget();
			TransitionManager.Instance.Outro(1f).Forget();

			bool hasLevel = gamePlaySessionData?.levelRecord?.Phases?.Count > 0;
			if (hasLevel)
			{
				InitPhase();
				InitUIData();
			}

			InitButtons();
			if (hasLevel)
				UpdateUICoin(null);

			ServiceLocator.Get<IAudioService>()?.PlayMusic("space_combat_theme", 1f, true);
			global::GameAction.GameAction.Subscribe<UpdateGamePlayCoinSignal>(UpdateUICoin);

			if (hasLevel && !introLevel)
				ShowOpeningSelection();
		}

		internal void ShowOpeningSelection()
		{
			if (!TryOpenSpinPopup(pauseBattle: false))
				ShowFirstUpdate();
		}

		private void OnDestroy()
		{
			global::GameAction.GameAction.Unsubscribe<UpdateGamePlayCoinSignal>(UpdateUICoin);
			if (Instance == this)
			{
				Instance = null;
			}
		}

		public void ShowReviveOffer(GamePlaySessionData session)
		{
			OpenReviveOffer(session).Forget();
		}

		private async UniTask OpenReviveOffer(GamePlaySessionData session)
		{
			var popup = await ScreenManager.Instance.OpenPopup<RevivePopup, System.Action>(session.FinishLoss);
			if (!popup && this)
				session.FinishLoss();
		}

		public void ShowLossResult(GamePlaySessionData session)
		{
			if (!isWinResultShowing && !isLossResultShowing && session.levelRecord != null)
			{
				isLossResultShowing = true;
				OpenResultPopup(session.levelRecord, false);
			}
		}

		private void OnGameLose()
		{
			gamePlaySessionData.OnLose();
		}

		private void UpdateUICoin(UpdateGamePlayCoinSignal obj)
		{
			if (gamePlayUIView && gamePlayUIView.tmpCoin && gamePlaySessionData != null)
				gamePlayUIView.tmpCoin.text = gamePlaySessionData.GetCurrentCoin().ToString();
		}

		public void NextPhase()
		{
			if (isWinResultShowing || gamePlaySessionData.HasTriggeredLoss)
				return;

			enemyManager.ClearPhaseTargets();
			if (gamePlaySessionData.CanNextPhase(1))
			{
				gamePlaySessionData.phaseRecord = null;
				enemyManager.InitEnemy();
				return;
			}

			isWinResultShowing = true;
			gamePlaySessionData.isBattle = false;

			LevelRecord nextLevel = gameDataManager.GetNextLevelByOrder(gamePlaySessionData.levelRecord.Order);
			UserData.SetUserLevelOrder(nextLevel.Order);
			OpenResultPopup(gamePlaySessionData.levelRecord, true);
		}

#if UNITY_EDITOR
		public bool CanUseGmBattleCommands =>
			enemyManager && enemyManager.IsGmWaveReady && gamePlaySessionData?.levelRecord != null &&
			!gamePlaySessionData.isDead && !isWinResultShowing && !isLossResultShowing;

		public bool CanBeginGmBattle =>
			CanUseGmBattleCommands && isUpgradePopupShowing && addGearPopup && addGearPopup.OnClickBattle != null;

		public bool BeginGmBattle()
		{
			if (!CanBeginGmBattle)
				return false;

			addGearPopup.OnClickBattle = null;
			addGearPopup.HidePopup();
			StartBattle();
			return true;
		}

		public bool SetGmWave(int wave)
		{
			if (!CanUseGmBattleCommands || wave < 1 || wave > gamePlaySessionData.levelRecord.Phases.Count)
				return false;

			enemyManager.InvalidateGmWaveCallbacks();
			gamePlaySessionData.currentPhaseIndex = wave - 1;
			gamePlaySessionData.phaseRecord = null;
			enemyManager.InitEnemy();
			UpdateUI();
			return true;
		}

		public bool FinishGmBattle(bool win)
		{
			if (!CanUseGmBattleCommands || !gamePlaySessionData.isBattle)
				return false;

			gamePlaySessionData.isBattle = false;
			enemyManager.ClearGmBattle();
			var bullets = gamePlaySessionData.Bullets;
			for (int index = 0; index < bullets.Length; index++)
				gamePlaySessionData.DespawnBullets(index);

			if (win)
			{
				isWinResultShowing = true;
				OpenResultPopup(gamePlaySessionData.levelRecord, true);
			}
			else
			{
				gamePlaySessionData.FinishGmLoss();
				InitUITakeDamage();
			}
			return true;
		}
#endif

		private void OpenResultPopup(LevelRecord level, bool isWin)
		{
			ScreenManager.Instance.OpenPopup<GameResultPopup, GameResultPopupData>(
				new GameResultPopupData { IsWin = isWin, levelRecord = level }).Forget();
		}

		public bool TryOpenSpinPopup(bool pauseBattle)
		{
			const int ticketCost = 3;
			if (UserData.GetCurrency(PlayerPrefsKey.Ticket) < ticketCost)
				return false;

			if (pauseBattle)
				gamePlaySessionData.isDead = true;
			UserData.PayCurrency(ticketCost, PlayerPrefsKey.Ticket);
			ScreenManager.Instance.OpenPopup<SpinPopup>().Forget();
			return true;
		}

		private void InitPhase()
		{
			gridManager.UpdateGridsDictionaryFromLists();
			enemyManager.InitEnemy();
		}

		public void InitButtons()
		{
			if (!gamePlayUIView)
				return;

			if (gamePlayUIView.btnShowGrid)
			{
				gamePlayUIView.btnShowGrid.onClick.RemoveListener(CallShowGrid);
				gamePlayUIView.btnShowGrid.onClick.AddListener(CallShowGrid);
			}
			if (gamePlayUIView.btnExit)
			{
				gamePlayUIView.btnExit.onClick.RemoveListener(OnClickExit);
				gamePlayUIView.btnExit.onClick.AddListener(OnClickExit);
			}
			if (gamePlayUIView.btnSpeed)
			{
				gamePlayUIView.btnSpeed.onClick.RemoveListener(OnClickSpeed);
				gamePlayUIView.btnSpeed.onClick.AddListener(OnClickSpeed);
			}
		}


		private void OnClickExit()
		{
			if (!gameDataManager.GameData.IsDoubleClick())
				ScreenManager.Instance.OpenPopup<SettingPopup, SettingPopupData>(
					new SettingPopupData { IsGamePlay = true, OnHome = OpenGiveUp }).Forget();
		}

		private void OpenGiveUp()
		{
			var manager = ScreenManager.Instance;
			if (!manager.IsPopupOpen<GiveUpPopup>())
				manager.OpenPopup<GiveUpPopup>().Forget();
		}

		private void OnClickSpeed()
		{
			if (gamePlaySessionData == null || gameDataManager.GameData.IsDoubleClick())
				return;
			if (UserData.SpeedAvailable(out float speed))
			{
				if (gamePlaySessionData.IsSpeeding)
					SetBattleSpeed(1f, showSpeed: false);
				else
					SetBattleSpeed(speed, showSpeed: true);
				return;
			}

			ScreenManager.Instance.OpenPopup<SellSpeedPopup, SellSpeedPopupData>(
				new SellSpeedPopupData { onX2 = SetX2 }).Forget();
		}

		private void ApplySpeed()
		{
			if (UserData.SpeedAvailable(out float speed))
				SetBattleSpeed(speed, showSpeed: true);
		}

		private void SetX2()
		{
			SetBattleSpeed(2f, showSpeed: true);
		}

		private void SetBattleSpeed(float speed, bool showSpeed)
		{
			gamePlaySessionData.gameTimeScale = speed;
			if (gamePlayUIView && gamePlayUIView.tmpSpeed)
			{
				gamePlayUIView.tmpSpeed.gameObject.SetActive(showSpeed);
				if (showSpeed)
					gamePlayUIView.tmpSpeed.text = $"X{speed}";
			}
			gamePlaySessionData.SetTimeScale();
		}

		private void CallShowGrid()
		{
		}

		private void ShowGrid()
		{
		}

		private void HideGrid()
		{
		}

		public void UpdateUI()
		{
			InitUIData();
		}

		private void InitUIData()
		{
			InitUIClaimKill();
			if (gamePlayUIView && gamePlayUIView.tmpHealth && gamePlayUIView.imgShield &&
				gamePlayUIView.tmpShield && gamePlayUIView.imgHealthFill)
				InitUITakeDamage();
		}

		private void InitUIClaimKill()
		{
			var session = gamePlaySessionData;
			var level = session?.levelRecord;
			if (!gamePlayUIView || level == null)
				return;

			if (gamePlayUIView.tmpLevel)
				gamePlayUIView.tmpLevel.text = $"LV{session.gamePlayLevel}/{level.MaxLevel}";
			if (gamePlayUIView.imgLevelFill && level.UpgradeIds?.Count > 0)
			{
				int required = GetCurrentLevelUpRecord().GamePlayExperiencePerLevel;
				float fill = required > 0 ? (float)(session.gamePlayExperience % required) / required : 0f;
				gamePlayUIView.imgLevelFill.DOFillAmount(fill, 0.35f).SetLink(gamePlayUIView.imgLevelFill.gameObject);
			}
			gamePlayUIView.UpdateTmpPower();
			if (gamePlayUIView.tmpRound && level.Phases != null)
				gamePlayUIView.tmpRound.text = $"ROUND {session.currentPhaseIndex + 1}/{level.Phases.Count}";
		}

		public void InitUITakeDamage()
		{
			gamePlayUIView.tmpHealth.text = gamePlaySessionData.currentHealth.ToString();
			gamePlayUIView.imgShield.gameObject.SetActive(gamePlaySessionData.currentShield > 0);
			gamePlayUIView.tmpShield.text = gamePlaySessionData.currentShield.ToString();
			gamePlayUIView.imgHealthFill.DOFillAmount(
				(float)gamePlaySessionData.currentHealth / gamePlaySessionData.baseHealth,
				0.35f).SetLink(gamePlayUIView.imgHealthFill.gameObject);
		}

		public void ClaimCurrencyReward(GameObject prefab, Vector3 position)
		{
			AnimateCurrencyReward(prefab, position, gamePlayUIView.normalCurrencyTarget);
		}

		public void ClaimKillReward(EnemyRecord enemyRecord, Vector3 position)
		{
			if (gamePlayUIView && gamePlayUIView.coinPrefab && gamePlayUIView.coinTarget)
			{
				AnimateCurrencyReward(gamePlayUIView.coinPrefab, position, gamePlayUIView.coinTarget,
					() => ApplyKillReward(enemyRecord));
				return;
			}

			ApplyKillReward(enemyRecord);
		}

		private void AnimateCurrencyReward(GameObject prefab, Vector3 position, Transform target, System.Action onCollect = null)
		{
			GameObject reward = prefab.Spawn(position, Quaternion.identity, gamePlayUIView.coinPrefab.transform.parent);
			reward.transform.localScale = Vector3.one;
			reward.SetActive(true);
			MyExtensions.PlayCollectAnimation(reward.transform, target, onComplete: onCollect);
		}

		private void ApplyKillReward(EnemyRecord enemyRecord)
		{
			gamePlaySessionData.AddGamePlayCoin(enemyRecord.Coin);
			int maxLevel = gamePlaySessionData.levelRecord.MaxLevel;
			if (gamePlaySessionData.gamePlayLevel < maxLevel)
			{
				gamePlaySessionData.gamePlayExperience += enemyRecord.Experience;
				int requiredExperience = GetCurrentLevelUpRecord().GamePlayExperiencePerLevel;
				if (!isUpgradePopupShowing && gamePlaySessionData.gamePlayExperience >= requiredExperience)
				{
					gamePlaySessionData.gamePlayExperience -= requiredExperience;
					gamePlaySessionData.gamePlayLevel++;
					InitUIClaimKill();
					if (gamePlaySessionData.gamePlayLevel <= maxLevel)
					{
						OnLevelUp();
					}

					return;
				}
			}

			InitUIClaimKill();
		}

		public void TakeDamage(EnemyPack enemyPack)
		{
			int damage = enemyPack.currentHealth + enemyPack.CurrentShield;
			enemyManager.DealDamage(enemyPack.center, damage, DamageElement.None);
			ExceptHealth(damage);
		}

		public void TakeDamage(int damage)
		{
			ExceptHealth(damage);
		}

		private void ExceptHealth(int damage)
		{
			if (isWinResultShowing)
				return;

			if (gamePlaySessionData.currentShield > 0)
			{
				int absorbed = Mathf.Min(gamePlaySessionData.currentShield, damage);
				gamePlaySessionData.currentShield -= absorbed;
				damage -= absorbed;
			}

			if (damage > 0)
			{
				gamePlaySessionData.currentHealth -= damage;
			}

			if (gamePlaySessionData.currentHealth <= 0)
			{
				gamePlaySessionData.currentHealth = 0;
				OnGameLose();
			}

			InitUITakeDamage();
		}

		public void Health(int amount)
		{
			gamePlaySessionData.currentHealth += amount;
			InitUITakeDamage();
		}

		public void AddShield(int amount)
		{
			gamePlaySessionData.currentShield += amount;
			InitUITakeDamage();
		}

		public void OnLevelUp()
		{
			ShowBattleUpgrade();
		}

		public void ShowUpgradePopupByChest()
		{
			ShowBattleUpgrade();
		}

		private void ShowBattleUpgrade()
		{
			if (!addGearPopup || isUpgradePopupShowing || gamePlaySessionData?.levelRecord?.UpgradeIds?.Count is not > 0)
				return;

			gamePlaySessionData.isBattle = false;
			ShowUpgradePopup(GetCurrentLevelUpRecord());
			if (gamePlayUIView && gamePlayUIView.gearCanvas)
				gamePlayUIView.gearCanvas.sortingOrder = 100;
		}

		public void ShowFirstUpdate()
		{
			if (isShowFirstUpdate || !addGearPopup || gameDataManager.UpgradeData == null ||
				string.IsNullOrEmpty(gamePlaySessionData?.levelRecord?.FirstUpgrade))
				return;

			isShowFirstUpdate = true;
			ShowUpgradePopup(gameDataManager.GetUpgradeRecord(gamePlaySessionData.levelRecord.FirstUpgrade));
		}

		private void ShowUpgradePopup(UpgradeRecord upgradeRecord)
		{
			if (!addGearPopup || upgradeRecord == null)
				return;

			isUpgradePopupShowing = true;
			addGearPopup.upgradeRecord = upgradeRecord;
			addGearPopup.ResetSlot();
			addGearPopup.InitData();
			addGearPopup.OnClickBattle = StartBattle;
			addGearPopup.ShowPopup();
			if (gamePlayUIView && gamePlayUIView.sellCanvas)
				gamePlayUIView.sellCanvas.gameObject.SetActive(true);
			gamePlaySessionData.canHandelGear = true;
		}

		private void StartBattle()
		{
			isUpgradePopupShowing = false;
			gamePlaySessionData.StartBattle();
			gamePlaySessionData.canHandelGear = false;
			if (gamePlayUIView && gamePlayUIView.gearCanvas)
				gamePlayUIView.gearCanvas.sortingOrder = 0;
			if (gamePlayUIView && gamePlayUIView.sellCanvas)
				gamePlayUIView.sellCanvas.gameObject.SetActive(false);
		}

		private UpgradeRecord GetUpgradeRecord(int currentLevel)
		{
			var upgradeIds = gamePlaySessionData.levelRecord.UpgradeIds;
			int index = Mathf.Clamp(currentLevel - 1, 0, upgradeIds.Count - 1);
			return gameDataManager.GetUpgradeRecord(upgradeIds[index]);
		}

		public UpgradeRecord GetCurrentLevelUpRecord()
		{
			return GetUpgradeRecord(gamePlaySessionData.gamePlayLevel);
		}
	}
}
