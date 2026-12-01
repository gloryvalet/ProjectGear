using System;
using GoogleSheetData.Scripts.Configuration;
using UnityEngine;

namespace Other
{
	[Serializable]
	public class UpgradeItemData
	{
		public FragmentRecord fragmentRecord;

		public int currentFragment;

		public int currentLevel;

		public FragmentState fragmentState;

		public Transform lockParent;

		public Transform unlockParent;
	}
}
