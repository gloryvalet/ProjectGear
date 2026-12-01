using System;
using GoogleSheetData.Scripts.Configuration;
using UnityEngine;

namespace Screens.Screen
{
	public class UnlockPopupData
	{
		public FragmentRecord FragmentRecord;

		public Sprite Icon;

		public Action OnUnlock;

		public bool IsFromTut;
	}
}
