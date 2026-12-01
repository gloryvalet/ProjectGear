using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Common
{
	public class BasePopup : BaseScreen
	{
		public Image imgBg;
		public Transform content;
		public bool closeWhenTapBackground;

		private const float TransitionDuration = 0.75f;
		private bool closing;

		protected override void Initialize()
		{
			if (!closeWhenTapBackground || !imgBg)
				return;

			if (!imgBg.TryGetComponent(out Button button))
				button = imgBg.gameObject.AddComponent<Button>();
			button.targetGraphic = imgBg;
			button.onClick.RemoveListener(OnClickBgClose);
			button.onClick.AddListener(OnClickBgClose);
		}

		private void OnClickBgClose()
		{
			CloseScreen();
		}

		public override void OpenScreen()
		{
			AnimateOpen(null);
		}

		protected void AnimateOpen(Action onOpened)
		{
			DOTween.Kill(this);
			closing = false;
			if (content)
				content.localScale = Vector3.zero;

			gameObject.SetActive(true);
			if (!content || !imgBg)
			{
				onOpened?.Invoke();
				return;
			}

			imgBg.DOFade(0.75f, TransitionDuration).SetId(this).SetLink(gameObject);
			var scale = content.DOScale(1f, TransitionDuration).SetEase(Ease.OutBack)
				.SetId(this).SetLink(gameObject);
			if (onOpened != null)
			{
				scale.OnComplete(() =>
				{
					if (!closing)
						onOpened();
				});
			}
		}

		public override void CloseScreen()
		{
			AnimateClose(null);
		}

		protected void AnimateClose(Action onClosed)
		{
			if (closing || !gameObject.activeSelf)
				return;

			closing = true;
			if (!content || !imgBg)
			{
				gameObject.SetActive(false);
				onClosed?.Invoke();
				return;
			}

			imgBg.DOFade(0f, TransitionDuration).SetId(this).SetLink(gameObject);
			content.DOScale(0f, TransitionDuration).SetEase(Ease.InBack)
				.SetId(this).SetLink(gameObject).OnComplete(() =>
				{
					gameObject.SetActive(false);
					onClosed?.Invoke();
				});
		}
	}
}
