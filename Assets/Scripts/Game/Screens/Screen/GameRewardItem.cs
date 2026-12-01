using Cysharp.Threading.Tasks;
using GoogleSheetData.Scripts.Configuration;
using Other;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class GameRewardItem : MonoBehaviour
	{
		public Image imgIcon;

		public GameObject gearFrame;

		public TextMeshProUGUI tmpAmount;

		private int initializationVersion;

		public void InitItem(RewardRecord record, int multipleValue)
		{
			LoadRecord(record, multipleValue, ++initializationVersion).Forget();
		}

		internal void Recycle()
		{
			initializationVersion++;
			this.Despawn();
		}

		private async UniTask LoadRecord(RewardRecord record, int multipleValue, int version)
		{
			Sprite icon = await AddressableHelper.LoadAsset<Sprite>(record.IconPath);
			if (!this || version != initializationVersion)
				return;

			imgIcon.sprite = icon;
			imgIcon.SetNativeSize();
			tmpAmount.text = record.Amount == 1 ? string.Empty : (record.Amount * multipleValue).ToString();
			gearFrame.SetActive(record.RewardType == "Fragment");
		}
	}
}
