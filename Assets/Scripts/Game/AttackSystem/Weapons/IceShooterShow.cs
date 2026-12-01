using UnityEngine;

namespace AttackSystem.Weapons
{
	public class IceShooterShow : BaseWeapon
	{
		protected override Transform FindTargets()
		{
			return gamePlaySessionData?.FindStrongestEnemy();
		}
	}
}
