using System.Collections.Generic;
using UnityEngine;

namespace Other
{
	public class CheatHandle : MonoSingleton<CheatHandle>
	{
		[Header("Cài đặt Cheat")]
		public int requiredTapCount;

		public float maxTimeBetweenTaps;

		public KeyCode universalCheatKey;

		private int currentTapCount;

		private float lastTapTime;

		private bool isWaitingForNextTap;

		private List<string> gearList;

		private void Update()
		{
		}

		private void HandleTripleFingerTap()
		{
		}

		private void OnSequenceComplete()
		{
		}

		private void ActivateDebugMode()
		{
		}

		private void Reset()
		{
		}

		private void Log(string msg)
		{
		}
	}
}
