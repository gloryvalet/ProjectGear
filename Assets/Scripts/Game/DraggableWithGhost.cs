using Manager;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DraggableWithGhost : MonoBehaviour
{
	[Header("Ghost Settings")]
	[Tooltip("Prefab của object sẽ được spawn khi kéo (ghost). Nếu để trống thì dùng chính object này làm mẫu.")]
	public GameObject ghostPrefab;

	[Tooltip("Offset giữa vị trí chuột và ghost")]
	public Vector2 dragOffset;

	private GameObject ghostInstance;

	private Camera mainCamera;

	private Vector3 mouseOffset;

	public int size;

	public PointPack pointPack;

	private void Awake()
	{
	}

	private void OnMouseDown()
	{
	}

	private void OnMouseDrag()
	{
	}

	private void OnMouseUp()
	{
	}

	private void SpawnGhost()
	{
	}

	private void DestroyGhost()
	{
	}

	private void ApplyGhostEffect(GameObject ghost)
	{
	}

	private Vector3 GetMouseWorldPosition()
	{
		return default;
	}

	private void OnDestroy()
	{
	}
}
