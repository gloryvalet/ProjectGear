using System;
using GoogleSheetData.Scripts.Configuration;
using UnityEngine;

namespace Screens.Screen
{
	public class UpgradePopupData
	{
		public FragmentRecord FragmentRecord;

		public Sprite Icon;

		public int Level;

		public int Fragment;

		public Action OnUpgrade;
	}
}
