namespace AttackSystem.EnemyAttack
{
	public class LaserHorizontalSkill : LaserSkill
	{
		public override void CastSkill()
		{
			CastLaser(LaserSkillType.Horizontal);
		}
	}
}
