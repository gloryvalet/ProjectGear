using UnityEngine;

namespace AttackSystem.Weapons
{
	public class LightningShooter : BaseWeapon
	{
		protected override Transform FindTargets()
		{
			return gamePlaySessionData?.FindWeakestEnemy();
		}
	}
}
