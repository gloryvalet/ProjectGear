using System;
using System.Collections.Generic;
using Plugins.Tick;
using UnityEngine;

namespace Data
{
	[Serializable]
	public class GameData : ITickable
	{
		public AdsBuff AdsBuff;

		private const float BuffDuration = 900f;

		public float CurrentRecoveryTime;

		public bool IsRecovering;

		public int EnemyKilled;

		public int UpgradeCount;

		public int MergeCount;

		public int WinCount;

		public int UserBoosterCount;

		public int UpgradeGearToMaxCount;

		public List<string> ClaimedDailyTasks = new();

		public int GetDailyTaskProgress(string type)
		{
			return type switch
			{
				nameof(EnemyKilled) => EnemyKilled,
				nameof(UpgradeCount) => UpgradeCount,
				nameof(MergeCount) => MergeCount,
				nameof(WinCount) => WinCount,
				nameof(UserBoosterCount) => UserBoosterCount,
				nameof(UpgradeGearToMaxCount) => UpgradeGearToMaxCount,
				_ => 0
			};
		}

		private DateTime lastTimeClicked;

		public DateTime LoginTime { get; set; }

		public string CurrentLevel { get; set; }

		public void BuyHealth(float amount)
		{
			AdsBuff.ApplyHealthBuff(amount, BuffDuration);
		}

		public void BuyDamage(float amount)
		{
			AdsBuff.ApplyDamageBuff(amount, BuffDuration);
		}

		public void BuySpeed(float amount)
		{
			AdsBuff.ApplySpeedBuff(amount, BuffDuration);
		}

		public bool IsDoubleClick()
		{
			var now = DateTime.Now;
			if ((now - lastTimeClicked).TotalMilliseconds < 500)
				return true;
			lastTimeClicked = now;
			return false;
		}

		public void UpdateBuffs()
		{
			AdsBuff.Update();
		}

		public void Tick()
		{
			if (IsRecovering)
			{
				if (CurrentRecoveryTime > 0f)
					CurrentRecoveryTime -= Time.deltaTime;
				else
				{
					IsRecovering = false;
					UserData.AddCurrency(1, "Energy");
				}
			}
			UpdateBuffs();
		}

		public void Destroy()
		{
			AdsBuff.Save();
		}

		public void Init()
		{
			AdsBuff = new AdsBuff();
			AdsBuff.Load();
		}
	}
}
