namespace Gear
{
	public class TimeGears : BaseGearsMotionPassive
	{
		public float amount;

		protected override void AddPassive()
		{
			amount += FragmentBonus;
			CurrentStats.EnemyMoveDebuff += amount;
		}

		protected override void RemovePassive()
		{
			CurrentStats.EnemyMoveDebuff -= amount;
		}
	}
}
