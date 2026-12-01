using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Manager;
using Screens.Common;
using Screens.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class RevivePopup : BasePopup, IPopupInitializable<Action>
	{
		private const int ChoiceSeconds = 5;

		public Button btnNoThanks;

		public Button btnRevive;

		public TextMeshProUGUI tmpTime;

		private float choiceTimer;
		private bool isOpen;
		private int lastTimeValue = -1;
		private Action decline;
		private Tween scaleTween;

		public void Init(Action onDecline)
		{
			decline = onDecline;
		}

		protected override void Initialize()
		{
			base.Initialize();
			if (btnNoThanks)
				btnNoThanks.onClick.AddListener(OnClickNoThanks);
			if (btnRevive)
				btnRevive.onClick.AddListener(OnClickRevive);
			choiceTimer = ChoiceSeconds;
			if (tmpTime)
				tmpTime.text = ChoiceSeconds.ToString();
		}

		public override void OpenScreen()
		{
			EnsureInitialized();
			base.OpenScreen();
			isOpen = true;
		}

		public override void CloseScreen()
		{
			base.CloseScreen();
			isOpen = false;
			decline = null;
		}

		private void Update()
		{
			if (!isOpen)
				return;

			if (choiceTimer <= 0f)
			{
				OnClickNoThanks();
				return;
			}

			choiceTimer -= Time.deltaTime;
			UpdateTimerLabel();
		}

		private void UpdateTimerLabel()
		{
			int seconds = Mathf.RoundToInt(choiceTimer);
			if (!tmpTime || seconds == lastTimeValue)
				return;

			lastTimeValue = seconds;
			tmpTime.text = seconds.ToString();
			scaleTween?.Kill();
			var label = tmpTime.transform;
			label.localScale = Vector3.one;
			scaleTween = label.DOScale(1.3f, 0.1f).SetEase(Ease.OutQuad)
				.OnComplete(() => tmpTime.transform.DOScale(1f, 0.1f).SetEase(Ease.InQuad));
		}

		private void OnClickRevive()
		{
			if (!isOpen || GameDataManager.Instance.GameData.IsDoubleClick())
				return;

			ScreenManager.Instance.ClosePopup<RevivePopup>();
			GameDataManager.Instance.GamePlaySessionData.OnRevive();
		}

		private async void OnClickNoThanks()
		{
			if (!isOpen || GameDataManager.Instance.GameData?.IsDoubleClick() == true)
				return;

			var callback = decline;
			CloseScreen();
			await UniTask.WaitForSeconds(1f);
			if (this)
				callback?.Invoke();
		}
	}
}
