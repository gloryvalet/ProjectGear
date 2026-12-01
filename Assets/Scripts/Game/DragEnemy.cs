using Manager;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DragEnemy : MonoBehaviour
{
	[Header("Enemy Settings")]
	public int size;

	private bool isDragging;

	private Vector2 offset;

	private Camera mainCamera;

	private int enemyLayer;

	private const string ENEMY_LAYER_NAME = "EnemyCollider";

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
}
