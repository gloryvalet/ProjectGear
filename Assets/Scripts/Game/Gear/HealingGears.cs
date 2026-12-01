using Manager;

namespace Gear
{
	public class HealingGears : BaseGearsMotionFillAble
	{
		public int healthAmount;

		protected override void ActiveGearsFeature()
		{
			healthAmount += FragmentBonus;
			GamePlayManager.Instance?.Health(healthAmount);
		}
	}
}
