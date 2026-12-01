using DG.Tweening;
using GameAction;
using Other;
using TMPro;
using UnityEngine;

namespace Manager
{
	public class ToastManager : MonoSingleton<ToastManager>
	{
		[SerializeField]
		private TextMeshProUGUI toastText;

		[SerializeField]
		private float fadeInDuration;

		[SerializeField]
		private float moveUpDistance;

		[SerializeField]
		private float moveDuration;

		[SerializeField]
		private float displayDuration;

		[SerializeField]
		private float fadeOutDuration;

		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		private RectTransform rectTransform;

		private Vector2 originalPosition;

		private Sequence toastSequence;

		protected override void Awake()
		{
			base.Awake();
			originalPosition = rectTransform.anchoredPosition;
			canvasGroup.alpha = 0f;
		}

		private void Start()
		{
			global::GameAction.GameAction.Subscribe<ShowToastSignal>(OnShowToast);
		}

		private void OnDestroy()
		{
			global::GameAction.GameAction.Unsubscribe<ShowToastSignal>(OnShowToast);
			toastSequence?.Kill();
		}

		private void OnShowToast(ShowToastSignal obj)
		{
			PlayToast(obj.Content);
		}

		private void PlayToast(string content)
		{
			toastSequence?.Kill();
			toastText.text = content;
			canvasGroup.alpha = 0f;
			rectTransform.anchoredPosition = originalPosition;
			toastSequence = DOTween.Sequence().SetLink(gameObject);
			toastSequence.Append(canvasGroup.DOFade(1f, fadeInDuration).SetEase(Ease.OutQuad));
			toastSequence.Join(MoveToastY(originalPosition.y + moveUpDistance, moveDuration).SetEase(Ease.OutCubic));
			toastSequence.AppendInterval(displayDuration);
			toastSequence.Append(MoveToastY(originalPosition.y + moveUpDistance + 30f, fadeOutDuration * 1.5f).SetEase(Ease.InQuad));
			toastSequence.Join(canvasGroup.DOFade(0f, fadeOutDuration).SetEase(Ease.InQuad));
			toastSequence.OnComplete(() => rectTransform.anchoredPosition = originalPosition);
		}

		private Tween MoveToastY(float endY, float duration)
		{
			return DOTween.To(() => rectTransform.anchoredPosition.y, value =>
			{
				Vector2 position = rectTransform.anchoredPosition;
				position.y = value;
				rectTransform.anchoredPosition = position;
			}, endY, duration);
		}
	}
}
