using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;

namespace Manager
{
	internal sealed class ZombieWalkCycle
	{
		private const int FrameCount = 4;
		private const int MeshColumns = 16;
		private const int MeshRows = 20;

		private static readonly Dictionary<(Sprite Sprite, bool UseFixedFrames), ZombieWalkCycle> cycles = new();
		private static readonly ushort[] triangles = BuildTriangles();

		private readonly Sprite[] frames;
		internal bool UsesReferenceFrames { get; }
		internal bool UsesFixedFacingFrames { get; }
		internal bool MirrorsSecondHalf => frames.Length == 2;

		private ZombieWalkCycle(Sprite source, bool useFixedFrames)
		{
			var authoredFrames = ZombieBattleArt.AuthoredWalkFrames(source, useFixedFrames);
			if (authoredFrames != null)
			{
				frames = authoredFrames;
				UsesReferenceFrames = source.name == "walker";
				UsesFixedFacingFrames = authoredFrames.Length == FrameCount;
				return;
			}

			frames = new Sprite[FrameCount];
			BuildFrames(source, Profile.For(source.name));
		}

		internal static ZombieWalkCycle For(Sprite sprite, bool useFixedFrames)
		{
			if (!sprite)
				return null;

			var key = (sprite, useFixedFrames);
			if (!cycles.TryGetValue(key, out ZombieWalkCycle cycle))
			{
				cycle = new ZombieWalkCycle(sprite, useFixedFrames);
				cycles.Add(key, cycle);
			}
			return cycle;
		}

		internal Sprite FrameAt(float phase)
		{
			int frame = Mathf.FloorToInt(Mathf.Repeat(phase, 1f) * FrameCount);
			return frames[frame % frames.Length];
		}

		private void BuildFrames(Sprite source, Profile profile)
		{
			Vector2 size = source.rect.size;
			float height = size.y / source.pixelsPerUnit;
			float width = size.x / source.pixelsPerUnit;
			var mesh = new Vector2[(MeshColumns + 1) * (MeshRows + 1)];
			for (int row = 0; row <= MeshRows; row++)
			for (int column = 0; column <= MeshColumns; column++)
			{
				mesh[row * (MeshColumns + 1) + column] =
					new Vector2(size.x * column / MeshColumns, size.y * row / MeshRows);
			}

			var positions = new NativeArray<Vector3>(mesh.Length, Allocator.Temp);
			var uvs = new NativeArray<Vector2>(mesh.Length, Allocator.Temp);
			using (positions)
			using (uvs)
			{
				for (int index = 0; index < FrameCount; index++)
				{
					bool leftLeads = index < 2;
					bool passing = (index & 1) != 0;
					var pose = Sprite.Create(source.texture, source.rect, source.pivot / size, source.pixelsPerUnit);
					pose.name = source.name + "_walk_" + index;
					pose.OverrideGeometry(mesh, triangles);
					var rest = pose.GetVertexAttribute<Vector3>(VertexAttribute.Position);
					for (int vertex = 0; vertex < mesh.Length; vertex++)
					{
						float x = mesh[vertex].x / size.x;
						float y = mesh[vertex].y / size.y;
						Vector2 offset = PoseOffset(x, y, leftLeads, passing, profile);
						positions[vertex] = rest[vertex] + new Vector3(offset.x * width, offset.y * height);
					}

					pose.GetVertexAttribute<Vector2>(VertexAttribute.TexCoord0).CopyTo(uvs);

					// Move the mesh while keeping its UVs attached to the original painted shoes and clothing.
					pose.SetVertexAttribute(VertexAttribute.Position, positions);
					pose.SetVertexAttribute(VertexAttribute.TexCoord0, uvs);
					frames[index] = pose;
				}
			}
		}

		private static Vector2 PoseOffset(float x, float y, bool leftLeads, bool passing, Profile profile)
		{
			// Match the shoe spacing in the painted reference: long stride, then feet almost level.
			float floor = Mathf.Min(profile.LeftSole, profile.RightSole);
			float leadSole = floor + (passing ? 0.02f : 0f);
			float trailSole = floor + (passing ? 0f : profile.StrideHeight);
			float left = (leftLeads ? leadSole : trailSole) - profile.LeftSole;
			float right = (leftLeads ? trailSole : leadSole) - profile.RightSole;

			float leftWeight = 1f - Smooth(profile.LegSplit - 0.045f, profile.LegSplit + 0.045f, x);
			float leftLeg = 1f - Smooth(profile.LeftSole + 0.035f, profile.HipHeight, y);
			float rightLeg = 1f - Smooth(profile.RightSole + 0.035f, profile.HipHeight, y);
			float shoeWidth = Smooth(0.10f, 0.20f, x) * (1f - Smooth(0.80f, 0.93f, x));
			float footOffset = Mathf.Lerp(right * rightLeg, left * leftLeg, leftWeight) * shoeWidth;

			float sides = Mathf.Clamp((x - profile.LegSplit) * 3f, -1f, 1f);
			float arms = Smooth(0.38f, 0.72f, Mathf.Abs(sides))
				* Smooth(0.23f, 0.39f, y) * (1f - Smooth(0.58f, 0.76f, y));
			float armOffset = !passing ? sides * arms * (leftLeads ? profile.ArmSwing : -profile.ArmSwing) : 0f;
			return new Vector2(0f, footOffset + armOffset);
		}

		private static float Smooth(float min, float max, float value)
		{
			return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(min, max, value));
		}

		private static ushort[] BuildTriangles()
		{
			var result = new ushort[MeshColumns * MeshRows * 6];
			int next = 0;
			for (int row = 0; row < MeshRows; row++)
			for (int column = 0; column < MeshColumns; column++)
			{
				ushort lower = (ushort)(row * (MeshColumns + 1) + column);
				ushort upper = (ushort)(lower + MeshColumns + 1);
				result[next++] = lower;
				result[next++] = upper;
				result[next++] = (ushort)(lower + 1);
				result[next++] = (ushort)(lower + 1);
				result[next++] = upper;
				result[next++] = (ushort)(upper + 1);
			}
			return result;
		}

		private readonly struct Profile
		{
			internal readonly float LegSplit;
			internal readonly float LeftSole;
			internal readonly float RightSole;
			internal readonly float HipHeight;
			internal readonly float StrideHeight;
			internal readonly float ArmSwing;

			private Profile(float legSplit, float leftSole, float rightSole,
				float hipHeight = 0.39f, float strideHeight = 0.13f, float armSwing = 0.023f)
			{
				LegSplit = legSplit;
				LeftSole = leftSole;
				RightSole = rightSole;
				HipHeight = hipHeight;
				StrideHeight = strideHeight;
				ArmSwing = armSwing;
			}

			// Sole anchors are measured from each original illustration, where zero is its lower edge.
			internal static Profile For(string spriteName) => spriteName switch
			{
				"alchemist" => new Profile(0.54f, 0.03f, 0.11f),
				"bomb" => new Profile(0.51f, 0.03f, 0.17f),
				"boss_fortress" => new Profile(0.50f, 0.03f, 0.05f, 0.29f, 0.10f, 0.012f),
				"boss_heavy" or "boss_leech" or "boss_regenerator" =>
					new Profile(0.50f, 0.03f, 0.05f, 0.30f, 0.10f, 0.012f),
				"chest" => new Profile(0.49f, 0.03f, 0.07f),
				"diamond" => new Profile(0.50f, 0.03f, 0.07f),
				"elite" => new Profile(0.53f, 0.03f, 0.11f, 0.32f),
				"hoodie" => new Profile(0.61f, 0.03f, 0.16f),
				"laser_both" => new Profile(0.48f, 0.05f, 0.16f),
				"laser_horizontal" => new Profile(0.54f, 0.03f, 0.13f),
				"laser_vertical" => new Profile(0.54f, 0.03f, 0.18f),
				"leech" => new Profile(0.54f, 0.03f, 0.13f),
				"mutant" => new Profile(0.54f, 0.03f, 0.16f),
				"regenerator" => new Profile(0.55f, 0.03f, 0.16f),
				"shield" => new Profile(0.51f, 0.03f, 0.08f, 0.31f, 0.12f, 0f),
				"speed_walk_base" => new Profile(0.51f, 0.055f, 0.055f, 0.43f),
				"splitter" => new Profile(0.55f, 0.03f, 0.13f),
				"splitter_child" => new Profile(0.50f, 0.11f, 0.03f),
				"splitter_small" => new Profile(0.50f, 0.10f, 0.07f, 0.31f, 0.10f),
				"teal" => new Profile(0.56f, 0.03f, 0.15f),
				"ticket" => new Profile(0.50f, 0.03f, 0.08f),
				"worker_walk_base" => new Profile(0.51f, 0.062f, 0.084f, 0.42f),
				_ => new Profile(0.50f, 0.03f, 0.03f)
			};
		}
	}
}
