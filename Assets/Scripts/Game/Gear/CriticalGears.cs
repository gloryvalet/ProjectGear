namespace Gear
{
	public class CriticalGears : BaseGearsMotionPassive
	{
		public int amount;

		protected override void AddPassive()
		{
			CurrentStats.CriticalRateBuff += amount + FragmentBonus;
		}

		protected override void RemovePassive()
		{
			CurrentStats.CriticalRateBuff -= amount + FragmentBonus;
		}
	}
}
