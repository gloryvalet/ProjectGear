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

		public List<Vector2Int> GridsDictionary_GridsDictionary = new List<Vector2Int>();

		public List<PointPack> GridsDictionary_PointPack = new List<PointPack>();

		public List<PointPack> FindNearEmptyPoint(Vector2Int point, int findCount)
		{
			var result = new List<PointPack>();
			if (findCount <= 0)
				return result;

			var center = GetPointPack(point);
			if (center != null && !center.isFill)
				result.Add(center);

			for (int radius = 1; radius <= 29 && result.Count < findCount; radius++)
			{
				for (int row = -radius; row <= radius && result.Count < findCount; row++)
				{
					for (int column = -radius; column <= radius && result.Count < findCount; column++)
					{
						if (row == 0 && column == 0)
							continue;
						var candidate = GetPointPack(point.x + row, point.y + column);
						if (candidate == null || candidate.isFill)
							continue;
						candidate.isFill = true;
						result.Add(candidate);
					}
				}
			}
			return result;
		}

		public List<PointPack> FindFrontEmptyPoint(Vector2Int point)
		{
			var result = new List<PointPack>(3);
			for (int columnOffset = -1; columnOffset <= 1; columnOffset++)
			{
				var candidate = GetPointPack(point.x + 1, point.y + columnOffset);
				if (candidate != null)
					result.Add(candidate);
			}
			return result;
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
			PointPack point = GetPointPack(row, col);
			if (point != null)
			{
				point.isFill = isFill;
			}
		}

		public void ResetAllGrid()
		{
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

		public void FillEnemy(Vector2Int position, int size)
		{
			FillEnemy(GetPointPack(position), size);
		}

		public void FillEnemy(PointPack startCell, int size)
		{
			if (startCell == null)
			{
				return;
			}

			var pattern = GetPattern(size, startCell.pos.x, startCell.pos.y);
			if (pattern == null)
			{
				return;
			}

			foreach (var (dx, dy) in pattern)
			{
				PointPack point = GetPointPack(startCell.pos.x + dx, startCell.pos.y + dy);
				if (point == null || point.isFill)
				{
					break;
				}

				point.isFill = true;
			}
		}

		public bool CheckPointAvailable(PointPack pointPack, int size)
		{
			var pattern = GetPattern(size, pointPack.pos.x, pointPack.pos.y);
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

			var pattern = GetPattern(size, pointPack.pos.x, pointPack.pos.y);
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

		private (int, int)[] GetPattern(int size, int x, int y)
		{
			bool oddColumn = (y & 1) != 0;
			switch (size)
			{
				case 1:
					return new[] { (0, 0) };
				case 2 when oddColumn:
					return new[] { (0, 0), (-1, 0), (-2, 0), (0, -1), (-1, -1), (0, 1), (-1, 1) };
				case 2:
					return new[] { (0, 0), (-1, 0), (-2, 0), (-2, 1), (-2, -1), (-1, 1), (-1, -1) };
				case 3 when oddColumn:
					return new[]
					{
						(0, 0), (0, 1), (0, -1), (-1, 0), (-2, 0), (-3, 0), (-4, 0),
						(-1, -1), (-2, -1), (-3, -1), (-1, 1), (-2, 1), (-3, 1),
						(-1, -2), (-2, -2), (-3, -2), (-1, 2), (-2, 2), (-3, 2)
					};
				case 3:
					return new[]
					{
						(0, 0), (-1, 0), (-2, 0), (-3, 0), (-4, 0),
						(-1, -1), (-2, -1), (-3, -1), (-4, -1), (-1, 1), (-2, 1), (-3, 1), (-4, 1),
						(-1, -2), (-2, -2), (-3, -2), (-1, 2), (-2, 2), (-3, 2)
					};
				default:
					return null;
			}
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
