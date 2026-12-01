using Enums;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Gear
{
	public class BaseGearsHolder : MonoBehaviour
	{
		public BaseGears gears;

		public Transform gearsHolder;

		public Image imgHighlightGears;

		public Image imgHighlightIcon;

		public Image imgPlusIcon;

		public Material outlineMat;

		public GearsType gearType;

		public bool IsAddGear => gears != null;

		private void Start()
		{
			UnHighlightGear();
		}

		public virtual void AddGear(BaseGears gear)
		{
			gears = gear;
			gear.transform.SetParent(gearsHolder ? gearsHolder : transform, false);
			gear.transform.localPosition = Vector3.zero;
			gear.SetUpGears(this);
			GamePlayManager.Instance?.gamePlayUIView?.UpdateTmpPower();
		}

		public virtual void RemoveGear(BaseGears gear)
		{
			if (gears != gear)
				return;

			gears = null;
			if (gear && gear.currentHolder == this)
				gear.currentHolder = null;
		}

		public virtual void RemoveGear()
		{
			RemoveGear(gears);
		}

		public void AddGearToRotateSystem(BaseGearsHolder founder)
		{
			gears.rotateDirection = founder.gears.rotateDirection == RotateDirection.Clockwise
				? RotateDirection.CounterClockwise : RotateDirection.Clockwise;
		}

		public virtual void HighlightGearOld(BaseGears gear)
		{
		}

		public void HighlightGear(BaseGears gear)
		{
			if (!gears || gears == gear)
			{
				if (imgHighlightIcon)
					imgHighlightIcon.gameObject.SetActive(false);
				if (imgHighlightGears)
					imgHighlightGears.gameObject.SetActive(true);
			}
			else if (CanMergeWith(gear))
			{
				if (gears.imgGears)
					gears.imgGears.material = outlineMat;
				if (imgPlusIcon)
					imgPlusIcon.gameObject.SetActive(true);
			}
			else
			{
				UnHighlightGear();
			}
		}

		public void UnHighlightGear()
		{
			if (gears && gears.imgGears)
				gears.imgGears.material = null;
			if (imgPlusIcon)
				imgPlusIcon.gameObject.SetActive(false);
			if (imgHighlightIcon)
				imgHighlightIcon.gameObject.SetActive(false);
			if (imgHighlightGears)
				imgHighlightGears.gameObject.SetActive(false);
		}

		internal bool CanMergeWith(BaseGears other)
		{
			return gears && other && gears != other && other.gearsRecord != null &&
				gears.gearsRecord?.Id == other.gearsRecord.Id && !string.IsNullOrEmpty(other.gearsRecord.MergeId);
		}

		public BaseGears GetGear()
		{
			return gears;
		}
	}
}
