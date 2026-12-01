using Data;
using DG.Tweening;
using GameAction;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Other.Currency
{
	public class CurrencyView : MonoBehaviour
	{
		public string key;

		public TextMeshProUGUI tmpAmount;

		public Button btnAdd;

		private int currentValue;

		private Tween amountTween;

		protected virtual void Start()
		{
			currentValue = UserData.GetCurrency(key);
			tmpAmount.text = currentValue.ToString();
			global::GameAction.GameAction.Subscribe<UpdateCurrency>(UpdateCurrency);
		}

		protected virtual void OnDestroy()
		{
			global::GameAction.GameAction.Unsubscribe<UpdateCurrency>(UpdateCurrency);
		}

		protected virtual void UpdateCurrency(UpdateCurrency obj)
		{
			if (obj.Key != key || !tmpAmount)
				return;

			Transform amountTransform = tmpAmount.transform;
			amountTransform.DOKill();
			amountTween?.Kill();
			amountTransform.localScale = Vector3.one;
			amountTransform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 1, 0.5f)
				.SetUpdate(true).SetLink(tmpAmount.gameObject);

			int displayedAmount = currentValue;
			currentValue = obj.Value;
			amountTween = DOTween.To(() => displayedAmount, value =>
			{
				displayedAmount = value;
				tmpAmount.text = value.ToString();
			}, currentValue, 0.6f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(tmpAmount.gameObject);
		}

		private void OnClickAdd()
		{
		}
	}
}
