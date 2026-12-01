using UnityEngine;

namespace Gear
{
	public class ElementalCoreGears : BaseGearsMotionPassive
	{
		public Sprite[] sprites;

		public float buffAmount;

		private int randomBuff;

		protected override void AddPassive()
		{
			randomBuff = Random.Range(1, 5);
			if (imgIcon && sprites != null && randomBuff <= sprites.Length)
			{
				imgIcon.sprite = sprites[randomBuff - 1];
				imgIcon.SetNativeSize();
			}

			buffAmount += FragmentBonus;
			ChangeElementBuff(buffAmount);
		}

		protected override void RemovePassive()
		{
			ChangeElementBuff(-buffAmount);
		}

		private void ChangeElementBuff(float amount)
		{
			var stats = CurrentStats;
			switch (randomBuff)
			{
				case 1: stats.FireBuff += amount; break;
				case 2: stats.IceBuff += amount; break;
				case 3: stats.ThunderBuff += amount; break;
				case 4: stats.PowerBuff += amount; break;
			}
		}
	}
}
