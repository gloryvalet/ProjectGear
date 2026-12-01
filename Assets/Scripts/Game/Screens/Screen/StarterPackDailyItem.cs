using Data;
using Manager;
using TMPro;
using UnityEngine;

namespace Screens.Screen
{
	public class StarterPackDailyItem : MonoBehaviour
	{
		public TextMeshProUGUI tmpDay;
		public Color normalColor;
		public Color selectedColor;
		public StarterPackReward[] starterPackRewards;

		public void Setup(bool isSelected)
		{
			tmpDay.color = isSelected ? selectedColor : normalColor;
		}

		public void ClaimRewards()
		{
			foreach (var reward in starterPackRewards)
			{
				if (reward.type == 0)
				{
					UserData.AddCurrency(reward.amount, reward.key);
					continue;
				}
				if (reward.type != 1)
					continue;

				var buffs = GameDataManager.Instance.GameData.AdsBuff;
				switch (reward.key)
				{
					case "1":
						buffs.ApplyHealthBuff(0.5f, reward.amount);
						break;
					case "2":
						buffs.ApplyDamageBuff(0.5f, reward.amount);
						break;
					case "3":
						buffs.ApplySpeedBuff(0.5f, reward.amount);
						break;
				}
			}
		}
	}
}
