using GoogleSheetData.Scripts.Configuration;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Other
{
	public class MainLevelUIItem : MonoBehaviour
	{
		public Image imgIcon;

		public TextMeshProUGUI tmpText;

		public void Setup(LevelRecord levelRecord)
		{
			if (tmpText)
				tmpText.text = levelRecord.Order.ToString();
		}
	}
}
