using System.Collections.Generic;
using Manager;
using Screens.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class DailyTaskPopup : BasePopup, IPopupInitializable<DailyTaskPopupData>
	{
		public Button btnClose;
		public DailyTaskItem itemPrefab;
		public Transform parent;

		private readonly List<DailyTaskItem> items = new();
		private DailyTaskPopupData data;
		private ScrollRect scroll;
		private float scrollPosition = 1f;

		protected override void Initialize()
		{
			base.Initialize();
			btnClose.onClick.RemoveListener(CloseScreen);
			btnClose.onClick.AddListener(CloseScreen);
		}

		public override void CloseScreen()
		{
			if (scroll.enabled)
				scrollPosition = scroll.verticalNormalizedPosition;
			data?.OnClickClose?.Invoke();
			base.CloseScreen();
		}

		public void Init(DailyTaskPopupData data)
		{
			this.data = data;
		}

		public override void OpenScreen()
		{
			EnsureInitialized();
			scroll = parent.GetComponentInParent<ScrollRect>(includeInactive: true);
			if (gameObject.activeSelf && scroll.enabled && items.Count > 0)
				scrollPosition = scroll.verticalNormalizedPosition;
			scroll.enabled = false;
			AnimateOpen(() =>
			{
				scroll.enabled = true;
				Canvas.ForceUpdateCanvases();
				scroll.StopMovement();
				scroll.verticalNormalizedPosition = scrollPosition;
			});
			InitItems();
		}

		private void InitItems()
		{
			foreach (var item in items)
			{
				item.gameObject.SetActive(false);
				Destroy(item.gameObject);
			}
			items.Clear();
			itemPrefab.gameObject.SetActive(false);

			foreach (var record in GameDataManager.Instance.dailyTaskData.data)
			{
				var item = Instantiate(itemPrefab, parent, false);
				item.InitData(record);
				item.GoToTask = GoToTask;
				item.gameObject.SetActive(true);
				items.Add(item);
			}

			foreach (var item in items)
			{
				if (item.state == DailyTaskState.Completed)
					item.transform.SetAsFirstSibling();
				else if (item.state == DailyTaskState.Claimed)
					item.transform.SetAsLastSibling();
			}
		}

		private void GoToTask(string questType)
		{
			if (GameDataManager.Instance.GameData.IsDoubleClick())
				return;

			CloseScreen();
			data?.OnClickGo?.Invoke(questType);
		}
	}
}
