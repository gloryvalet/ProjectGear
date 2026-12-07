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
		internal bool UsesRoundPlate { get; private set; }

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
			ApplyZombieArt(gearsRecord.Id);
			OnGearReady();
		}

		private void ApplyZombieArt(string gearId)
		{
			Sprite round = ZombieBattleArt.RoundGear(gearId);
			Sprite rim = round ? round : ZombieBattleArt.Gear(gearId, rim: true);
			Sprite plate = rim ? rim : ZombieBattleArt.Gear(gearId);
			if (!plate)
				return;

			gearsCount = 8;
			if (round && imgGears && !UsesRoundPlate)
				CreateRoundPlate();
			if (imgGears)
			{
				imgGears.sprite = plate;
				imgGears.preserveAspect = true;
			}
			if (UsesRoundPlate && tmpLevel && gearId.StartsWith("base_gaers_", System.StringComparison.Ordinal))
				StyleTransmissionLevel();
			if (imgIcon)
			{
				imgIcon.sprite = ZombieBattleArt.Glyph(gearId);
				imgIcon.enabled = imgIcon.sprite != null;
				if (imgIcon.sprite)
				{
					imgIcon.SetNativeSize();
					if (UsesRoundPlate)
						CenterRect(imgIcon.rectTransform);
				}
			}
			if (imgLockGears)
			{
				imgLockGears.sprite = plate;
				imgLockGears.preserveAspect = true;
				if (UsesRoundPlate)
					CenterRect(imgLockGears.rectTransform);
			}
		}

		private void StyleTransmissionLevel()
		{
			var rect = tmpLevel.rectTransform;
			if (rect.parent != imgGears.rectTransform)
				rect.SetParent(imgGears.rectTransform, false);
			CenterRect(rect);
			rect.sizeDelta = new Vector2(66f, 46f);
			rect.localRotation = Quaternion.identity;
			rect.localScale = Vector3.one;

			tmpLevel.fontSharedMaterial = tmpLevel.font.material;
			tmpLevel.color = new Color32(45, 63, 83, 255);
			tmpLevel.alignment = TextAlignmentOptions.Center;
			tmpLevel.fontSize = 40f;
			tmpLevel.characterSpacing = 7f;
			tmpLevel.enableWordWrapping = false;
			tmpLevel.raycastTarget = false;
		}

		private void CreateRoundPlate()
		{
			var original = imgGears;
			var node = new GameObject("Concentric gear plate", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			var plate = node.GetComponent<Image>();
			plate.transform.SetParent(transform, false);
			if (baseRotation && baseRotation.parent == transform)
				plate.transform.SetSiblingIndex(baseRotation.GetSiblingIndex() + 1);
			CenterRect(plate.rectTransform);
			plate.rectTransform.sizeDelta = Vector2.one * Mathf.Min(original.rectTransform.rect.width, original.rectTransform.rect.height);
			plate.raycastTarget = original.raycastTarget;
			plate.color = original.color;
			plate.maskable = original.maskable;
			original.enabled = false;
			imgGears = plate;
			UsesRoundPlate = true;
		}

		private static void CenterRect(RectTransform rect)
		{
			rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
			rect.anchoredPosition = Vector2.zero;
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
