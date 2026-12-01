using UnityEngine;

namespace Data
{
	public class BulletData
	{
		internal const int SingleDamage = 1;
		internal const int AreaDamage = 2;
		internal const int DurationDamage = 3;
		internal const int StraightLaserPath = 4;

		public Transform Bullet;

		public Transform Target;

		internal int PathType;

		internal Vector2 StartPosition;

		internal Vector2 EndPosition;

		internal Vector2 CollisionPosition;

		internal Vector2 MoveDirection;

		internal float VisualScale = 1f;

		internal float Speed;

		internal float FlightTime;

		internal int SideSign;

		public ParticleSystem ImpactEffect;

		public int Damage;

		public int CanPierce;

		public int DamageOnPierce;

		public int DamageType;

		public float Range;

		public float Duration;

		public int DamageElement;

		public int CriticalRate;

		public string EffectId;
	}
}
