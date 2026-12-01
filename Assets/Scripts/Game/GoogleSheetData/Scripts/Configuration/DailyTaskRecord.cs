using System;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class DailyTaskRecord : IGoogleSheetParsable
	{
		public string Id;

		public string Name;

		public string RewardCurrencyKey;

		public int RewardAmount;

		public string QuestType;

		public int RequireAmount;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			Name = Cell(row, 1);
			RewardCurrencyKey = Cell(row, 2);
			RewardAmount = ParseInt(Cell(row, 3));
			QuestType = Cell(row, 4);
			RequireAmount = ParseInt(Cell(row, 5));
		}
	}
}
