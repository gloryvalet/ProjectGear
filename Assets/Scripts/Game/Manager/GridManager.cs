using System.Collections.Generic;
using Enums;
using GoogleSheetData.Scripts.Configuration;
using Other;
using UnityEngine;

namespace Manager
{
	public class GridManager : MonoBehaviour
	{
		[Header("Grid Settings")]
		public GameObject gridPrefab;

		public int rows;

		public int columns;

		public float spacingX;

		public float spacingY;

		public Transform gridHolder;

		[Header("Formation")]
		public FormationType formationType;

		public SpawnPosition spawnPosition;

		private Dictionary<Vector2Int, PointPack> GridsDictionary = new Dictionary<Vector2Int, PointPack>();
		private readonly HashSet<Vector2Int> occupiedVirtualCells = new HashSet<Vector2Int>();

		public List<Vector2Int> GridsDictionary_GridsDictionary = new List<Vector2Int>();

		public List<PointPack> GridsDictionary_PointPack = new List<PointPack>();

		internal List<Vector2Int> FindNearEmptyCells(Vector2Int position, int count, float defenseY)
		{
			var result = new List<Vector2Int>(count);
			AddAvailableCell(position);
			for (int radius = 1; radius <= 29 && result.Count < count; radius++)
			{
				for (int row = -radius; row <= radius && result.Count < count; row++)
				{
					for (int column = -radius; column <= radius && result.Count < count; column++)
					{
						if (Mathf.Abs(row) == radius || Mathf.Abs(column) == radius)
							AddAvailableCell(position + new Vector2Int(row, column));
					}
				}
			}

			return result;

			void AddAvailableCell(Vector2Int candidate)
			{
				if (result.Count >= count || IsOccupied(candidate) ||
					!TryGetCellPosition(candidate, out Vector3 worldPosition) || worldPosition.y < defenseY)
					return;

				SetFill(candidate.x, candidate.y, true);
				result.Add(candidate);
			}
		}

		internal List<Vector2Int> FindFrontEmptyCells(Vector2Int position, float defenseY)
		{
			var result = new List<Vector2Int>(3);
			for (int offset = -1; offset <= 1; offset++)
			{
				var candidate = position + new Vector2Int(1, offset);
				if (!IsOccupied(candidate) && TryGetCellPosition(candidate, out Vector3 worldPosition) &&
					worldPosition.y >= defenseY)
					result.Add(candidate);
			}
			return result;
		}

		internal bool IsOccupied(Vector2Int position)
		{
			return GetPointPack(position)?.isFill ?? occupiedVirtualCells.Contains(position);
		}

		internal bool TryGetCellPosition(Vector2Int position, out Vector3 worldPosition)
		{
			GameObject point = GetGrid(position.x, position.y);
			if (point)
			{
				worldPosition = point.transform.position;
				return true;
			}

			GameObject top = GetGrid(0, position.y);
			GameObject next = GetGrid(1, position.y);
			if (top && next)
			{
				Vector3 origin = top.transform.position;
				worldPosition = origin + (next.transform.position - origin) * position.x;
				return true;
			}

			worldPosition = default;
			return false;
		}

		public void GenerateGrid()
		{
#if UNITY_EDITOR
			if (!Application.isPlaying)
			{
				const string action = "Generate Grid";
				UnityEditor.Undo.IncrementCurrentGroup();
				int group = UnityEditor.Undo.GetCurrentGroup();
				UnityEditor.Undo.SetCurrentGroupName(action);
				UnityEditor.Undo.RegisterCompleteObjectUndo(this, action);
				for (int index = gridHolder.childCount - 1; index >= 0; index--)
				{
					UnityEditor.Undo.DestroyObjectImmediate(gridHolder.GetChild(index).gameObject);
				}

				CreateGridPoints();
				foreach (PointPack point in GridsDictionary_PointPack)
				{
					UnityEditor.Undo.RegisterCreatedObjectUndo(point.point, action);
				}

				UnityEditor.Undo.CollapseUndoOperations(group);
				return;
			}
#endif

			gridHolder.DestroyAllChild();
			CreateGridPoints();
		}

		[ContextMenu("Generate Grid (Editor)")]
		public void GenerateGrid_Editor()
		{
#if UNITY_EDITOR
			GenerateGrid();
#endif
		}

		private void CreateGridPoints()
		{
			GridsDictionary.Clear();
			GridsDictionary_GridsDictionary.Clear();
			GridsDictionary_PointPack.Clear();
			Vector2 offset = CalculateOffset();
			for (int row = 0; row < rows; row++)
			{
				for (int col = 0; col < columns; col++)
				{
					Vector3 position = GetPosition(row, col) + (Vector3)offset;
					GameObject point = Instantiate(gridPrefab, position, gridPrefab.transform.rotation, gridHolder);
					point.transform.localPosition = position;
					point.name = $"Point_{row}_{col}";

					var key = new Vector2Int(row, col);
					GridsDictionary_GridsDictionary.Add(key);
					GridsDictionary_PointPack.Add(new PointPack { pos = key, point = point });
				}
			}
		}

		public void UpdateGridsDictionaryFromLists()
		{
			GridsDictionary.Clear();
			int count = Mathf.Min(GridsDictionary_GridsDictionary.Count, GridsDictionary_PointPack.Count);
			for (int index = 0; index < count; index++)
			{
				Vector2Int key = GridsDictionary_GridsDictionary[index];
				PointPack point = GridsDictionary_PointPack[index];
				point.pos = key;
				GridsDictionary.TryAdd(key, point);
			}
		}

		private Vector3 GetPosition(int row, int col)
		{
			float stagger = formationType == FormationType.Staggered && col % 2 == 1 ? spacingY * 0.5f : 0f;
			return new Vector3(col * spacingX, -row * spacingY - stagger, 0f);
		}

		private Vector2 CalculateOffset()
		{
			float width = (columns - 1) * spacingX;
			if (rows >= 2 && formationType == FormationType.Staggered)
				width += spacingX * 0.5f;
			float y = (rows - 1) * spacingY * 0.5f;

			switch (spawnPosition)
			{
				case SpawnPosition.Middle:
					return new Vector2(spacingX * 0.25f - width * 0.5f, y);
				case SpawnPosition.Left:
					return new Vector2(0f, y);
				case SpawnPosition.Right:
					return new Vector2(-width, y);
				default:
					return Vector2.zero;
			}
		}

		public GameObject GetGrid(int row, int col)
		{
			return GetPointPack(row, col)?.point;
		}

		public PointPack GetPointPack(int row, int col)
		{
			return GetPointPack(new Vector2Int(row, col));
		}

		public PointPack GetPointPack(Vector2Int key)
		{
			GridsDictionary.TryGetValue(key, out PointPack point);
			return point;
		}

		public PointPack GetPointPackByGameObject(GameObject pointGo)
		{
			foreach (PointPack point in GridsDictionary.Values)
			{
				if (point.point == pointGo)
					return point;
			}

			return null;
		}

		public void SetFill(int row, int col, bool isFill)
		{
			var position = new Vector2Int(row, col);
			PointPack point = GetPointPack(position);
			if (point != null)
				point.isFill = isFill;
			else if (isFill && col >= 0 && col < columns)
				occupiedVirtualCells.Add(position);
			else
				occupiedVirtualCells.Remove(position);
		}

		public void ResetAllGrid()
		{
			occupiedVirtualCells.Clear();
			foreach (PointPack point in GridsDictionary.Values)
			{
				point.isFill = false;
			}
		}

		public PointPack FindFirstEmptyCell(EnemyRecord enemyRecord, List<int> ignoreCol)
		{
			for (int row = rows - 1; row >= 0; row--)
			{
				for (int col = 0; col < columns; col++)
				{
					if (ignoreCol.Contains(col))
					{
						continue;
					}

					PointPack point = GetPointPack(row, col);
					if (point == null)
					{
						return null;
					}

					if (!point.isFill && CheckPointAvailable(point, enemyRecord.Size))
					{
						return point;
					}
				}
			}

			return null;
		}

		internal int GetRowAtPosition(Vector3 position, Vector2Int currentCell)
		{
			GameObject top = GetGrid(0, currentCell.y);
			GameObject next = GetGrid(1, currentCell.y);
			if (!top || !next)
				return currentCell.x;

			float topY = top.transform.position.y;
			float rowDistance = topY - next.transform.position.y;
			return Mathf.Approximately(rowDistance, 0f)
				? currentCell.x
				: Mathf.RoundToInt((topY - position.y) / rowDistance);
		}

		public void FillEnemy(Vector2Int position, int size)
		{
			var pattern = GetPattern(size, position.y);
			if (pattern == null)
				return;

			foreach (var (dx, dy) in pattern)
				SetFill(position.x + dx, position.y + dy, true);
		}

		public void FillEnemy(PointPack startCell, int size)
		{
			if (startCell == null)
			{
				return;
			}

			FillEnemy(startCell.pos, size);
		}

		public bool CheckPointAvailable(PointPack pointPack, int size)
		{
			var pattern = GetPattern(size, pointPack.pos.y);
			if (pattern == null)
			{
				return false;
			}

			var cells = new List<PointPack>(pattern.Length);
			foreach (var (dx, dy) in pattern)
			{
				PointPack point = GetPointPack(pointPack.pos.x + dx, pointPack.pos.y + dy);
				if (point == null || point.isFill)
				{
					return false;
				}

				cells.Add(point);
			}

			foreach (PointPack cell in cells)
			{
				cell.isFill = true;
			}

			return true;
		}

		public void RemovePointPack(PointPack pointPack, int size)
		{
			if (pointPack == null)
			{
				return;
			}

			var pattern = GetPattern(size, pointPack.pos.y);
			if (pattern == null)
			{
				return;
			}

			var cells = new List<PointPack>(pattern.Length);
			foreach (var (dx, dy) in pattern)
			{
				PointPack point = GetPointPack(pointPack.pos.x + dx, pointPack.pos.y + dy);
				if (point == null)
				{
					return;
				}

				cells.Add(point);
			}

			foreach (PointPack cell in cells)
			{
				cell.isFill = false;
			}

			pointPack.isFill = false;
		}

		private static readonly (int, int)[] SmallFootprint = new[] { (0, 0) };

		private static readonly (int, int)[] MediumOddFootprint = new[] { (0, 0), (-1, 0), (-2, 0), (0, -1), (-1, -1), (0, 1), (-1, 1) };

		private static readonly (int, int)[] MediumEvenFootprint = new[] { (0, 0), (-1, 0), (-2, 0), (-2, 1), (-2, -1), (-1, 1), (-1, -1) };

		private static readonly (int, int)[] LargeOddFootprint = new[]
		{
			(0, 0), (0, 1), (0, -1), (-1, 0), (-2, 0), (-3, 0), (-4, 0),
			(-1, -1), (-2, -1), (-3, -1), (-1, 1), (-2, 1), (-3, 1),
			(-1, -2), (-2, -2), (-3, -2), (-1, 2), (-2, 2), (-3, 2)
		};

		private static readonly (int, int)[] LargeEvenFootprint = new[]
		{
			(0, 0), (-1, 0), (-2, 0), (-3, 0), (-4, 0),
			(-1, -1), (-2, -1), (-3, -1), (-4, -1), (-1, 1), (-2, 1), (-3, 1), (-4, 1),
			(-1, -2), (-2, -2), (-3, -2), (-1, 2), (-2, 2), (-3, 2)
		};

		private static (int, int)[] GetPattern(int size, int column)
		{
			bool oddColumn = (column & 1) != 0;
			return size switch
			{
				1 => SmallFootprint,
				2 => oddColumn ? MediumOddFootprint : MediumEvenFootprint,
				3 => oddColumn ? LargeOddFootprint : LargeEvenFootprint,
				_ => null
			};
		}

		private (bool, bool) CheckAndFillCells(int baseRow, int baseCol, (int dx, int dy)[] pattern)
		{
			return default;
		}

		public void Reset()
		{
			ResetAllGrid();
		}

		public void ReleasePoint(EnemyPack enemy)
		{
			RemovePointPack(GetPointPack(enemy.gridPosition), enemy.record.Size);
		}
	}
}
