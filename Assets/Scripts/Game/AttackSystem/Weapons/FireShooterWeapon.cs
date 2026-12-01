using UnityEngine;

namespace AttackSystem.Weapons
{
	public class FireShooterWeapon : BaseWeapon
	{
		protected override Transform FindTargets()
		{
			return gamePlaySessionData?.FindNearestEnemy(transform.position);
		}
	}
}
