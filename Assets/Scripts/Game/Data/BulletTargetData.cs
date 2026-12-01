using Unity.Mathematics;

namespace Data
{
	public struct BulletTargetData
	{
		public float2 StartPosition;

		public float2 BulletPosition;

		public float2 TargetPosition;

		public int IsActive;

		public float Speed;

		public int DamageType;

		public int PathType;

		public int SideSign;

		public float ArcRadius;

		public float PeakScale;

		public float VisualScale;

		public float2 CurrentDirection;

		public float AccumulatedTime;
	}
}
