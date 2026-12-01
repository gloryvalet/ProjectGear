using System;
using Data;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Other
{
	public class BuyAdsItem : MonoBehaviour
	{
		public GameObject activeIcon;
		public GameObject deActiveIcon;
		public TextMeshProUGUI tmpTime;
		public Button btnActive;
		public BuffType buffType;
		public Action onClickActive;

		private AdsBuff adsBuff;
		private bool isActive;

		private void Start()
		{
			adsBuff = GameDataManager.Instance.GameData.AdsBuff;
			isActive = GetRemaining() > 0f;
			activeIcon.SetActive(isActive);
			deActiveIcon.SetActive(!isActive);
			btnActive.onClick.AddListener(OnClickActive);
		}

		private void OnClickActive()
		{
			onClickActive?.Invoke();
			activeIcon.SetActive(true);
			deActiveIcon.SetActive(false);
			isActive = GetRemaining() > 0f;
		}

		private void Update()
		{
			if (isActive)
				tmpTime.text = GetRemaining().ToMMSS();
		}

		private float GetRemaining()
		{
			return buffType switch
			{
				BuffType.Health => adsBuff.GetHealthRemaining(),
				BuffType.Damage => adsBuff.GetDamageRemaining(),
				BuffType.Speed => adsBuff.GetSpeedRemaining(),
				_ => 0f
			};
		}
	}
}
