using System.Collections.Generic;
using GoogleSheetData.Scripts.Configuration;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GoogleSheetData.Scripts.LevelDesigner
{
	public class LevelDesigner : MonoBehaviour
	{
		public PhaseData phaseData;

		public PhasePrefab phasePrefab;

		public Transform phaseHolder;

		public GridManager gridManager;

		public Button btnShowListPhase;

		public TextMeshProUGUI tmpButton;

		private bool isShow;

		public GameObject normalEnemy;

		public GameObject eliteEnemy;

		public GameObject bossEnemy;

		private PhaseRecord currentPhaseRecord;

		public static LevelDesigner Instance;

		public LayerMask pointPackLayer;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void InitPhase()
		{
		}

		private void InitButtons()
		{
		}

		private void OnOffPhaseList()
		{
		}

		private void OnClickPhase(PhaseRecord obj)
		{
		}

		private void OnDestroy()
		{
		}

		private void InitEnemies()
		{
		}

		private void InitEnemy(GameObject prefab, List<Vector2Int> posList, int size)
		{
		}

		private void InitEnemy(GameObject prefab, int size, PointPack pointPack)
		{
		}

		public void RemoveFormData(PointPack pointPack, int size)
		{
		}

		private void Save()
		{
		}

		public void DropEnemy(int size, Vector2 position)
		{
		}

		private GameObject FindPoint(Vector2 position)
		{
			return null;
		}
	}
}
