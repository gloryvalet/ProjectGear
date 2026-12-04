using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Manager;
using Other;
using Screens.Common;
using Screens.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class UpgradeScreen : BaseScreen
	{
		public UpgradeItem upgradeItemPrefab;
		public Transform unlockItemContainer;
		public Transform lockItemContainer;
		public Button btnBack;
		public TutUpgrade tutUpgrade;

		private readonly List<UpgradeItem> spawnedItems = new();

		private static bool HasOpenPopup => ScreenManager.Instance.IsPopupOpen<UnlockPopup>() ||
			ScreenManager.Instance.IsPopupOpen<UpgradePopup>();
		private bool openingPopup;

		public override void OpenScreen()
		{
			gameObject.SetActive(true);
			btnBack.onClick.RemoveListener(OnClickBack);
			btnBack.onClick.AddListener(OnClickBack);
			InitItems();
		}

		public override void CloseScreen()
		{
			if (HasOpenPopup)
				return;

			gameObject.SetActive(false);
			foreach (var item in spawnedItems)
			{
				item.gameObject.SetActive(false);
				Destroy(item.gameObject);
			}
			spawnedItems.Clear();
		}

		private void OnClickBack()
		{
			if (!HasOpenPopup && !openingPopup && !GameDataManager.Instance.GameData.IsDoubleClick())
				ScreenManager.Instance.OpenScreen<MainScreen>().Forget();
		}

		private void InitItems()
		{
			upgradeItemPrefab.gameObject.SetActive(false);
			UpgradeItem tutorialTarget = null;
			foreach (var record in GameDataManager.Instance.FragmentData.data.OrderBy(record => record.Order))
			{
				var item = Instantiate(upgradeItemPrefab, unlockItemContainer, false);
				item.gameObject.SetActive(true);
				item.InitItem(record, this);
				spawnedItems.Add(item);
				if (record.Id == "gear_attack_ice_freeze_1")
					tutorialTarget = item;
			}
			RebuildSections();

			bool showTutorial = tutorialTarget && Data.UserData.GetUserLevelOrder() >= 1 &&
				!Data.UserData.IsTutorial("Ice_Tutorial");
			tutUpgrade.gameObject.SetActive(showTutorial);
			if (showTutorial)
				tutUpgrade.InitTut(tutorialTarget);
		}

		internal void OpenUnlock(UpgradeItem item, bool isFromTutorial)
		{
			if (HasOpenPopup || openingPopup)
				return;

			OpenPopup<UnlockPopup, UnlockPopupData>(new UnlockPopupData
			{
				FragmentRecord = item.data.fragmentRecord,
				Icon = item.imgIcon.sprite,
				IsFromTut = isFromTutorial,
				OnUnlock = () =>
				{
					item.Refresh();
					RebuildSections();
				}
			}).Forget();
		}

		internal void RefreshItems()
		{
			foreach (var item in spawnedItems)
				item.Refresh();
			RebuildSections();
		}

		private void RebuildSections()
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)unlockItemContainer);
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)lockItemContainer);
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)unlockItemContainer.parent);
		}

		internal void OpenUpgrade(UpgradeItem item)
		{
			if (HasOpenPopup || openingPopup)
				return;

			OpenPopup<UpgradePopup, UpgradePopupData>(new UpgradePopupData
			{
				FragmentRecord = item.data.fragmentRecord,
				Icon = item.imgIcon.sprite,
				Level = item.data.currentLevel,
				Fragment = item.data.currentFragment,
				OnUpgrade = item.Refresh
			}).Forget();
		}

		private async UniTask OpenPopup<TPopup, TData>(TData data)
			where TPopup : BasePopup, IPopupInitializable<TData>
		{
			openingPopup = true;
			try
			{
				await ScreenManager.Instance.OpenPopup<TPopup, TData>(data);
			}
			finally
			{
				openingPopup = false;
			}
		}
	}
}
