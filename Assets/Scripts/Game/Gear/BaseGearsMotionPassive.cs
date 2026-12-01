using Data;
using GoogleSheetData.Scripts.Configuration;
using Manager;

namespace Gear
{
	public class BaseGearsMotionPassive : BaseGearsMotion
	{
		public FragmentRecord fragmentRecord;

		private bool isAddPassive;

		protected BuffStats CurrentStats => GameDataManager.Instance.GamePlaySessionData?.buffStats;

		protected int FragmentBonus => fragmentRecord == null
			? 0 : fragmentRecord.GetCurrentBaseStat(UserData.GetFragmentLevel(fragmentRecord.Id));

		public override void SetUpGears(BaseGearsHolder holder)
		{
			base.SetUpGears(holder);
			var manager = GameDataManager.Instance;
			fragmentRecord = manager.FragmentData && gearsRecord != null
				? manager.GetFragmentRecord(gearsRecord.FragmentId) : null;
		}

		protected override void OnDropSuccess(BaseGearsHolder holder)
		{
			if (isAddPassive || CurrentStats == null)
				return;

			AddPassive();
			isAddPassive = true;
		}

		protected override void SellGears()
		{
			base.SellGears();
			if (CurrentStats != null)
				RemovePassive();
			isAddPassive = false;
		}

		protected virtual void AddPassive()
		{
		}

		protected virtual void RemovePassive()
		{
		}
	}
}
