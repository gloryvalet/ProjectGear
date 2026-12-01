using UnityEngine;

namespace GoogleSheetData.Scripts.LevelDesigner
{
	[RequireComponent(typeof(BoxCollider2D))]
	public class DragOnYAxis2D : MonoBehaviour
	{
		[Header("Drag Settings")]
		[SerializeField]
		private LayerMask draggableLayerMask;

		[SerializeField]
		private float minY;

		[SerializeField]
		private float maxY;

		[SerializeField]
		private Camera mainCam;

		private bool isDragging;

		private Vector3 offset;

		private float startY;

		private void Update()
		{
		}

		private void HandleInput()
		{
		}

		private void TryStartDrag()
		{
		}

		private void DragObject()
		{
		}

		private void StopDrag()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
