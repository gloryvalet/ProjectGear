using System;
using Data;
using GameAction;
using Manager;
using Other;
using Screens.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class BuyAdsBuffPopup : BasePopup, IPopupInitializable<Action>
	{
		public Button btnNoThanks;
		public Button btnStart;
		public BuyAdsItem btnSpeed;
		public BuyAdsItem btnHealth;
		public BuyAdsItem btnDamage;
		public TextMeshProUGUI tmpLevel;
		public GameObject normal;
		public GameObject hard;
		public GameObject veryHard;
		public GameObject lockBooster;

		private const float BuffAmount = 0.5f;
		private const float BuffDuration = 900f;
		private AdsBuff adsBuff;
		private bool starting;

		private Action startBattle;

		public void Init(Action startBattle)
		{
			this.startBattle = startBattle;
		}

		protected override void Initialize()
		{
			base.Initialize();
			adsBuff = GameDataManager.Instance.GameData.AdsBuff;
			btnNoThanks.onClick.AddListener(CloseScreen);
			btnStart.onClick.AddListener(OnClickGoGame);
			btnSpeed.onClickActive = () => adsBuff.ApplySpeedBuff(BuffAmount, BuffDuration);
			btnHealth.onClickActive = () => adsBuff.ApplyHealthBuff(BuffAmount, BuffDuration);
			btnDamage.onClickActive = () => adsBuff.ApplyDamageBuff(BuffAmount, BuffDuration);
		}

		public override void OpenScreen()
		{
			EnsureInitialized();
			starting = false;
			base.OpenScreen();
			var level = GameDataManager.Instance.GetCurrentLevel();
			tmpLevel.text = $"Level {level.Order}";
			lockBooster.SetActive(level.Order < 5);
			normal.SetActive(level.DifficultyType == "Normal");
			hard.SetActive(level.DifficultyType == "Hard");
			veryHard.SetActive(level.DifficultyType == "Very Hard");
		}

		private void OnClickGoGame()
		{
			if (starting)
				return;

			if (UserData.GetCurrency("Energy") <= 0)
			{
				global::GameAction.GameAction.Fire(new ShowToastSignal { Content = "Not enough energy!!!" });
				return;
			}

			starting = true;
			CloseScreen();
			startBattle?.Invoke();
		}
	}
}
