using Cysharp.Threading.Tasks;
using Manager;
using UnityEngine;

namespace Gear
{
	public class OverclockGears : BaseGearsMotionFillAble
	{
		public float amount;

		private const float MaximumSpeedReduction = 2f;
		private const float EffectDuration = 5f;

		protected override async void ActiveGearsFeature()
		{
			var stats = GameDataManager.Instance.GamePlaySessionData?.buffStats;
			if (stats == null)
				return;

			float previous = stats.CoreGearSpeedReduction;
			float available = Mathf.Max(0f, MaximumSpeedReduction - previous);
			float requested = Mathf.Min(amount, available) + FragmentBonus;
			float reduction = Mathf.Min(MaximumSpeedReduction, previous + requested);
			float contribution = reduction - previous;
			stats.CoreGearSpeedReduction = reduction;

			bool canceled = await UniTask.WaitForSeconds(EffectDuration, cancellationToken: destroyCancellationToken).SuppressCancellationThrow();
			if (!canceled)
				stats.CoreGearSpeedReduction = Mathf.Max(0f, stats.CoreGearSpeedReduction - contribution);
		}
	}
}
