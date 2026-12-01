using System;
using GoogleSheetData.Scripts.Configuration;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Other
{
	public class LevelItemUI : MonoBehaviour
	{
		public LevelRecord levelRecord;

		public Button btnClick;

		public TextMeshProUGUI tmpLevelName;

		public Action<LevelRecord> onClickLevel;

		private void Start()
		{
			btnClick.onClick.AddListener(() => onClickLevel?.Invoke(levelRecord));
		}

		public void InitLevel(LevelRecord levelRecord)
		{
			this.levelRecord = levelRecord;
			tmpLevelName.text = levelRecord.Id;
		}
	}
}
