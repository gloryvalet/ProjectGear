using DG.Tweening;
using Other;
using Services;
using Services.Interface;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class StoreGemItem : MonoBehaviour
	{
		public IAPProductId productId;
		public int amount;
		public TextMeshProUGUI tmpPrice;
		public TextMeshProUGUI tmpAmount;
		public Button btnBuy;
		public string currencyKey;
		public string defaultPrice;

		private Tween openTween;

		public void OnOpen(float delay)
		{
			openTween?.Kill();
			transform.localScale = Vector3.zero;
			openTween = transform.DOScale(1f, 0.25f).SetEase(Ease.OutBack).SetDelay(delay).SetLink(gameObject);
		}

		private void Start()
		{
			tmpAmount.text = amount.ToString();
			string price = ServiceLocator.Get<IIapService>()?.GetLocalizedPrice(GameConstants.GetProductId(productId));
			tmpPrice.text = string.IsNullOrEmpty(price) ? defaultPrice : price;
			btnBuy.onClick.AddListener(StoreScreen.NotifyUnavailable);
		}
	}
}
