using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Gear
{
	internal sealed class GearBoardGeometry
	{
		private const float DiameterToPitch = 1.13f;
		private const float HalfTooth = 22.5f;
		private static readonly Vector2Int[] Neighbours =
		{
			Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down
		};

		private readonly GearsManager board;
		private readonly HashSet<Vector2Int> visited = new();
		private readonly Queue<Vector2Int> queue = new();
		private readonly List<Vector2Int> connected = new();
		private bool ownsLayout;

		internal GearBoardGeometry(GearsManager board)
		{
			this.board = board;
		}

		internal void Update()
		{
			if (board.gearsGrid is not { Count: > 1 } || board.gearsGrid[0]?.row is not { Count: > 1 } topRow)
				return;

			var first = topRow[0];
			var last = topRow[topRow.Count - 1];
			if (!first || !last)
				return;

			Vector3 origin = Anchor(first).position;
			Vector2 span = Anchor(last).position - origin;
			float pitch = span.magnitude / (topRow.Count - 1);
			if (pitch < .001f)
				return;

			if (!ownsLayout)
			{
				// The weapon row keeps its authored layout and sets the board pitch.
				// Take over the support holders after the canvas has resolved those slots.
				DisableSupportLayout();
				ownsLayout = true;
			}

			Vector2 right = span.normalized;
			Vector2 up = new Vector2(-right.y, right.x);
			for (int row = 1; row < board.gearsGrid.Count; row++)
			{
				var cells = board.gearsGrid[row]?.row;
				if (cells == null)
					continue;

				for (int col = 0; col < cells.Count; col++)
				{
					var holder = cells[col];
					if (!holder)
						continue;

					Vector2 expected = (Vector2)origin + (right * col - up * row) * pitch;
					Vector2 offset = expected - (Vector2)Anchor(holder).position;
					if (offset.sqrMagnitude > .000001f)
						holder.transform.position += (Vector3)offset;
				}
			}

			float gridAngle = Mathf.Atan2(right.y, right.x) * Mathf.Rad2Deg;
			UpdatePlates(pitch, gridAngle);
		}

		private void DisableSupportLayout()
		{
			Transform supportParent = null;
			for (int row = 1; row < board.gearsGrid.Count; row++)
			{
				var cells = board.gearsGrid[row]?.row;
				if (cells == null || cells.Count == 0 || !cells[0])
					continue;

				var parent = cells[0].transform.parent;
				if (parent && parent.TryGetComponent<HorizontalLayoutGroup>(out var horizontal))
					horizontal.enabled = false;
				supportParent ??= parent ? parent.parent : null;
			}

			if (supportParent && supportParent.TryGetComponent<VerticalLayoutGroup>(out var vertical))
				vertical.enabled = false;
		}

		private void UpdatePlates(float pitch, float gridAngle)
		{
			visited.Clear();
			for (int row = 0; row < board.gearsGrid.Count; row++)
			{
				var cells = board.gearsGrid[row]?.row;
				if (cells == null)
					continue;
				for (int col = 0; col < cells.Count; col++)
				{
					var cell = new Vector2Int(col, row);
					if (GetMountedGear(cell) && visited.Add(cell))
						AlignConnectedPlates(cell, pitch, gridAngle);
				}
			}
		}

		private void AlignConnectedPlates(Vector2Int first, float pitch, float gridAngle)
		{
			connected.Clear();
			queue.Enqueue(first);
			var driver = first;
			bool foundCore = false;
			while (queue.Count > 0)
			{
				var cell = queue.Dequeue();
				connected.Add(cell);
				if (!foundCore && GetMountedGear(cell) is CoreGears)
				{
					driver = cell;
					foundCore = true;
				}

				foreach (var direction in Neighbours)
				{
					var next = cell + direction;
					if (GetMountedGear(next) && visited.Add(next))
						queue.Enqueue(next);
				}
			}

			var driverGear = GetMountedGear(driver);
			float angle = driverGear.rotateIcon ? driverGear.rotateIcon.eulerAngles.z : gridAngle;
			foreach (var cell in connected)
			{
				var gear = GetMountedGear(cell);
				var plate = gear.imgGears.rectTransform;
				bool opposite = ((cell.x + cell.y - driver.x - driver.y) & 1) != 0;
				float phase = opposite ? 2f * gridAngle + HalfTooth - angle : angle;
				plate.rotation = Quaternion.Euler(0f, 0f, phase);
				Vector3 x = plate.TransformVector(Vector3.right);
				Vector3 y = plate.TransformVector(Vector3.up);
				float diameter = pitch * DiameterToPitch;
				plate.sizeDelta = new Vector2(diameter / Mathf.Max(.001f, x.magnitude),
					diameter / Mathf.Max(.001f, y.magnitude));
			}
		}

		private BaseGears GetMountedGear(Vector2Int cell)
		{
			if (cell.y < 0 || cell.y >= board.gearsGrid.Count ||
				board.gearsGrid[cell.y]?.row is not { } cells || cell.x < 0 || cell.x >= cells.Count)
				return null;
			var holder = cells[cell.x];
			var gear = holder ? holder.gears : null;
			return gear && gear.imgGears && gear.UsesRoundPlate && gear.transform.parent == Anchor(holder) ? gear : null;
		}

		private static Transform Anchor(BaseGearsHolder holder)
		{
			return holder.gearsHolder ? holder.gearsHolder : holder.transform;
		}
	}
}
