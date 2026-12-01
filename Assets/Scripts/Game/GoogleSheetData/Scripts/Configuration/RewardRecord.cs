using System;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class RewardRecord : IGoogleSheetParsable
	{
		public string Id;

		public string RewardType;

		public string IconPath;

		public int Amount;

		public string ItemId;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			RewardType = Cell(row, 1);
			IconPath = Cell(row, 2);
			Amount = ParseInt(Cell(row, 3));
			ItemId = Cell(row, 4);
		}
	}
}
