using System;
using System.Collections.Generic;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;
using UnityEngine;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class PhaseRecord : IGoogleSheetParsable
	{
		public string Id;

		public List<EnemyCount> Enemys = new List<EnemyCount>();

		public string SpawnType;

		public List<Vector2Int> NormalEnemyPos = new List<Vector2Int>();

		public List<Vector2Int> EliteEnemyPos = new List<Vector2Int>();

		public List<Vector2Int> BossEnemyPos = new List<Vector2Int>();

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			Enemys = ParseEnemies(Cell(row, 1));
			SpawnType = Cell(row, 2);
		}

		public List<EnemyCount> ParseEnemies(string raw, char pairSeparator = ',', char kvSeparator = ':')
		{
			var result = new List<EnemyCount>();
			foreach (var (key, value) in ParsePairs(raw, pairSeparator, kvSeparator))
			{
				if (int.TryParse(value, out int count))
				{
					result.Add(new EnemyCount { Id = key, Amount = count });
				}
			}
			return result;
		}
	}
}
