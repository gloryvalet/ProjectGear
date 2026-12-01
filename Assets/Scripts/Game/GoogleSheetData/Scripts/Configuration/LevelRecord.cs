using System;
using System.Collections.Generic;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class LevelRecord : IGoogleSheetParsable
	{
		public string Id;

		public int Order;

		public string DifficultyType;

		public List<string> Phases;

		public int MaxLevel;

		public List<string> UpgradeIds;

		public string FirstUpgrade;

		public int StartCoin;

		public List<string> WinRewardId;

		public List<string> LoseRewardId;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			Order = ParseInt(Cell(row, 1));
			DifficultyType = Cell(row, 2);
			Phases = ParseList(Cell(row, 3));
			MaxLevel = ParseInt(Cell(row, 4));
			UpgradeIds = ParseList(Cell(row, 5));
			FirstUpgrade = Cell(row, 6);
			StartCoin = ParseInt(Cell(row, 7));
			WinRewardId = ParseList(Cell(row, 8));
			LoseRewardId = ParseList(Cell(row, 9));
		}
	}
}
