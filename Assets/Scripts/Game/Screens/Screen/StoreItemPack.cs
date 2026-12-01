using DG.Tweening;
using Other;
using Services;
using Services.Interface;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class StoreItemPack : MonoBehaviour
	{
		public IAPProductId productId;
		public float speedUp;
		public TextMeshProUGUI tmpPrice;
		public Button btnBuy;
		public GameObject lockButton;
		public int gemBonus;
		public IAPProductId higherProductId;
		public StoreItemPack lowerPack;
		public string defaultPrice;

		private Tween openTween;

		private void Start()
		{
			InitData();
		}

		public void OnOpen(float delay)
		{
			openTween?.Kill();
			transform.localScale = Vector3.zero;
			openTween = transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack).SetDelay(delay).SetLink(gameObject);
		}

		public void InitData()
		{
			var iap = ServiceLocator.Get<IIapService>();
			string id = GameConstants.GetProductId(productId);
			string higherId = GameConstants.GetProductId(higherProductId);
			bool owned = iap != null && (iap.IsProductOwned(id) ||
				!string.IsNullOrEmpty(higherId) && iap.IsProductOwned(higherId));
			lockButton.SetActive(owned);
			btnBuy.gameObject.SetActive(!owned);
			if (owned)
				return;
			string price = iap?.GetLocalizedPrice(id);
			tmpPrice.text = string.IsNullOrEmpty(price) ? defaultPrice : price;
		}
	}
}
