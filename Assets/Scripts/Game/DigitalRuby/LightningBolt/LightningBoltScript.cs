using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalRuby.LightningBolt
{
	[RequireComponent(typeof(LineRenderer))]
	public class LightningBoltScript : MonoBehaviour
	{
		[Tooltip("The game object where the lightning will emit from. If null, StartPosition is used.")]
		public GameObject StartObject;

		[Tooltip("The start position where the lightning will emit from. This is in world space if StartObject is null, otherwise this is offset from StartObject position.")]
		public Vector3 StartPosition;

		[Tooltip("The game object where the lightning will end at. If null, EndPosition is used.")]
		public GameObject EndObject;

		[Tooltip("The end position where the lightning will end at. This is in world space if EndObject is null, otherwise this is offset from EndObject position.")]
		public Vector3 EndPosition;

		[Range(0f, 8f)]
		[Tooltip("How manu generations? Higher numbers create more line segments.")]
		public int Generations;

		[Range(0.01f, 1f)]
		[Tooltip("How long each bolt should last before creating a new bolt. In ManualMode, the bolt will simply disappear after this amount of seconds.")]
		public float Duration;

		private float timer;

		[Range(0f, 1f)]
		[Tooltip("How chaotic should the lightning be? (0-1)")]
		public float ChaosFactor;

		[Tooltip("In manual mode, the trigger method must be called to create a bolt")]
		public bool ManualMode;

		[Range(1f, 64f)]
		[Tooltip("The number of rows in the texture. Used for animation.")]
		public int Rows;

		[Range(1f, 64f)]
		[Tooltip("The number of columns in the texture. Used for animation.")]
		public int Columns;

		[Tooltip("The animation mode for the lightning")]
		public LightningBoltAnimationMode AnimationMode;

		[NonSerialized]
		[HideInInspector]
		public System.Random RandomGenerator = new System.Random();

		private LineRenderer lineRenderer;

		private readonly List<KeyValuePair<Vector3, Vector3>> segments = new List<KeyValuePair<Vector3, Vector3>>();

		private int startIndex;

		private Vector2 size;

		private Vector2[] offsets;

		private int animationOffsetIndex;

		private int animationPingPongDirection = 1;

		private bool orthographic;

		private MaterialPropertyBlock textureProperties;
		private static readonly int MainTextureTransform = Shader.PropertyToID("_MainTex_ST");

		private void GetPerpendicularVector(ref Vector3 directionNormalized, out Vector3 side)
		{
			if (directionNormalized == Vector3.zero)
			{
				side = Vector3.right;
				return;
			}

			float x = directionNormalized.x;
			float y = directionNormalized.y;
			float z = directionNormalized.z;
			float absoluteY = Mathf.Abs(y);
			float absoluteZ = Mathf.Abs(z);
			if (Mathf.Abs(x) >= absoluteY && absoluteY >= absoluteZ)
				side = new Vector3(-(y + z) / x, 1f, 1f).normalized;
			else if (absoluteY < absoluteZ)
				side = new Vector3(1f, 1f, -(x + y) / z).normalized;
			else
				side = new Vector3(1f, -(x + z) / y, 1f).normalized;
		}

		private void GenerateLightningBolt(Vector3 start, Vector3 end, int generation, float offsetAmount)
		{
			segments.Clear();
			segments.Add(new KeyValuePair<Vector3, Vector3>(start, end));
			startIndex = 0;
			if (offsetAmount <= 0f)
			{
				offsetAmount = Vector3.Distance(start, end) * ChaosFactor;
			}

			for (int pass = 0; pass < generation; pass++)
			{
				int previousStart = startIndex;
				startIndex = segments.Count;
				for (int index = previousStart; index < startIndex; index++)
				{
					Vector3 from = segments[index].Key;
					Vector3 to = segments[index].Value;
					RandomVector(ref from, ref to, offsetAmount, out Vector3 offset);
					Vector3 midpoint = (from + to) * 0.5f + offset;
					segments.Add(new KeyValuePair<Vector3, Vector3>(from, midpoint));
					segments.Add(new KeyValuePair<Vector3, Vector3>(midpoint, to));
				}

				offsetAmount *= 0.5f;
			}
		}

		public void RandomVector(ref Vector3 start, ref Vector3 end, float offsetAmount, out Vector3 result)
		{
			Vector3 direction = (end - start).normalized;
			if (orthographic)
			{
				float displacement = (float)RandomGenerator.NextDouble() * offsetAmount;
				float signedOffset = displacement + displacement - offsetAmount;
				result = new Vector3(-direction.y, direction.x, direction.z) * signedOffset;
				return;
			}

			GetPerpendicularVector(ref direction, out Vector3 side);
			float radius = ((float)RandomGenerator.NextDouble() + 0.1f) * offsetAmount;
			float angle = (float)RandomGenerator.NextDouble() * 360f;
			result = Quaternion.AngleAxis(angle, direction) * side * radius;
		}

		private void SelectOffsetFromAnimationMode()
		{
			if (offsets == null)
			{
				UpdateFromMaterialChange();
			}

			int frameCount = offsets.Length;
			int frame = 0;
			switch (AnimationMode)
			{
				case LightningBoltAnimationMode.Random:
					frame = RandomGenerator.Next(frameCount);
					break;
				case LightningBoltAnimationMode.Loop:
					frame = animationOffsetIndex;
					animationOffsetIndex = (animationOffsetIndex + 1) % frameCount;
					break;
				case LightningBoltAnimationMode.PingPong when frameCount > 1:
					frame = animationOffsetIndex;
					if (frame == frameCount - 1) animationPingPongDirection = -1;
					if (frame == 0) animationPingPongDirection = 1;
					animationOffsetIndex += animationPingPongDirection;
					break;
			}

			Vector2 offset = offsets[frame];
			textureProperties ??= new MaterialPropertyBlock();
			lineRenderer.GetPropertyBlock(textureProperties);
			textureProperties.SetVector(MainTextureTransform, new Vector4(size.x, size.y, offset.x, offset.y));
			lineRenderer.SetPropertyBlock(textureProperties);
		}

		private void UpdateLineRenderer()
		{
			lineRenderer.positionCount = segments.Count - startIndex + 1;
			lineRenderer.SetPosition(0, segments[startIndex].Key);
			for (int index = startIndex; index < segments.Count; index++)
			{
				lineRenderer.SetPosition(index - startIndex + 1, segments[index].Value);
			}

			SelectOffsetFromAnimationMode();
		}

		private void Start()
		{
			Camera gameCamera = Camera.main;
			orthographic = gameCamera != null && gameCamera.orthographic;
			lineRenderer = GetComponent<LineRenderer>();
			lineRenderer.positionCount = 0;
			UpdateFromMaterialChange();
		}

		private void Update()
		{
			Camera gameCamera = Camera.main;
			orthographic = gameCamera != null && gameCamera.orthographic;
			if (timer <= 0f)
			{
				if (ManualMode)
				{
					timer = Duration;
					lineRenderer.positionCount = 0;
				}
				else
				{
					Trigger();
				}
			}

			timer -= Time.deltaTime;
		}

		public void Trigger()
		{
			if (lineRenderer == null) lineRenderer = GetComponent<LineRenderer>();
			timer = Mathf.Min(0f, timer) + Duration;
			Vector3 start = StartPosition + (StartObject == null ? Vector3.zero : StartObject.transform.position);
			Vector3 end = EndPosition + (EndObject == null ? Vector3.zero : EndObject.transform.position);
			int generation = Mathf.Clamp(Generations, 0, 8);
			GenerateLightningBolt(start, end, generation, 0f);
			UpdateLineRenderer();
		}

		public void UpdateFromMaterialChange()
		{
			int rows = Mathf.Max(1, Rows);
			int columns = Mathf.Max(1, Columns);
			size = new Vector2(1f / columns, 1f / rows);
			offsets = new Vector2[rows * columns];
			for (int row = 0; row < rows; row++)
			{
				for (int column = 0; column < columns; column++)
				{
					offsets[row * columns + column] = new Vector2((float)column / columns, (float)row / rows);
				}
			}

			animationOffsetIndex = 0;
			animationPingPongDirection = 1;
		}
	}
}
