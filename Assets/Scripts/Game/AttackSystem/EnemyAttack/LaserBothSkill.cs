namespace AttackSystem.EnemyAttack
{
	public class LaserBothSkill : LaserSkill
	{
		public override void CastSkill()
		{
			CastLaser(LaserSkillType.Both);
		}
	}
}
