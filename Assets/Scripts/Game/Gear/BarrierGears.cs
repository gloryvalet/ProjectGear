using Manager;

namespace Gear
{
	public class BarrierGears : BaseGearsMotionFillAble
	{
		public int amount;

		protected override void ActiveGearsFeature()
		{
			GamePlayManager.Instance?.AddShield(amount + FragmentBonus);
		}
	}
}
