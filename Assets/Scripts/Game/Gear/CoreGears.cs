using System.Collections.Generic;
using Enums;
using Manager;
using UnityEngine;
using Spine.Unity;
using UnityEngine.Events;

namespace Gear
{
	public class CoreGears : BaseGearsMotion
	{
		public UnityAction<CoreGears, Direction> OnCoreGearsActive;

		private GearsManager gearsManager;

		private bool isActivated;

		public float triggerThreshold;

		public List<float> targetAngles;

		private List<float> normalizedAngles;

		public SkeletonGraphic capyAnim;

		private int lastTriggeredIndex;

		internal override void PrepareDragPose()
		{
			transform.SetAsLastSibling();
			isActivated = false;
			if (rotateIcon)
				rotateIcon.rotation = Quaternion.identity;
			if (capyAnim)
				capyAnim.timeScale = 0f;
		}

		internal override void FinishDragPose()
		{
			if (capyAnim)
				capyAnim.timeScale = 1f;
			isActivated = currentHolder != null;
		}

		protected override void OnGearReady()
		{
			if (ZombieBattleArt.Gear(gearsRecord?.Id))
			{
				if (capyAnim)
					capyAnim.gameObject.SetActive(false);
				if (imgIcon && imgIcon.sprite)
					imgIcon.gameObject.SetActive(true);
			}
			normalizedAngles = new List<float>();
			if (targetAngles != null)
			{
				foreach (float angle in targetAngles)
					normalizedAngles.Add(Mathf.Repeat(angle, 360f));
			}
			lastTriggeredIndex = -1;
		}

		public override void SetUpGears(BaseGearsHolder holder)
		{
			if (currentHolder && currentHolder != holder)
				currentHolder.RemoveGear(this);

			currentHolder = holder;
			gamePlaySessionData = GameDataManager.Instance.GamePlaySessionData ?? gamePlaySessionData;
			gearsManager = GearsManager.instance;
			isActivated = holder != null;
			if (isActivated && gearsManager)
				gearsManager.AddCoreGear(this);
			if (normalizedAngles == null)
				OnGearReady();
		}

		protected override void OnDropSuccess(BaseGearsHolder holder)
		{
			if (!gearsManager)
				return;

			gearsManager.RemoveCoreGear(this);
			gearsManager.AddCoreGear(this);
		}

		public override void Tick()
		{
			bool isBattling = gamePlaySessionData?.isBattle == true && !gamePlaySessionData.isDead;
			if (capyAnim)
				capyAnim.timeScale = isBattling ? 1f : 0f;

			if (isBattling && isActivated)
				UpdateRotation();
		}

		private void UpdateRotation()
		{
			float duration = gamePlaySessionData.CoreGearDuration;
			if (!rotateIcon || duration <= 0f)
				return;

			rotateIcon.Rotate(0f, 0f, -360f / duration * Time.deltaTime, Space.Self);
			float currentAngle = rotateIcon.eulerAngles.z;
			for (int index = 0; index < normalizedAngles.Count; index++)
			{
				float targetAngle = normalizedAngles[index];
				if (Mathf.Abs(currentAngle - targetAngle) > triggerThreshold)
					continue;

				if (index != lastTriggeredIndex)
				{
					lastTriggeredIndex = index;
					OnCoreGearsActive?.Invoke(this, GetNearestDirection(targetAngle));
				}
				return;
			}
			lastTriggeredIndex = -1;
		}

		private Direction GetNearestDirection(float angle)
		{
			float best = Mathf.Abs(Mathf.DeltaAngle(angle, 0f));
			Direction direction = Direction.Top;
			float left = Mathf.Abs(Mathf.DeltaAngle(angle, 90f));
			float bottom = Mathf.Abs(Mathf.DeltaAngle(angle, 180f));
			float right = Mathf.Abs(Mathf.DeltaAngle(angle, 270f));
			if (right <= best)
			{
				best = right;
				direction = Direction.Right;
			}
			if (left < best)
			{
				best = left;
				direction = Direction.Left;
			}
			return bottom < best ? Direction.Bottom : direction;
		}

		public override void DespawnGears()
		{
			isActivated = false;
			if (gearsManager)
				gearsManager.RemoveCoreGear(this);
			base.DespawnGears();
		}
	}
}
