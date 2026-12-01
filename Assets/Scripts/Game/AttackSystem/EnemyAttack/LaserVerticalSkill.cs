namespace AttackSystem.EnemyAttack
{
	public class LaserVerticalSkill : LaserSkill
	{
		public override void CastSkill()
		{
			CastLaser(LaserSkillType.Vertical);
		}
	}
}
