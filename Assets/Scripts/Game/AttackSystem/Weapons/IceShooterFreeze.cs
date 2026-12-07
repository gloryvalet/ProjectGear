using UnityEngine;

namespace AttackSystem.Weapons
{
	public class IceShooterFreeze : BaseWeapon
	{
		private Transform queuedTarget;

		protected override Transform FindAimTarget()
		{
			var selected = gamePlaySessionData?.currentTarget;
			if (selected && selected.gameObject.activeInHierarchy)
				return selected;

			if (!queuedTarget || !queuedTarget.gameObject.activeInHierarchy ||
				gamePlaySessionData?.enemiesCenters?.Contains(queuedTarget) != true)
				queuedTarget = gamePlaySessionData?.FindRandomEnemy();
			return queuedTarget;
		}

		protected override Transform FindTargets()
		{
			Transform target = FindAimTarget();
			queuedTarget = null;
			return target;
		}
	}
}
