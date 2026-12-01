using System;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class BulletEffectRecord : IGoogleSheetParsable
	{
		public string Id;

		public string Name;

		public string EffectPath;

		public float Damage;

		public float Duration;

		public string EffectType;

		public float Range;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			Name = Cell(row, 1);
			EffectPath = Cell(row, 2);
			Damage = ParseFloat(Cell(row, 3));
			Duration = ParseFloat(Cell(row, 4));
			EffectType = Cell(row, 5);
			Range = ParseFloat(Cell(row, 6));
		}
	}
}
