using DG.Tweening;
using Gear;
using Other;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Manager
{
	public class GamePlayUIView : MonoBehaviour
	{
		public Canvas gearCanvas;

		public Button btnSetting;

		public Button btnShowGrid;

		public TextMeshProUGUI tmpLevel;

		public TextMeshProUGUI tmpRound;

		[SerializeField] private TextMeshProUGUI tmpDifficulty;
		[SerializeField] private Image difficultyIcon;

		public Image imgLevelFill;

		public TextMeshProUGUI tmpCoin;

		public TextMeshProUGUI tmpPower;

		public TextMeshProUGUI tmpHealth;

		public Image imgHealthFill;

		public Image imgShield;

		public TextMeshProUGUI tmpShield;

		public CanvasGroup sellCanvas;

		public TextMeshProUGUI tmpPrice;

		public RectTransform gridContainer;

		public float showValue;

		public float hideValue;

		public Button btnSpeed;

		public Button btnExit;

		public TextMeshProUGUI tmpSpeed;

		public InGameAdsBuff[] adsBuffs;

		public GameObject coinPrefab;

		public Transform coinTarget;

		public Transform normalCurrencyTarget;

		public GameObject ticketPrefab;

		public GameObject gemPrefab;

		public TextMeshProUGUI tmpDamage;

		public CritDamageText critDamageText;

		public TextMeshProUGUI tmpHint;

		private float _displayedPower;

		private Tweener _powerTween;

		internal void SetDifficulty(string difficulty)
		{
			if (!tmpDifficulty)
				return;

			tmpDifficulty.text = difficulty?.ToUpperInvariant() ?? string.Empty;
			tmpDifficulty.color = difficulty switch
			{
				"Hard" => new Color32(255, 120, 99, 255),
				"Very Hard" or "Insane" => new Color32(255, 200, 92, 255),
				_ => new Color32(196, 234, 255, 255)
			};
			if (difficultyIcon)
				difficultyIcon.enabled = difficulty is "Hard" or "Very Hard" or "Insane";
		}

		public void ShowSellPrice(int? price)
		{
			if (sellCanvas)
				sellCanvas.DOFade(price.HasValue ? 1f : 0.5f, 0.35f).SetLink(sellCanvas.gameObject);

			if (tmpPrice)
			{
				if (price.HasValue)
					tmpPrice.text = price.Value.ToString();
				tmpPrice.gameObject.SetActive(price.HasValue);
			}
		}

		public void UpdateTmpPower()
		{
			var manager = GearsManager.instance;
			if (!tmpPower || !manager || manager.gearsGrid == null)
				return;

			int total = 0;
			foreach (GearsGridRow row in manager.gearsGrid)
			{
				if (row?.row == null)
					continue;

				foreach (BaseGearsHolder holder in row.row)
				{
					if (holder && holder.gears)
						total += holder.gears.gearsRecord?.VirtualPower ?? 0;
				}
			}

			int difference = total - Mathf.RoundToInt(_displayedPower);
			if (difference == 0)
				return;

			Color changeColor = difference > 0 ? Color.green : Color.red;
			ShowPowerDifference(difference, changeColor);
			_powerTween?.Kill();
			tmpPower.color = changeColor;

			_powerTween = DOTween.To(() => _displayedPower, value =>
			{
				_displayedPower = value;
				tmpPower.text = Mathf.RoundToInt(value).ToString();
			}, total, 0.4f).SetEase(Ease.OutCubic).SetLink(gameObject).OnComplete(() =>
			{
				DOTween.To(() => tmpPower.color, value => tmpPower.color = value, Color.white, 0.3f)
					.SetLink(tmpPower.gameObject);
			});
		}

		private void ShowPowerDifference(int difference, Color changeColor)
		{
			var label = tmpPower.Spawn(Vector3.zero, Quaternion.identity, tmpPower.transform.parent);
			DOTween.Kill(label);
			DOTween.ToAlpha(() => label.color, value => label.color = value, 1f, 0f)
				.SetTarget(label).SetLink(label.gameObject);
			label.transform.localScale = Vector3.one;
			label.transform.position = tmpPower.transform.position;
			label.text = difference > 0 ? string.Format("+{0}", difference) : difference.ToString();
			label.color = changeColor;

			float endY = label.transform.localPosition.y + 80f;
			var animation = DOTween.Sequence().SetLink(label.gameObject);
			animation.Append(label.transform.DOLocalMoveY(endY, 1f).SetEase(Ease.OutCubic));
			animation.Insert(0.3f, DOTween.ToAlpha(() => label.color, value => label.color = value, 0f, 0.7f)
				.SetTarget(label));
			animation.OnComplete(() => label.Despawn());
		}

		public void ShowGearTip(string tip, Vector3 worldPosition)
		{
			if (string.IsNullOrEmpty(tip) || !tmpHint)
				return;

			var label = tmpHint.Spawn(Vector3.zero, Quaternion.identity, tmpHint.transform.parent);
			label.gameObject.SetActive(true);
			DOTween.Kill(label);
			DOTween.To(() => label.alpha, alpha => label.alpha = alpha, 1.5f, 0f)
				.SetTarget(label).SetLink(label.gameObject);
			label.transform.localScale = Vector3.one;
			label.transform.position = worldPosition;
			label.text = tip;

			float endY = label.transform.localPosition.y + 80f;
			var animation = DOTween.Sequence().SetLink(label.gameObject);
			animation.Append(label.transform.DOLocalMoveY(endY, 1.5f).SetEase(Ease.OutCubic));
			animation.Insert(0.3f, DOTween.To(() => label.alpha, alpha => label.alpha = alpha, 0f, 1f));
			animation.OnComplete(() => label.Despawn());
		}

		public void ShowDamage(int damage, Vector2 worldPosition, bool isCrit = false)
		{
			var position = new Vector3(worldPosition.x + Random.Range(-0.5f, 0.5f),
				worldPosition.y + Random.Range(-0.3f, 0.3f), 0f);

			if (isCrit)
			{
				if (!critDamageText || !critDamageText.tmp || !critDamageText.canvasGroup)
					return;

				var group = critDamageText.canvasGroup;
				group.alpha = 1f;
				var animation = AnimateDamageLabel(critDamageText.tmp, critDamageText.transform, position,
					damage, new Color32(255, 235, 4, 255), new Color(1f, 0.5f, 0f), 3f, 2f, 1.5f);
				animation.Insert(0.4f, DOTween.To(() => group.alpha, alpha => group.alpha = alpha, 0f, 0.8f));
				return;
			}

			if (!tmpDamage)
				return;

			var label = tmpDamage.Spawn(Vector3.zero, Quaternion.identity, tmpDamage.transform.parent);
			label.gameObject.SetActive(true);
			var normalAnimation = AnimateDamageLabel(label, label.transform, position, damage,
				Color.white, Color.red, 2f, 1.5f, 1.2f);
			normalAnimation.Insert(0.4f, DOTween.To(() => label.alpha, alpha => label.alpha = alpha, 0f, 0.8f));
			normalAnimation.OnComplete(() => label.Despawn());
		}

		private static Sequence AnimateDamageLabel(TextMeshProUGUI label, Transform root, Vector3 position,
			int damage, Color initialColor, Color flashColor, float scale, float jumpHeight, float duration)
		{
			label.text = damage.ToString();
			label.color = initialColor;
			root.position = position;
			root.localScale = Vector3.one;

			var animation = DOTween.Sequence().SetLink(root.gameObject);
			animation.Append(root.DOJump(position, jumpHeight, 1, duration));
			animation.Insert(0f, DOTween.To(() => label.color, color => label.color = color, flashColor, 0.3f));
			animation.Insert(0f, root.DOScale(scale, 0.3f).SetEase(Ease.OutCubic));
			animation.Insert(0.3f, DOTween.To(() => label.color, color => label.color = color, initialColor, 0.3f));
			return animation;
		}
	}
}
