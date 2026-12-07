using Manager;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Gear
{
	internal sealed class GearChainVisual
	{
		private static readonly Color Gold = new(1f, .64f, .11f, 1f);
		private static readonly Color Amber = new(1f, .87f, .43f, 1f);

		private readonly GearsManager board;
		private readonly Stack<Image> free = new();
		private readonly List<Flash> flashes = new();
		private Sprite glow;
		private Sprite ring;

		internal GearChainVisual(GearsManager board)
		{
			this.board = board;
		}

		private static Color GearTint(BaseGears gear)
		{
			string family = ZombieBattleArt.GearFamily(gear.gearsRecord?.Id);
			if (family == "power_element_gear" && gear.imgIcon && gear.imgIcon.sprite)
				family = gear.imgIcon.sprite.name;

			return family switch
			{
				"gear_attack_rocket_launcher" => new Color(1f, .37f, .24f),
				"gear_attack_fire" or "fire_element_gear" => new Color(1f, .51f, .19f),
				"gear_attack_ice_freeze" or "ice_element_gear" => new Color(.37f, .82f, 1f),
				"gear_attack_ice_slow" or "time_gear" => new Color(.34f, .92f, 1f),
				"gear_attack_laser_straight" or "critical_gear" => new Color(1f, .30f, .44f),
				"gear_attack_laser_auto" or "hexa_resonance_gear" => new Color(.82f, .44f, 1f),
				"gear_attack_lightning" or "thunder_element_gear" => new Color(.32f, 1f, .86f),
				"healing_gear" => new Color(.50f, 1f, .40f),
				"barrier_gear" => new Color(.36f, .57f, 1f),
				"overclock_gear" => new Color(1f, .73f, .37f),
				"base_gaers" => Amber,
				_ => Gold
			};
		}

		internal void Update()
		{
			UpdateFlashes();
		}

		private static Vector3 Center(BaseGears gear)
		{
			return gear.imgGears ? gear.imgGears.rectTransform.position : gear.transform.position;
		}

		private static bool IsSeated(BaseGears gear)
		{
			if (!gear || !gear.currentHolder)
				return false;
			var holder = gear.currentHolder;
			return gear.transform.parent == (holder.gearsHolder ? holder.gearsHolder : holder.transform);
		}

		internal void Power(BaseGears source, BaseGears destination, int distance)
		{
			if (!IsSeated(source) || !IsSeated(destination) || !destination.UsesRoundPlate)
				return;

			Vector3 start = Center(source);
			Vector3 end = Center(destination);
			float pitch = Vector3.Distance(start, end);
			float delay = Mathf.Min(distance, 5) * .09f;
			Color tint = GearTint(destination);
			Spawn(start, end, pitch * .25f, .16f, delay, tint, false);
			Spawn(end, end, pitch * .80f, .26f, delay + .14f, tint, true);
		}

		internal void Activate(BaseGears gear)
		{
			if (!IsSeated(gear) || !gear.UsesRoundPlate)
				return;

			Vector3 center = Center(gear);
			float size = PlateWidth(gear);
			Color tint = GearTint(gear);
			Spawn(center, center, size * 1.18f, .36f, 0f, tint, true);
			Spawn(center, center, size * .68f, .24f, 0f, tint, false);
		}

		private static float PlateWidth(BaseGears gear)
		{
			var plate = gear.imgGears.rectTransform;
			return plate.TransformVector(Vector3.right * plate.rect.width).magnitude;
		}

		internal void Drop(BaseGears gear, bool merged)
		{
			if (!gear || !gear.UsesRoundPlate || !gear.imgGears)
				return;

			float size = PlateWidth(gear);
			if (size <= .001f)
				return;

			Vector3 center = Center(gear);
			Spawn(center, center, size * (merged ? 1.40f : 1.13f), merged ? .48f : .28f,
				0f, GearTint(gear), true);
			if (merged)
				Spawn(center, center, size * .80f, .28f, 0f, Amber, false);
		}

		private void Spawn(Vector3 start, Vector3 end, float size, float duration, float delay, Color tint, bool useRing)
		{
			if (!board.draggingHolder || flashes.Count >= 96)
				return;

			if (!glow)
				glow = MakeSprite(false);
			if (useRing && !ring)
				ring = MakeSprite(true);

			Image image;
			if (free.Count > 0)
				image = free.Pop();
			else
			{
				var node = new GameObject("Gear chain feedback", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
				node.transform.SetParent(board.draggingHolder, false);
				image = node.GetComponent<Image>();
				image.raycastTarget = false;
			}

			image.sprite = useRing ? ring : glow;
			image.color = Color.clear;
			image.transform.SetAsLastSibling();
			image.gameObject.SetActive(true);
			flashes.Add(new Flash(image, start, end, size, duration, Time.time + delay, tint, useRing));
		}

		private void UpdateFlashes()
		{
			for (int i = flashes.Count - 1; i >= 0; i--)
			{
				var flash = flashes[i];
				float t = (Time.time - flash.Time) / flash.Duration;
				if (t < 0f)
					continue;
				if (t >= 1f)
				{
					flash.Image.gameObject.SetActive(false);
					free.Push(flash.Image);
					flashes.RemoveAt(i);
					continue;
				}

				var rect = flash.Image.rectTransform;
				rect.position = Vector3.Lerp(flash.Start, flash.End, t);
				float size = flash.Size * (flash.Ring ? Mathf.Lerp(.62f, 1.25f, Mathf.Sqrt(t)) : 1f);
				rect.sizeDelta = Vector2.one * (size / Mathf.Max(.001f, board.draggingHolder.lossyScale.x));
				var color = flash.Tint;
				color.a = flash.Ring ? (1f - t) * .85f : Mathf.Sin(t * Mathf.PI);
				flash.Image.color = color;
			}
		}

		private static Sprite MakeSprite(bool useRing)
		{
			const int size = 64;
			var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
			var pixels = new Color32[size * size];
			for (int y = 0; y < size; y++)
			for (int x = 0; x < size; x++)
			{
				float radius = new Vector2(x + .5f - size * .5f, y + .5f - size * .5f).magnitude / (size * .5f);
				float alpha = useRing
					? Mathf.Clamp01(1f - Mathf.Abs(radius - .73f) / .15f)
					: Mathf.Pow(Mathf.Clamp01(1f - radius), 1.45f);
				pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
			}
			texture.SetPixels32(pixels);
			texture.Apply(false, true);
			return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
		}

		internal void Dispose()
		{
			if (glow)
			{
				UnityEngine.Object.Destroy(glow.texture);
				UnityEngine.Object.Destroy(glow);
			}
			if (ring)
			{
				UnityEngine.Object.Destroy(ring.texture);
				UnityEngine.Object.Destroy(ring);
			}
		}

		private readonly struct Flash
		{
			internal readonly Image Image;
			internal readonly Vector3 Start;
			internal readonly Vector3 End;
			internal readonly float Size;
			internal readonly float Duration;
			internal readonly float Time;
			internal readonly Color Tint;
			internal readonly bool Ring;

			internal Flash(Image image, Vector3 start, Vector3 end, float size, float duration, float time, Color tint, bool ring)
			{
				Image = image;
				Start = start;
				End = end;
				Size = size;
				Duration = duration;
				Time = time;
				Tint = tint;
				Ring = ring;
			}
		}
	}
}
