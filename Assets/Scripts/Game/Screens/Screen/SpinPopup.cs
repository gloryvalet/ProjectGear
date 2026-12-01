using System.Collections.Generic;
using Data;
using DG.Tweening;
using Manager;
using Screens.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class SpinPopup : BasePopup
	{
		public Transform spinObject;

		public Transform backObject;

		public List<SpinItem> spineItems;

		public Button btnSpin;

		public Image rewardObject;

		public Image imgBack;

		private bool isSpinning;

		protected override void Initialize()
		{
			base.Initialize();
			btnSpin.onClick.RemoveListener(OnSpinButtonClicked);
			btnSpin.onClick.AddListener(OnSpinButtonClicked);
		}

		public override void OpenScreen()
		{
			EnsureInitialized();
			base.OpenScreen();
			btnSpin.gameObject.SetActive(true);
		}

		public override void CloseScreen()
		{
			base.CloseScreen();
			GameDataManager.Instance.GamePlaySessionData.isDead = false;
		}

		private void OnSpinButtonClicked()
		{
			if (isSpinning)
				return;

			isSpinning = true;
			imgBack.enabled = true;
			rewardObject.DOFade(0f, 0f);
			btnSpin.gameObject.SetActive(false);

			int index = Random.Range(0, spineItems.Count);
			SpinItem item = spineItems[index];
			float angle = -360f * Random.Range(3, 6) - 360f / spineItems.Count * index;
			spinObject.DORotate(new Vector3(0f, 0f, angle), 5f, RotateMode.FastBeyond360)
				.SetEase(Ease.OutCubic).SetLink(gameObject)
				.OnComplete(() =>
				{
					isSpinning = false;
					HandleReward(item.reward);
				});
		}

		private void HandleReward(StarterPackReward reward)
		{
			imgBack.enabled = false;
			backObject.rotation = spinObject.rotation;
			rewardObject.DOFade(1f, 0.35f).SetLoops(5, LoopType.Yoyo).SetLink(gameObject)
				.OnComplete(() =>
				{
					rewardObject.DOFade(1f, 0f);
					GamePlayManager.Instance.ShowFirstUpdate();
					CloseScreen();
				});

			if (reward.type == 0)
				ClaimCurrency(reward);
			else if (reward.type == 1)
				ClaimBuff(reward);
		}

		private void ClaimCurrency(StarterPackReward starterPackReward)
		{
			UserData.AddCurrency(starterPackReward.amount, starterPackReward.key);
		}

		private void ClaimBuff(StarterPackReward starterPackReward)
		{
			var data = GameDataManager.Instance;
			var buffs = data.GameData.AdsBuff;
			var gameplay = GamePlayManager.Instance;
			switch (starterPackReward.key)
			{
				case "1":
					buffs.ApplyHealthBuff(0.5f, starterPackReward.amount);
					var session = data.GamePlaySessionData;
					session.currentHealth += (int)(session.baseHealth * buffs.AdsBuffHealth);
					gameplay.InitUITakeDamage();
					break;
				case "2":
					buffs.ApplyDamageBuff(0.5f, starterPackReward.amount);
					break;
				case "3":
					buffs.ApplySpeedBuff(0.5f, starterPackReward.amount);
					break;
			}

			foreach (var indicator in gameplay.gamePlayUIView.adsBuffs)
				indicator.AddBuff();
		}
	}
}
