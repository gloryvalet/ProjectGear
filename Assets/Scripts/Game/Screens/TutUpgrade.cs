using System.Collections;
using Data;
using Other;
using UnityEngine;
using UnityEngine.UI;

namespace Screens
{
	public class TutUpgrade : MonoBehaviour
	{
		private UpgradeItem targetItem;

		public Button btnClick;
		public Transform hand;

		public void InitTut(UpgradeItem item)
		{
			btnClick.onClick.RemoveListener(OnClick);
			StartCoroutine(BindPrompt(item));
		}

		private IEnumerator BindPrompt(UpgradeItem item)
		{
			for (int frame = 0; frame < 10; frame++)
				yield return null;
			if (!item)
				yield break;

			targetItem = item;
			btnClick.onClick.AddListener(OnClick);
			btnClick.transform.position = targetItem.transform.position;
			hand.SetParent(transform, true);
		}

		private void OnClick()
		{
			targetItem.OnClickUnlock(true);
			gameObject.SetActive(false);
			UserData.TutorialDone("Ice_Tutorial");
			UserData.Save();
		}
	}
}
