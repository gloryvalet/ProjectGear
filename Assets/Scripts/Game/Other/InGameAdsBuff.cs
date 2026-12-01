using Data;
using Manager;
using TMPro;
using UnityEngine;

namespace Other
{
	public class InGameAdsBuff : MonoBehaviour
	{
		public TextMeshProUGUI tmpTime;

		public BuffType buffType;

		private AdsBuff adsBuff;

		private bool isActive;

		private void Start()
		{
			AddBuff();
		}

		public void AddBuff()
		{
			adsBuff = GameDataManager.Instance.GameData.AdsBuff;
			isActive = buffType switch
			{
				BuffType.Health => adsBuff.IsHealthActive,
				BuffType.Damage => adsBuff.IsDamageActive,
				BuffType.Speed => adsBuff.IsSpeedActive,
				_ => false
			};
			gameObject.SetActive(isActive);
		}

		private void Update()
		{
			InternalTick();
		}

		public void InternalTick()
		{
			if (!isActive)
				return;

			float remaining = buffType switch
			{
				BuffType.Health => adsBuff.GetHealthRemaining(),
				BuffType.Damage => adsBuff.GetDamageRemaining(),
				BuffType.Speed => adsBuff.GetSpeedRemaining(),
				_ => 0f
			};
			tmpTime.text = remaining.ToMMSS();
		}
	}
}
