using DG.Tweening;
using UnityEngine;

namespace Manager
{
	internal sealed class EnemyMissingFeedback
	{
		private readonly Transform owner;
		private Sprite smoke;
		private Sprite shard;

		internal EnemyMissingFeedback(Transform owner)
		{
			this.owner = owner;
		}

		internal void SplitLanding(Vector3 position)
		{
			if (!smoke)
				smoke = CreateSprite(isShard: false);

			for (int index = 0; index < 5; index++)
			{
				float spread = (index - 2) * .22f;
				Vector3 start = position + new Vector3(spread * .65f, -.35f, 0f);
				var puff = CreateParticle("Split landing smoke", smoke, start, new Color(.55f, .92f, .38f, .72f), -1);
				puff.transform.localScale = Vector3.one * .50f;
				float duration = .42f + Mathf.Abs(spread) * .22f;
				var tween = DOTween.Sequence().SetLink(puff.gameObject);
				tween.Join(puff.transform.DOMove(start + new Vector3(spread, .26f, 0f), duration).SetEase(Ease.OutQuad));
				tween.Join(puff.transform.DOScale(.94f, duration));
				tween.Join(DOTween.ToAlpha(() => puff.color, value => puff.color = value, 0f, duration));
				Object.Destroy(puff.gameObject, duration + .05f);
			}
		}

		internal void ShieldBreak(Vector3 position, int size)
		{
			if (!shard)
				shard = CreateSprite(isShard: true);

			float scale = Mathf.Lerp(.85f, 1.4f, (size - 1) / 2f);
			for (int index = 0; index < 7; index++)
			{
				float angle = index * 360f / 7f;
				Vector3 direction = Quaternion.Euler(0f, 0f, angle) * Vector3.up;
				Vector3 start = position + direction * (.34f * scale);
				Color color = index % 2 == 0 ? new Color(.76f, .96f, 1f) : new Color(.29f, .68f, 1f);
				var fragment = CreateParticle("Shield break shard", shard, start, color, 100);
				fragment.transform.localScale = Vector3.one * (.24f * scale);
				fragment.transform.rotation = Quaternion.Euler(0f, 0f, angle);
				const float duration = .36f;
				var tween = DOTween.Sequence().SetLink(fragment.gameObject);
				tween.Join(fragment.transform.DOMove(start + direction * (.72f * scale), duration).SetEase(Ease.OutQuad));
				tween.Join(fragment.transform.DORotate(new Vector3(0f, 0f, angle + 48f), duration));
				tween.Join(DOTween.ToAlpha(() => fragment.color, value => fragment.color = value, 0f, duration));
				Object.Destroy(fragment.gameObject, duration + .05f);
			}
		}

		private SpriteRenderer CreateParticle(string name, Sprite sprite, Vector3 position, Color color, int order)
		{
			var particle = new GameObject(name).AddComponent<SpriteRenderer>();
			particle.transform.SetParent(owner);
			particle.transform.position = position;
			particle.sprite = sprite;
			particle.color = color;
			particle.sortingLayerName = "Enemy";
			particle.sortingOrder = order;
			return particle;
		}

		private static Sprite CreateSprite(bool isShard)
		{
			const int size = 32;
			var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
			var pixels = new Color32[size * size];
			for (int y = 0; y < size; y++)
			for (int x = 0; x < size; x++)
			{
				var point = new Vector2((x + .5f) / size * 2f - 1f, (y + .5f) / size * 2f - 1f);
				float edge = isShard
					? 1f - (Mathf.Abs(point.x + point.y * .18f) * 1.9f + Mathf.Abs(point.y))
					: 1f - point.magnitude;
				float alpha = isShard ? Mathf.Clamp01(edge * size * .6f) : Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(edge * 1.25f));
				pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
			}

			texture.SetPixels32(pixels);
			texture.Apply(false, true);
			return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * .5f, size);
		}

		internal void Dispose()
		{
			DestroySprite(smoke);
			DestroySprite(shard);
		}

		private static void DestroySprite(Sprite sprite)
		{
			if (!sprite)
				return;
			Object.Destroy(sprite.texture);
			Object.Destroy(sprite);
		}
	}
}
