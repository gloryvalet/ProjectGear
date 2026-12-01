using UnityEngine;

namespace AttackSystem.Weapons
{
	public class IceShooterFreeze : BaseWeapon
	{
		protected override Transform FindTargets()
		{
			return gamePlaySessionData?.FindRandomEnemy();
		}
	}
}
