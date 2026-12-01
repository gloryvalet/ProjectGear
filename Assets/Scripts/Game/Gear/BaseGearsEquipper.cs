using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Gear
{
	public class BaseGearsEquipper : BaseGearsHolder
	{
		private const float ChargeDuration = 0.3f;

		public Image imgIcon;

		public Image iconFrame;

		public Image hideIcon;

		private float requirePower;

		private float currentPower;

		private Tween fillTween;

		public Transform shotPosition;

		public override void AddGear(BaseGears gear)
		{
			base.AddGear(gear);
			if (imgIcon && gear.imgIcon)
			{
				imgIcon.sprite = gear.imgIcon.sprite;
				imgIcon.SetNativeSize();
			}

			if (hideIcon)
			{
				hideIcon.sprite = gear.imgIcon ? gear.imgIcon.sprite : null;
				hideIcon.SetNativeSize();
			}
			if (iconFrame)
				iconFrame.gameObject.SetActive(true);
			requirePower = gear.gearsRecord?.FillToActive ?? 0f;
			currentPower = 0f;
			if (imgIcon)
				imgIcon.fillAmount = 0f;
		}

		public override void RemoveGear(BaseGears gear)
		{
			if (gears != gear)
				return;

			base.RemoveGear(gear);
			if (imgIcon)
				imgIcon.sprite = null;
			if (hideIcon)
				hideIcon.sprite = null;
			if (iconFrame)
				iconFrame.gameObject.SetActive(false);
			requirePower = 0f;
		}

		public void FillGear(float power)
		{
			if (!(gears is BaseGearAttack attack) || requirePower <= 0f || power <= 0f)
				return;

			if (imgIcon && imgIcon.fillAmount >= 0.95f)
			{
				if (attack.CallShot(shotPosition))
				{
					imgIcon.fillAmount = 0f;
					currentPower = 0f;
				}
				return;
			}

			float total = currentPower + power;
			int shots = (int)(total / requirePower);
			float remainingPower = total % requirePower;
			fillTween?.Kill();
			if (!imgIcon)
			{
				if (shots == 0)
					currentPower = total;
				else if (attack.CallShot(shotPosition))
					currentPower = 0f;
				return;
			}

			if (shots == 0)
			{
				currentPower = total;
				fillTween = imgIcon.DOFillAmount(currentPower / requirePower, ChargeDuration).SetLink(imgIcon.gameObject);
				return;
			}

			FireAfterCharge(shots, remainingPower).Forget();
		}

		private async UniTask FireAfterCharge(int charges, float remainingPower)
		{
			var sequence = DOTween.Sequence().SetLink(imgIcon.gameObject);
			for (int index = 0; index < charges; index++)
			{
				sequence.Append(imgIcon.DOFillAmount(1f, ChargeDuration));
				await UniTask.WaitForSeconds(ChargeDuration);
				if (!this || !imgIcon)
					return;
				if (gears is BaseGearAttack attack)
				{
					if (attack.CallShot(shotPosition))
					{
						imgIcon.fillAmount = 0f;
						currentPower = 0f;
					}
					return;
				}
				imgIcon.fillAmount = 0f;
			}

			currentPower = remainingPower;
			if (remainingPower > 0f && requirePower > 0f)
				sequence.Append(imgIcon.DOFillAmount(remainingPower / requirePower, ChargeDuration));
			fillTween = sequence;
		}
	}
}
