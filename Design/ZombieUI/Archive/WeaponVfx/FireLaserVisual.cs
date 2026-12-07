using UnityEngine;

namespace AttackSystem.Weapons
{
	internal sealed class FireLaserVisual
	{
		private static readonly int Shape = Shader.PropertyToID("_Shape");
		private static readonly int Age = Shader.PropertyToID("_Age");
		private readonly LineRenderer beam;
		private readonly MeshRenderer muzzle;
		private readonly MeshRenderer impact;
		private readonly Material material;
		private readonly Mesh quad;
		private readonly MaterialPropertyBlock properties = new();

		internal FireLaserVisual(LineRenderer beam)
		{
			this.beam = beam;
			var shader = Resources.Load<Shader>("ZombieBattle/FireLaserEffect");
			if (!shader || !shader.isSupported)
			{
				Debug.LogError("Straight laser effect shader is unavailable.");
				return;
			}

			material = new Material(shader);
			beam.sharedMaterial = material;
			beam.useWorldSpace = true;
			beam.textureMode = LineTextureMode.Stretch;
			beam.numCapVertices = 0;
			beam.widthCurve = AnimationCurve.Constant(0f, 1f, 1f);
			beam.widthMultiplier = .66f;
			quad = new Mesh
			{
				vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(.5f, -.5f),
					new Vector3(-.5f, .5f), new Vector3(.5f, .5f) },
				uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one },
				triangles = new[] { 0, 2, 1, 1, 2, 3 }
			};
			quad.RecalculateBounds();
			muzzle = CreateMarker("Fire laser muzzle", 1, 1.62f);
			impact = CreateMarker("Fire laser contact", 2, 2.15f);
		}

		private MeshRenderer CreateMarker(string name, int order, float worldSize)
		{
			var marker = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
			marker.transform.SetParent(beam.transform, false);
			var parentScale = beam.transform.lossyScale;
			marker.transform.localScale = new Vector3(worldSize / Mathf.Max(.0001f, Mathf.Abs(parentScale.x)),
				worldSize / Mathf.Max(.0001f, Mathf.Abs(parentScale.y)), 1f);
			marker.GetComponent<MeshFilter>().sharedMesh = quad;
			var renderer = marker.GetComponent<MeshRenderer>();
			renderer.sharedMaterial = material;
			renderer.sortingLayerID = beam.sortingLayerID;
			renderer.sortingOrder = beam.sortingOrder + order;
			return renderer;
		}

		internal void Show(Vector3 start, Vector3 end, Vector3 contact, float age)
		{
			beam.positionCount = 2;
			beam.SetPosition(0, start);
			beam.SetPosition(1, end);
			if (!material)
				return;

			UpdateRenderer(beam, 0f, age);
			muzzle.transform.position = start;
			impact.transform.position = contact;
			UpdateRenderer(muzzle, 1f, age);
			UpdateRenderer(impact, 2f, age);
			muzzle.enabled = true;
			impact.enabled = true;
		}

		private void UpdateRenderer(Renderer renderer, float shape, float age)
		{
			properties.SetFloat(Shape, shape);
			properties.SetFloat(Age, age);
			renderer.SetPropertyBlock(properties);
		}

		internal void Hide()
		{
			if (muzzle)
				muzzle.enabled = false;
			if (impact)
				impact.enabled = false;
		}

		internal void Dispose()
		{
			Object.Destroy(material);
			Object.Destroy(quad);
		}
	}
}
