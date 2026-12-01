using UnityEngine;

namespace AttackSystem.Weapons
{
	public class RocketLauncherWeapon : BaseWeapon
	{
		protected override Transform FindTargets()
		{
			return gamePlaySessionData?.FindNearestEnemy(transform.position);
		}
	}
}
