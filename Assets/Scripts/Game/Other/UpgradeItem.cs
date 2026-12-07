using Cysharp.Threading.Tasks;
using Data;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using Screens.Screen;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Other
{
	public class UpgradeItem : MonoBehaviour
	{
		public TextMeshProUGUI tmpName;

		public TextMeshProUGUI tmpFragment;

		public TextMeshProUGUI tmpLevel;

		public TextMeshProUGUI tmpUnlockHint;

		public Image imgIcon;

		public Image imgFill;

		public Image iconNoti;

		public Image imgFillUnlock;

		public Image iconLockNoti;

		public GameObject lockObj;

		public GameObject progressObj;

		public GameObject maxLevelObj;

		public UpgradeItemData data;

		public Button btnUpgrade;

		public Button btnUnlock;

		public Color colorFullFill;

		public Color colorNormalFill;

		private UpgradeScreen screen;

		internal void InitItem(FragmentRecord record, UpgradeScreen screen)
		{
			this.screen = screen;
			data = new UpgradeItemData
			{
				fragmentRecord = record,
				lockParent = screen.lockItemContainer,
				unlockParent = screen.unlockItemContainer
			};
			tmpName.text = record.Name;
			btnUnlock.onClick.AddListener(OnClickUnlock);
			btnUpgrade.onClick.AddListener(OnClickUpgrade);
			Refresh();
			LoadIcon(record).Forget();
		}

		private async UniTask LoadIcon(FragmentRecord record)
		{
			Sprite icon = ZombieBattleArt.Glyph(record.Id);
			if (!icon)
				icon = await AddressableHelper.LoadAsset<Sprite>(record.IconPath);
			if (!this || !gameObject.activeSelf || !icon)
				return;

			imgIcon.sprite = icon;
			imgIcon.SetNativeSize();
		}

		internal void Refresh()
		{
			var record = data.fragmentRecord;
			data.currentFragment = UserData.GetFragment(record.Id);
			data.currentLevel = UserData.GetFragmentLevel(record.Id);
			data.fragmentState = MyExtensions.FindFragmentState(record, data.currentLevel);
			bool locked = data.fragmentState == FragmentState.Lock;
			bool inProgress = data.fragmentState == FragmentState.Progress;
			lockObj.SetActive(locked);
			progressObj.SetActive(inProgress);
			maxLevelObj.SetActive(data.fragmentState == FragmentState.MaxLevel);
			Transform parent = locked ? data.lockParent : data.unlockParent;
			if (transform.parent != parent)
				transform.SetParent(parent, false);

			if (locked)
			{
				int required = record.UnlockRequirement;
				bool ready = data.currentFragment >= required;
				tmpUnlockHint.text = $"{data.currentFragment}/{required}";
				imgFillUnlock.fillAmount = required == 0 ? 1f : (float)data.currentFragment / required;
				imgFillUnlock.color = ready ? colorFullFill : colorNormalFill;
				iconLockNoti.gameObject.SetActive(ready);
			}
			else if (inProgress)
			{
				int required = record.GetRequireFragment(data.currentLevel);
				tmpLevel.text = data.currentLevel.ToString();
				tmpFragment.text = $"{data.currentFragment}/{required}";
				imgFill.fillAmount = required == 0 ? 1f : (float)data.currentFragment / required;
				bool ready = data.currentFragment >= required;
				imgFill.color = ready ? colorFullFill : colorNormalFill;
				iconNoti.gameObject.SetActive(ready);
			}
		}

		public void OnClickUnlock(bool isFromTutorial)
		{
			screen.OpenUnlock(this, isFromTutorial);
		}

		public void OnClickUnlock()
		{
			OnClickUnlock(false);
		}

		private void OnClickUpgrade()
		{
			screen.OpenUpgrade(this);
		}
	}
}
