using Manager;

namespace Gear
{
	public class HexaResonanceGears : BaseGearsMotionFillAble
	{
		public float duration;

		protected override void ActiveGearsFeature()
		{
			duration += FragmentBonus;

			var session = gamePlaySessionData ?? GameDataManager.Instance.GamePlaySessionData;
			if (session != null)
				session.isDoubleShotTime += duration;
		}
	}
}
