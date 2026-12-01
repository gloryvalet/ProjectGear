using UnityEngine;

namespace AttackSystem.Weapons
{
	public class BulletShooterWeapon : BaseWeapon
	{
		protected override Transform FindTargets()
		{
			return gamePlaySessionData?.FindNearestEnemy(transform.position);
		}
	}
}
