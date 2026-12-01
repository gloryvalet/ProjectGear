using System;
using Manager;

namespace Data
{
	[Serializable]
	public class BuffStats
	{
		public float PowerBuff;

		public float IceBuff;

		public float FireBuff;

		public float ThunderBuff;

		public float EnemyMoveDebuff;

		public float CoreGearSpeedReduction;

		public int CriticalRateBuff;

		public float GetElementBuff(DamageElement element)
		{
			return element switch
			{
				DamageElement.Power => PowerBuff,
				DamageElement.Ice => IceBuff,
				DamageElement.Fire => FireBuff,
				DamageElement.Thunder => ThunderBuff,
				_ => 0f
			};
		}
	}
}
