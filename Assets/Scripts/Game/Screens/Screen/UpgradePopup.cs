using Data;
using Manager;
using Screens.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class UpgradePopup : BasePopup, IPopupInitializable<UpgradePopupData>
	{
		public TextMeshProUGUI tmpName;

		public TextMeshProUGUI tmpDescription;

		public TextMeshProUGUI tmpMax;

		public Image imgIcon;

		public Button btnUpgrade;

		public Button btnClose;

		public GameObject lockButton;

		private UpgradePopupData data;

		public UpgradeConsumeItem fragmentConsume;

		public UpgradeConsumeItem diamondConsume;

		public UpgradeStatItem statItemPrefab;

		public Color tmpNormalColor;

		public Color tmpDisabledColor;

		private int requireFragment;

		private int currentDiamond;

		private int requireDiamond;

		private bool isMax;

		protected override void Initialize()
		{
			base.Initialize();
			btnUpgrade.onClick.RemoveListener(OnClickUpgrade);
			btnUpgrade.onClick.AddListener(OnClickUpgrade);
			btnClose.onClick.RemoveListener(OnClickClose);
			btnClose.onClick.AddListener(OnClickClose);
		}

		public override void OpenScreen()
		{
			EnsureInitialized();
			base.OpenScreen();
		}

		public void Init(UpgradePopupData data)
		{
			this.data = data;
			InitData();
		}

		private void OnClickUpgrade()
		{
			var manager = GameDataManager.Instance;
			if (manager.GameData.IsDoubleClick())
				return;

			if (isMax || data.Fragment < requireFragment || currentDiamond < requireDiamond)
				return;

			var record = data.FragmentRecord;
			UserData.PayFragment(record.Id, requireFragment);
			UserData.PayCurrency(requireDiamond, "Diamond");
			UserData.AddFragmentLevel(record.Id, 1, record.MaxLevel);
			data.Level = UserData.GetFragmentLevel(record.Id);
			data.OnUpgrade?.Invoke();
			RefreshFragmentBalance();
			manager.GameData.UpgradeCount++;
		}

		private void OnClickClose()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				CloseScreen();
		}

		internal void RefreshFragmentBalance()
		{
			data.Fragment = UserData.GetFragment(data.FragmentRecord.Id);
			InitData();
		}

		private void InitData()
		{
			var record = data.FragmentRecord;
			tmpName.text = record.Name;
			tmpDescription.text = record.Description;
			imgIcon.sprite = data.Icon;
			imgIcon.SetNativeSize();
			isMax = data.Level >= record.MaxLevel;
			InitStats();
			tmpMax.gameObject.SetActive(isMax);
			fragmentConsume.gameObject.SetActive(!isMax);
			diamondConsume.gameObject.SetActive(!isMax);
			if (isMax)
			{
				lockButton.SetActive(true);
				return;
			}

			requireFragment = record.GetRequireFragment(data.Level);
			currentDiamond = UserData.GetCurrency("Diamond");
			requireDiamond = record.GetRequiredDiamond(data.Level);
			fragmentConsume.imgIcon.sprite = data.Icon;
			fragmentConsume.imgIcon.SetNativeSize();
			fragmentConsume.tmpAmount.text = $"{data.Fragment}/{requireFragment}";
			fragmentConsume.tmpAmount.color = data.Fragment >= requireFragment ? tmpNormalColor : tmpDisabledColor;
			diamondConsume.tmpAmount.text = $"{currentDiamond}/{requireDiamond}";
			diamondConsume.tmpAmount.color = currentDiamond >= requireDiamond ? tmpNormalColor : tmpDisabledColor;
			lockButton.SetActive(data.Fragment < requireFragment || currentDiamond < requireDiamond);
		}

		private void InitStats()
		{
			var record = data.FragmentRecord;
			int current = record.GetCurrentBaseStat(data.Level);
			statItemPrefab.tmpName.text = record.BaseStatName;
			statItemPrefab.tmpCurrentValue.text = current.ToString();
			statItemPrefab.tmpAddedValue.text = isMax ? string.Empty : $"+{record.GetCurrentBaseStat(data.Level + 1) - current}";
		}
	}
}
