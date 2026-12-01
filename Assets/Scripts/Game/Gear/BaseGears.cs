using Enums;
using Manager;
using GoogleSheetData.Scripts.Configuration;
using Other;
using Plugins.Tick;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gear
{
	public class BaseGears : MonoBehaviour, ITickable, IFixedTickable
	{
		public GearsRecord gearsRecord;

		public RectTransform baseRotation;

		public RectTransform rotateIcon;

		public Image imgIcon;

		public Image imgLockGears;

		public Image imgGears;

		public TextMeshProUGUI tmpLevel;

		public int gearsCount;

		public float rotateThreshold;

		private GearsType gearType;

		public RotateDirection rotateDirection;

		public BaseGearsHolder currentHolder;

		[SerializeField]
		private float rotateDuration;

		private float startZ;

		private float targetZ;

		private float elapsed;

		private bool isRotating;

		private GameManager tickManager;

		private float baseRotateThreshold => 0f;

		private void OnEnable()
		{
			tickManager = GameManager.Instance;
			tickManager.AddTick(this);
		}

		private void OnDisable()
		{
			tickManager?.RemoveTick(this);
		}

		public virtual void SetUpGears(BaseGearsHolder holder)
		{
			if (currentHolder && currentHolder != holder)
				currentHolder.RemoveGear(this);
			currentHolder = holder;

			if (imgIcon)
				imgIcon.SetNativeSize();
			if (holder)
			{
				gearType = holder.gearType;
				float angle = gearType == GearsType.Odd && gearsCount > 0 ? 360f / (2f * gearsCount) : 0f;
				if (baseRotation)
					baseRotation.localRotation = Quaternion.Euler(0f, 0f, angle);
			}
		}

		public void ShowGears()
		{
		}

		public void HideGears()
		{
		}

		private float FindRotateDirection()
		{
			return rotateDirection == RotateDirection.Clockwise ? -1f : 1f;
		}

		protected void DeActiveGears()
		{
		}

		public virtual void TriggerGears(float addPower)
		{
			RotationGears();
		}

		private void RotationGears()
		{
			if (!rotateIcon)
				return;

			startZ = rotateIcon.localEulerAngles.z;
			if (startZ > 180f)
				startZ -= 360f;
			targetZ = startZ + rotateThreshold * FindRotateDirection();
			elapsed = 0f;
			isRotating = true;
		}

		private void UpdateRotation()
		{
			if (!isRotating || !rotateIcon)
				return;

			elapsed += Time.fixedDeltaTime;
			float progress = rotateDuration > 0f ? Mathf.Clamp01(elapsed / rotateDuration) : 1f;
			rotateIcon.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(startZ, targetZ, progress));
			if (progress >= 1f)
				isRotating = false;
		}

		public void InitGearsData(GearsRecord gearsRecord)
		{
			this.gearsRecord = gearsRecord;
			if (tmpLevel)
				tmpLevel.text = gearsRecord.Level.ToRoman();
			OnGearReady();
		}

		protected virtual void OnGearReady()
		{
		}

		public virtual void Tick()
		{
		}

		public virtual void DespawnGears()
		{
			isRotating = false;
			if (rotateIcon)
				rotateIcon.localRotation = Quaternion.identity;
			gearsRecord = null;
			currentHolder = null;
			gameObject.Despawn();
		}

		public void FixedTick()
		{
			UpdateRotation();
		}
	}
}
