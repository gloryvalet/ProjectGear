using UnityEngine;
using System.Linq;
using Data;
using GameAction;
using GoogleSheetData.Scripts.Configuration;
using Other;

namespace Manager
{
	public class GameDataManager : MonoSingleton<GameDataManager>
	{
		public GamePlaySessionData GamePlaySessionData;

		public GameData GameData;

		public EnemyData EnemyData;

		public LevelData LevelData;

		public PhaseData PhaseData;

		public UpgradeData UpgradeData;

		public GearsData GearsData;


		public WeaponData WeaponData;

		public RewardData RewardData;

		public BulletEffectData BulletEffectData;

		public FragmentData FragmentData;

		public DailyTaskData dailyTaskData;

		protected override void Awake()
		{
			base.Awake();
			GameData = new GameData();
		}

		private void Start()
		{
			global::GameAction.GameAction.Subscribe<StartGameSignal>(ResetGamePlaySessionData);
			GameData.Init();
			LoadDailyTasksData();
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
				GameData.AdsBuff?.Save();
		}

		private void Update()
		{
			GameData.Tick();
		}

		private void OnDestroy()
		{
			global::GameAction.GameAction.Unsubscribe<StartGameSignal>(ResetGamePlaySessionData);
			if (GameData?.AdsBuff != null)
			{
				SaveDailyTasksData();
				GameData.Destroy();
			}
		}

		private void ResetGamePlaySessionData(StartGameSignal obj)
		{
			var level = GetCurrentLevel();
			PrepareLevel(level);
			GamePlaySessionData.Initialize();
			GamePlaySessionData.SetCurrentCoin(level.StartCoin);
		}

		public void PrepareLevel(LevelRecord level)
		{
			GamePlaySessionData?.Dispose();
			SetCurrentLevel(level.Id);
			const int baseHealth = 1000;
			GamePlaySessionData = new GamePlaySessionData
			{
				levelRecord = level,
				gamePlayCoin = level.StartCoin,
				baseHealth = baseHealth,
				currentHealth = baseHealth + (int)(baseHealth * GameData.AdsBuff.AdsBuffHealth),
				gameTimeScale = 1f,
				buffStats = new BuffStats(),
				MaxBullets = 500,
				MaxEnemies = 1000
			};
		}

		public LevelRecord GetCurrentLevel()
		{
			return LevelData.data.FirstOrDefault(record => record.Id.Equals(GameData.CurrentLevel)) ?? LevelData.data[0];
		}

		public void SetCurrentLevel(string levelId)
		{
			GameData.CurrentLevel = levelId;
		}

		private void LoadDailyTasksData()
		{
			if (UserData.IsNewDay("DailyTask"))
				return;

			GameData.EnemyKilled = PlayerPrefs.GetInt(nameof(GameData.EnemyKilled));
			GameData.UpgradeCount = PlayerPrefs.GetInt(nameof(GameData.UpgradeCount));
			GameData.MergeCount = PlayerPrefs.GetInt(nameof(GameData.MergeCount));
			GameData.WinCount = PlayerPrefs.GetInt(nameof(GameData.WinCount));
			GameData.UserBoosterCount = PlayerPrefs.GetInt(nameof(GameData.UserBoosterCount));
			GameData.UpgradeGearToMaxCount = PlayerPrefs.GetInt(nameof(GameData.UpgradeGearToMaxCount));
			GameData.ClaimedDailyTasks = UserData.GetList(nameof(GameData.ClaimedDailyTasks));
		}

		private void SaveDailyTasksData()
		{
			PlayerPrefs.SetInt(nameof(GameData.EnemyKilled), GameData.EnemyKilled);
			PlayerPrefs.SetInt(nameof(GameData.UpgradeCount), GameData.UpgradeCount);
			PlayerPrefs.SetInt(nameof(GameData.MergeCount), GameData.MergeCount);
			PlayerPrefs.SetInt(nameof(GameData.WinCount), GameData.WinCount);
			PlayerPrefs.SetInt(nameof(GameData.UserBoosterCount), GameData.UserBoosterCount);
			PlayerPrefs.SetInt(nameof(GameData.UpgradeGearToMaxCount), GameData.UpgradeGearToMaxCount);
			UserData.SetList(GameData.ClaimedDailyTasks, nameof(GameData.ClaimedDailyTasks));
			PlayerPrefs.Save();
		}

		public LevelRecord GetLevelByOrder(int order)
		{
			return LevelData.data.FirstOrDefault(record => record.Order == order) ?? LevelData.data[0];
		}

		public LevelRecord GetNextLevelByOrder(int order)
		{
			return LevelData.data.FirstOrDefault(record => record.Order == order + 1) ?? LevelData.data[LevelData.data.Count - 1];
		}

		public EnemyRecord GetEnemyRecord(string enemyId)
		{
			return EnemyData.data.FirstOrDefault(record => record.Id.Equals(enemyId)) ?? EnemyData.data[0];
		}

		public PhaseRecord GetPhaseRecord(string phaseId)
		{
			return PhaseData.data.FirstOrDefault(record => record.Id.Equals(phaseId)) ?? PhaseData.data[0];
		}

		public GearsRecord GetGearsRecord(string gearId)
		{
			return GearsData.data.FirstOrDefault(record => record.Id.Equals(gearId)) ?? GearsData.data[0];
		}

		public UpgradeRecord GetUpgradeRecord(string upgradeId)
		{
			return UpgradeData.data.FirstOrDefault(record => record.Id.Equals(upgradeId)) ?? UpgradeData.data[0];
		}

		public WeaponRecord GetWeaponRecord(string weaponId)
		{
			return WeaponData.data.FirstOrDefault(record => record.Id.Equals(weaponId)) ?? WeaponData.data[0];
		}

		public RewardRecord GetRewardRecord(string id)
		{
			return RewardData.data.FirstOrDefault(record => record.Id.Equals(id)) ?? RewardData.data[0];
		}

		public BulletEffectRecord GetBulletEffectRecord(string id)
		{
			return BulletEffectData.data.FirstOrDefault(record => record.Id.Equals(id)) ?? BulletEffectData.data[0];
		}

		public FragmentRecord GetFragmentRecord(string fragmentId)
		{
			return FragmentData.data.FirstOrDefault(record => record.Id.Equals(fragmentId)) ?? FragmentData.data[0];
		}
	}
}
