using System;
using System.Collections.Generic;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class EnemyRecord : IGoogleSheetParsable
	{
		public string Id;

		public string Name;

		public string IconPath;

		public string PrefabPath;

		public int Size;

		public int Stack;

		public int MaxHp;

		public int Coin;

		public int Experience;

		public List<string> KillRewards;

		public string SkillId;

		public float BodyRange;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			Name = Cell(row, 1);
			IconPath = Cell(row, 2);
			PrefabPath = Cell(row, 3);
			Size = ParseInt(Cell(row, 4));
			Stack = ParseInt(Cell(row, 5));
			MaxHp = ParseInt(Cell(row, 6));
			Coin = ParseInt(Cell(row, 7));
			Experience = ParseInt(Cell(row, 8));
			KillRewards = ParseList(Cell(row, 9));
			SkillId = Cell(row, 10);
			BodyRange = ParseFloat(Cell(row, 11));
		}
	}
}
