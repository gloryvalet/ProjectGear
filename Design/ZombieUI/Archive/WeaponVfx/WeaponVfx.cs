using System.Collections.Generic;
using Data;
using Manager;
using UnityEngine;

namespace AttackSystem
{
	internal enum WeaponVfxStyle
	{
		None, Gatling, Rocket, Flame, Freeze, Frost, AutoLaser, Lightning
	}

	internal sealed class WeaponVfx : MonoBehaviour
	{
		private const int Limit = 128;
		private const int GatlingWake = 4;
		private const int BattleEffectsLayer = 1219735913;
		private static readonly int StyleId = Shader.PropertyToID("_Style");
		private static readonly int ShapeId = Shader.PropertyToID("_Shape");
		private static readonly int LifeId = Shader.PropertyToID("_Life");
		private static readonly int TintId = Shader.PropertyToID("_Tint");
		private static readonly int EdgeId = Shader.PropertyToID("_Edge");

		private readonly List<Marker> live = new();
		private readonly Stack<Marker> free = new();
		private readonly MaterialPropertyBlock properties = new();
		private Material material;
		private Material gatlingMaterial;
		internal GameObject GatlingProjectile { get; private set; }
		private Mesh quad;

		internal static WeaponVfx For(WeaponVfxStyle style)
		{
			var manager = GamePlayManager.Instance;
			if (style == WeaponVfxStyle.None || !manager)
				return null;

			var view = manager.GetComponent<WeaponVfx>();
			if (!view)
				view = manager.gameObject.AddComponent<WeaponVfx>();
			return (style == WeaponVfxStyle.Gatling ? view.gatlingMaterial : view.material) ? view : null;
		}

		private void Awake()
		{
			material = LoadMaterial("WeaponAttack");
			gatlingMaterial = LoadMaterial("GatlingAttack");
			var atlas = Resources.Load<Texture2D>("ZombieBattle/GatlingIlluminatedAtlas");
			if (gatlingMaterial && atlas)
				gatlingMaterial.mainTexture = atlas;
			if (gatlingMaterial)
			{
				// The flight and collision jobs only need a transform.
				GatlingProjectile = new GameObject("Gatling flight proxy");
				GatlingProjectile.transform.SetParent(transform, false);
				GatlingProjectile.SetActive(false);
			}

			quad = new Mesh
			{
				vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(.5f, -.5f),
					new Vector3(-.5f, .5f), new Vector3(.5f, .5f) },
				uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one },
				triangles = new[] { 0, 2, 1, 1, 2, 3 }
			};
			quad.RecalculateBounds();
		}

		private static Material LoadMaterial(string resource)
		{
			var shader = Resources.Load<Shader>("ZombieBattle/" + resource);
			return shader && shader.isSupported ? new Material(shader) : null;
		}

		internal void Muzzle(WeaponVfxStyle style, Transform muzzle)
		{
			Vector2 size = style switch
			{
				WeaponVfxStyle.Gatling => new Vector2(2.18f, 2.65f),
				WeaponVfxStyle.Rocket or WeaponVfxStyle.Flame => new Vector2(2.05f, 2.25f),
				_ => new Vector2(1.7f, 1.9f)
			};
			Add(style, 0, muzzle.position, muzzle.rotation, size, .23f, muzzle);
		}

		internal void TrackProjectile(WeaponVfxStyle style, BulletData bullet)
		{
			Vector2 size = style switch
			{
				WeaponVfxStyle.Gatling => new Vector2(1.22f, 1.38f),
				WeaponVfxStyle.Rocket => new Vector2(.95f, 3f),
				WeaponVfxStyle.Flame => new Vector2(1.65f, 2.45f),
				WeaponVfxStyle.Freeze => new Vector2(.98f, 2.15f),
				WeaponVfxStyle.Frost => new Vector2(.87f, 2.45f),
				_ => new Vector2(1.1f, 2.35f)
			};
			Add(style, 1, bullet.Bullet.position, bullet.Bullet.rotation, size, 0f, projectile: bullet);
			if (style == WeaponVfxStyle.Gatling)
				Add(style, GatlingWake, bullet.Bullet.position, bullet.Bullet.rotation,
					new Vector2(1.37f, 4.28f), .17f, projectile: bullet);
		}

		internal void Impact(WeaponVfxStyle style, Vector3 position, float range, Quaternion rotation = default)
		{
			if (style == WeaponVfxStyle.Gatling)
			{
				Add(style, 2, position, rotation, Vector2.one * 3.35f, .42f);
				return;
			}
			float size = range > 0f ? Mathf.Max(2.3f, range * 2f) : 2.05f;
			Add(style, 2, position, rotation == default ? Quaternion.identity : rotation,
				Vector2.one * size, range > 0f ? .57f : .32f);
		}

		internal LineRenderer CreateAutoBeam(Transform parent, LineRenderer template)
		{
			var node = new GameObject("Auto laser optical beam");
			node.transform.SetParent(parent, false);
			var line = node.AddComponent<LineRenderer>();
			line.sortingLayerID = template.sortingLayerID;
			line.sortingOrder = template.sortingOrder;
			line.sharedMaterial = material;
			line.useWorldSpace = true;
			line.textureMode = LineTextureMode.Stretch;
			line.widthMultiplier = .68f;
			line.positionCount = 0;
			return line;
		}

		internal void DrawAutoBeam(LineRenderer line, Vector3 start, Vector3 contact, float age)
		{
			line.positionCount = 2;
			line.SetPosition(0, start);
			line.SetPosition(1, contact);
			SetProperties(line, WeaponVfxStyle.AutoLaser, 3, age);
		}

		private void Add(WeaponVfxStyle style, int shape, Vector3 position, Quaternion rotation, Vector2 size,
			float duration, Transform follow = null, BulletData projectile = null)
		{
			if (live.Count >= Limit)
				return;

			Marker marker = free.Count != 0 ? free.Pop() : new Marker(transform, quad);
			marker.Style = style;
			marker.Shape = shape;
			marker.Size = size;
			marker.Born = Time.time;
			marker.Duration = duration;
			marker.Follow = follow;
			marker.Projectile = projectile;
			marker.TrailStop = float.PositiveInfinity;
			marker.Renderer.sharedMaterial = style == WeaponVfxStyle.Gatling ? gatlingMaterial : material;
			marker.Renderer.sortingOrder = shape == GatlingWake ? 48 : shape == 2 ? 54 : 49;
			if (style == WeaponVfxStyle.Gatling && shape == 0)
				position += rotation * Vector3.up * (size.y * .38f);
			marker.Renderer.transform.SetPositionAndRotation(position, rotation);
			Scale(marker, style == WeaponVfxStyle.Gatling && shape == 2 ? .6f : 1f);
			SetProperties(marker.Renderer, style, shape, 0f);
			marker.Renderer.enabled = shape != GatlingWake;
			live.Add(marker);
		}

		private void LateUpdate()
		{
			bool battle = GameDataManager.Instance?.GamePlaySessionData?.isBattle == true;
			for (int i = live.Count - 1; i >= 0; i--)
			{
				var marker = live[i];
				float elapsed = Time.time - marker.Born;
				var bullet = marker.Projectile;
				bool wake = marker.Shape == GatlingWake;
				if (wake && bullet.Bullet == null && float.IsPositiveInfinity(marker.TrailStop))
					marker.TrailStop = Time.time;

				if (!battle || (wake ? Time.time - marker.TrailStop >= marker.Duration
					: bullet == null ? elapsed >= marker.Duration : bullet.Bullet == null))
				{
					marker.Renderer.enabled = false;
					marker.Follow = null;
					marker.Projectile = null;
					free.Push(marker);
					live[i] = live[live.Count - 1];
					live.RemoveAt(live.Count - 1);
					continue;
				}

				if (wake)
				{
					UpdateGatlingWake(marker, bullet);
					continue;
				}

				float life = bullet != null ? elapsed : Mathf.Clamp01(elapsed / marker.Duration);
				var target = bullet?.Bullet ?? marker.Follow;
				if (target)
				{
					Quaternion rotation = target.rotation;
					if (bullet != null && bullet.MoveDirection.sqrMagnitude > 0.0001f)
						rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-bullet.MoveDirection.x, bullet.MoveDirection.y) * Mathf.Rad2Deg);
					Vector3 position = target.position;
					if (marker.Style == WeaponVfxStyle.Gatling && marker.Shape == 0)
						position += rotation * Vector3.up * (marker.Size.y * Mathf.Lerp(.38f, .66f, life));
					if (bullet != null && marker.Style != WeaponVfxStyle.Gatling)
					{
						// Anchor the bright tip at the projectile and place the wake behind it.
						float travel = Vector2.Distance(bullet.StartPosition, target.position);
						position -= rotation * Vector3.up * Mathf.Min(marker.Size.y * .18f, travel * .5f);
					}
					marker.Renderer.transform.SetPositionAndRotation(position, rotation);
				}
				float scale = bullet != null && marker.Style == WeaponVfxStyle.Flame ? bullet.VisualScale : 1f;
				if (marker.Style == WeaponVfxStyle.Gatling && marker.Shape == 2)
					scale = Mathf.Lerp(.60f, 1.12f, Mathf.Sqrt(life));
				Scale(marker, scale);
				SetProperties(marker.Renderer, marker.Style, marker.Shape, life);
			}
		}

		private void UpdateGatlingWake(Marker marker, BulletData bullet)
		{
			var view = marker.Renderer.transform;
			Vector2 movement = bullet.CollisionPosition - bullet.StartPosition;
			float distance = movement.magnitude;
			float length = Mathf.Min(distance, marker.Size.y);
			if (length < .02f)
				return;

			var direction = movement / distance;
			var rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-direction.x, direction.y) * Mathf.Rad2Deg);
			Vector2 center = bullet.CollisionPosition - direction * (length * .5f);
			view.SetPositionAndRotation(new Vector3(center.x, center.y, view.position.z), rotation);
			var scale = transform.lossyScale;
			view.localScale = new Vector3(marker.Size.x / Mathf.Abs(scale.x), length / Mathf.Abs(scale.y), 1f);
			float fade = bullet.Bullet ? 0f : (Time.time - marker.TrailStop) / marker.Duration;
			SetProperties(marker.Renderer, marker.Style, marker.Shape, fade);
			marker.Renderer.enabled = true;
		}

		private void Scale(Marker marker, float multiplier)
		{
			var scale = transform.lossyScale;
			marker.Renderer.transform.localScale = new Vector3(marker.Size.x * multiplier / Mathf.Abs(scale.x),
				marker.Size.y * multiplier / Mathf.Abs(scale.y), 1f);
		}

		private void SetProperties(Renderer renderer, WeaponVfxStyle style, int shape, float life)
		{
			var (tint, edge) = style switch
			{
				WeaponVfxStyle.Gatling => (new Color(1f, .79f, .25f), new Color(1f, .30f, .04f)),
				WeaponVfxStyle.Rocket => (new Color(1f, .48f, .09f), new Color(.87f, .10f, .025f)),
				WeaponVfxStyle.Flame => (new Color(1f, .37f, .055f), new Color(.95f, .045f, .012f)),
				WeaponVfxStyle.Freeze => (new Color(.65f, .86f, 1f), new Color(.22f, .40f, 1f)),
				WeaponVfxStyle.Frost => (new Color(.22f, 1f, .97f), new Color(.035f, .54f, .78f)),
				WeaponVfxStyle.AutoLaser => (new Color(1f, .31f, .85f), new Color(.52f, .035f, 1f)),
				_ => (new Color(.48f, .77f, 1f), new Color(.24f, .19f, 1f))
			};
			properties.SetColor(TintId, tint);
			properties.SetColor(EdgeId, edge);
			properties.SetFloat(StyleId, (int)style);
			properties.SetFloat(ShapeId, shape);
			properties.SetFloat(LifeId, life);
			renderer.SetPropertyBlock(properties);
		}

		private void OnDestroy()
		{
			Destroy(material);
			Destroy(gatlingMaterial);
			Destroy(quad);
		}

		private sealed class Marker
		{
			internal readonly MeshRenderer Renderer;
			internal WeaponVfxStyle Style;
			internal int Shape;
			internal Vector2 Size;
			internal float Born;
			internal float Duration;
			internal Transform Follow;
			internal BulletData Projectile;
			internal float TrailStop;

			internal Marker(Transform parent, Mesh quad)
			{
				var node = new GameObject("Weapon attack effect", typeof(MeshFilter), typeof(MeshRenderer));
				node.transform.SetParent(parent, false);
				node.GetComponent<MeshFilter>().sharedMesh = quad;
				Renderer = node.GetComponent<MeshRenderer>();
				Renderer.sortingLayerID = BattleEffectsLayer;
			}
		}
	}
}
