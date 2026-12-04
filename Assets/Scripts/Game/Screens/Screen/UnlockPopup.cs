using Data;
using Manager;
using Screens.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class UnlockPopup : BasePopup, IPopupInitializable<UnlockPopupData>
	{
		public TextMeshProUGUI tmpName;

		public TextMeshProUGUI tmpDescription;

		public TextMeshProUGUI tmpLocking;

		public Image imgIcon;

		public Button btnUnlock;

		public Button btnClose;

		public GameObject lockButton;

		public Canvas canvas;

		private UnlockPopupData data;

		public GameObject hand;

		public override void OpenScreen()
		{
			EnsureInitialized();
			gameObject.SetActive(true);
		}

		public override void CloseScreen()
		{
			gameObject.SetActive(false);
		}

		protected override void Initialize()
		{
			base.Initialize();
			btnUnlock.onClick.RemoveListener(OnClickUnlock);
			btnUnlock.onClick.AddListener(OnClickUnlock);
			btnClose.onClick.RemoveListener(OnClickClose);
			btnClose.onClick.AddListener(OnClickClose);
		}

		private void OnClickUnlock()
		{
			var record = data.FragmentRecord;
			if (!gameObject.activeSelf || GameDataManager.Instance.GameData.IsDoubleClick() || UserData.IsItemUnlocked(record.Id) ||
				UserData.GetFragment(record.Id) < record.UnlockRequirement)
				return;

			UserData.UnlockItem(record.Id);
			UserData.PayFragment(record.Id, record.UnlockRequirement);
			hand.SetActive(false);
			data.OnUnlock?.Invoke();
			CloseScreen();
		}

		private void OnClickClose()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				CloseScreen();
		}

		public void Init(UnlockPopupData data)
		{
			this.data = data;
			hand.SetActive(data.IsFromTut);
			var record = data.FragmentRecord;
			tmpName.text = record.Name;
			tmpDescription.text = record.Description;
			imgIcon.sprite = data.Icon;
			imgIcon.SetNativeSize();
			RefreshFragmentBalance();
		}

		internal void RefreshFragmentBalance()
		{
			var record = data.FragmentRecord;
			int count = UserData.GetFragment(record.Id);
			bool canUnlock = count >= record.UnlockRequirement;
			tmpLocking.text = canUnlock ? string.Empty : $"{count}/{record.UnlockRequirement}";
			lockButton.SetActive(!canUnlock);
		}
	}
}
