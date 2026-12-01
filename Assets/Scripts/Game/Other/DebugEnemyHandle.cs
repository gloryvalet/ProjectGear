using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Other
{
	public class DebugEnemyHandle : MonoBehaviour
	{
		[SerializeField]
		private TMP_Dropdown dropdown;

		[SerializeField]
		private List<string> dropdownOptions;

		private void Awake()
		{
		}

		private void SetupDropdown()
		{
		}

		private void OnDropdownValueChanged(int index)
		{
		}

		private void OnValueChange(string selectedValue)
		{
		}

		public void AddOption(string option)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
