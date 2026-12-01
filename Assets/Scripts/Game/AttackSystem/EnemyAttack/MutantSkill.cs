using AttackSystem.EnemyAttack.Common;
using Manager;
using UnityEngine;

namespace AttackSystem.EnemyAttack
{
	public class MutantSkill : ActiveByMoveSkill
	{
		public Sprite[] icons;

		public SpriteRenderer imgIcon;

		private int currentDamageElement;

		public override void CastSkill()
		{
			base.CastSkill();
			int choice;
			if (currentDamageElement is >= 1 and <= 4)
			{
				choice = Random.Range(1, 4);
				if (choice >= currentDamageElement)
					choice++;
			}
			else
			{
				choice = Random.Range(1, 5);
			}

			currentDamageElement = choice;
			enemyManager?.AddImmuneElement(transform.parent, (DamageElement)choice);
			if (imgIcon && icons != null && choice <= icons.Length)
				imgIcon.sprite = icons[choice - 1];
		}
	}
}
