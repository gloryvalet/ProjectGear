using Data;
using DG.Tweening;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using UnityEngine.UI;

namespace Gear
{
	public class BaseGearsMotionFillAble : BaseGearsMotion
	{
		public Image imgFill;

		public FragmentRecord fragmentRecord;

		private float requirePower;

		private float currentPower;

		private Tween fillTween;

		protected int FragmentBonus => fragmentRecord == null
			? 0 : fragmentRecord.GetCurrentBaseStat(UserData.GetFragmentLevel(fragmentRecord.Id));

		public override void SetUpGears(BaseGearsHolder holder)
		{
			base.SetUpGears(holder);
			requirePower = gearsRecord.FillToActive;
			currentPower = 0f;
			if (imgFill && imgIcon)
			{
				imgFill.sprite = imgIcon.sprite;
				imgFill.SetNativeSize();
				imgFill.fillAmount = 0f;
			}

			var dataManager = GameDataManager.Instance;
			fragmentRecord = dataManager.FragmentData
				? dataManager.GetFragmentRecord(gearsRecord.FragmentId) : null;
		}

		public override void TriggerGears(float addPower)
		{
			base.TriggerGears(addPower);
			FillGear(addPower);
		}

		public void FillGear(float power)
		{
			if (requirePower <= 0f)
				return;

			float totalPower = currentPower + power;
			int activations = (int)(totalPower / requirePower);
			currentPower = totalPower % requirePower;
			fillTween?.Kill();
			if (!imgIcon)
			{
				for (int index = 0; index < activations; index++)
					ActivateWithFeedback();
				return;
			}

			if (activations == 0)
			{
				fillTween = imgIcon.DOFillAmount(currentPower / requirePower, 0.3f).SetLink(imgIcon.gameObject);
				return;
			}

			Sequence sequence = DOTween.Sequence().SetLink(imgIcon.gameObject);
			for (int index = 0; index < activations; index++)
			{
				sequence.Append(imgIcon.DOFillAmount(1f, 0.3f));
				sequence.AppendCallback(() =>
				{
					ActivateWithFeedback();
					imgIcon.fillAmount = 0f;
				});
			}

			if (currentPower > 0f)
				sequence.Append(imgIcon.DOFillAmount(currentPower / requirePower, 0.3f));
			fillTween = sequence;
		}

		private void ActivateWithFeedback()
		{
			ActiveGearsFeature();
			GearsManager.instance?.ChainVisual.Activate(this);
		}

		protected virtual void ActiveGearsFeature()
		{
		}

		public override void DespawnGears()
		{
			fillTween?.Kill();
			base.DespawnGears();
		}
	}
}
