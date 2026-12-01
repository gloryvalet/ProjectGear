using System;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class EnemySkillRecord : IGoogleSheetParsable
	{
		public string Id;

		public string SkillAddress;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			SkillAddress = Cell(row, 1);
		}
	}
}
