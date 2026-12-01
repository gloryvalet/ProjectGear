using System;
using GoogleSheetData.Scripts.Configuration;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GoogleSheetData.Scripts.LevelDesigner
{
	public class PhasePrefab : MonoBehaviour
	{
		public PhaseRecord phaseRecord;

		public Button btnSelect;

		public TextMeshProUGUI tmpName;

		public Action<PhaseRecord> OnClickPhase;

		private void Start()
		{
		}

		private void OnClickSelect()
		{
		}

		public void SetupPhase(PhaseRecord phaseRecord)
		{
		}
	}
}
