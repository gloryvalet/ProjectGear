using Manager;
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
			string element = randomBuff switch
			{
				1 => "fire_element_gear",
				2 => "ice_element_gear",
				3 => "thunder_element_gear",
				_ => "power_element_gear"
			};
			Sprite glyph = ZombieBattleArt.Glyph(element);
			if (imgIcon && (glyph || (sprites != null && randomBuff <= sprites.Length)))
			{
				imgIcon.sprite = glyph ? glyph : sprites[randomBuff - 1];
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
