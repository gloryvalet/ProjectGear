using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Enums;
using UnityEngine;

namespace Gear
{
	public class GearsManager : MonoBehaviour
	{
		public List<GearsGridRow> gearsGrid;

		public List<BaseGearsHolder> activeGears;

		public List<CoreGears> coreGears;

		public Transform draggingHolder;

		public static GearsManager instance;

		internal GearChainVisual ChainVisual { get; private set; }
		private GearBoardGeometry boardGeometry;

		private void Awake()
		{
			instance = this;
			ChainVisual = new GearChainVisual(this);
			boardGeometry = new GearBoardGeometry(this);
			activeGears ??= new List<BaseGearsHolder>();
			coreGears ??= new List<CoreGears>();
		}

		private void Start()
		{
			Canvas.ForceUpdateCanvases();
			boardGeometry.Update();
		}

		private void LateUpdate()
		{
			boardGeometry.Update();
			ChainVisual.Update();
		}

		private void OnDestroy()
		{
			ChainVisual.Dispose();
			foreach (CoreGears core in coreGears)
			{
				if (core)
					core.OnCoreGearsActive = null;
			}
			if (instance == this)
				instance = null;
		}

		public void AddCoreGear(CoreGears core)
		{
			if (!core || coreGears.Contains(core))
				return;

			coreGears.Add(core);
			core.OnCoreGearsActive = OnGearsActive;
		}

		public void RemoveCoreGear(CoreGears core)
		{
			if (coreGears.Remove(core) && core)
				core.OnCoreGearsActive = null;
		}

		public void HideAllGears()
		{
		}

		public void ShowAllGears()
		{
		}

		private async void OnGearsActive(CoreGears coreGear, Direction direction)
		{
			var start = coreGear.currentHolder;
			await UniTask.DelayFrame(1, PlayerLoopTiming.Update);
			if (!this || !coreGear || !start || coreGear.currentHolder != start || start.gears != coreGear)
				return;

			FindActiveGears(start, direction, showPower: true);
			ActiveAllGears(coreGear);
		}

		private void ActiveAllGears(CoreGears coreGear)
		{
			double connectedPower = 0d;
			foreach (BaseGearsHolder holder in activeGears)
				connectedPower += holder.gears.gearsRecord?.Power ?? 0f;

			float power = (coreGear.gearsRecord?.Power ?? 0f) + (float)connectedPower;
			foreach (BaseGearsHolder holder in activeGears)
			{
				if (holder.gears && !(holder.gears is CoreGears))
					holder.gears.TriggerGears(power);
			}
		}

		public void FindActiveGears(BaseGearsHolder startGearHolder, Direction direction, bool showPower = false)
		{
			activeGears.Clear();
			if (!startGearHolder || !startGearHolder.IsAddGear ||
				!TryGetGearPosition(startGearHolder, out int row, out int col))
				return;

			switch (direction)
			{
				case Direction.Left: col--; break;
				case Direction.Right: col++; break;
				case Direction.Bottom: row++; break;
				case Direction.Top: row--; break;
			}

			DFS(startGearHolder, row, col, showPower, 0);
		}

		private void DFS(BaseGearsHolder startGearHolder, int r, int c, bool showPower, int distance)
		{
			if (!IsValidCell(r, c))
				return;

			BaseGearsHolder holder = gearsGrid[r].row[c];
			if (!holder || holder == startGearHolder || !holder.IsAddGear ||
				holder.gears is CoreGears || activeGears.Contains(holder))
				return;

			activeGears.Add(holder);
			holder.AddGearToRotateSystem(startGearHolder);
			if (showPower)
				ChainVisual.Power(startGearHolder.gears, holder.gears, distance);
			DFS(holder, r - 1, c, showPower, distance + 1);
			DFS(holder, r + 1, c, showPower, distance + 1);
			DFS(holder, r, c - 1, showPower, distance + 1);
			DFS(holder, r, c + 1, showPower, distance + 1);
		}

		private bool IsValidCell(int r, int c)
		{
			return r >= 0 && r < gearsGrid.Count && gearsGrid[r]?.row != null &&
				c >= 0 && c < gearsGrid[r].row.Count;
		}

		private bool TryGetGearPosition(BaseGearsHolder target, out int row, out int col)
		{
			for (row = 0; row < gearsGrid.Count; row++)
			{
				col = gearsGrid[row]?.row?.IndexOf(target) ?? -1;
				if (col >= 0)
					return true;
			}

			col = -1;
			return false;
		}

		public void HighlightGears(BaseGears gear)
		{
			if (!gear || gear is not BaseGearsMotion || gearsGrid == null)
				return;

			bool attack = gear is BaseGearAttack;
			int firstRow = attack ? 0 : 1;
			int endRow = attack ? Mathf.Min(1, gearsGrid.Count) : gearsGrid.Count;
			for (int index = firstRow; index < endRow; index++)
			{
				var row = gearsGrid[index]?.row;
				if (row == null)
					continue;
				foreach (var holder in row)
				{
					if (holder)
						holder.HighlightGear(gear);
				}
			}
		}

		public void UnHighlightGears()
		{
			if (gearsGrid == null)
				return;

			foreach (var row in gearsGrid)
			{
				if (row?.row == null)
					continue;
				foreach (var holder in row.row)
				{
					if (holder)
						holder.UnHighlightGear();
				}
			}
		}
	}
}
