using UnityEngine;
using UnityEngine.UI;

namespace Other
{
	public class ResponsiveGrid : MonoBehaviour
	{
		public GridLayoutGroup grid;

		public RectTransform gridRect;

		public int columns;

		public float spacing;

		public float padding;

		public float minCellSize;

		private void Update()
		{
			if (!grid || !gridRect || columns <= 0)
				return;

			float availableWidth = gridRect.rect.width - 2f * padding - (columns - 1) * spacing;
			float cellWidth = Mathf.Max(availableWidth / columns, minCellSize);
			grid.cellSize = new Vector2(cellWidth, cellWidth * 1.355f);
		}
	}
}
