using System;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class FragmentRecord : IGoogleSheetParsable
	{
		public string Id;

		public int Order;

		public string Name;

		public string Description;

		public string UnlockHint;

		public bool IsFree;

		public int BaseShard;

		public int BaseDiamond;

		public int MaxLevel;

		public string IconPath;

		public string BaseStatName;

		public float BaseStat;

		public float CalculationFactor;

		public int UnlockRequirement;

		public int UpgradeValue;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			Order = ParseInt(Cell(row, 1));
			Name = Cell(row, 2);
			Description = Cell(row, 3);
			UnlockHint = Cell(row, 4);
			IsFree = ParseBool(Cell(row, 5));
			BaseShard = ParseInt(Cell(row, 6));
			BaseDiamond = ParseInt(Cell(row, 7));
			MaxLevel = ParseInt(Cell(row, 8));
			IconPath = Cell(row, 9);
			BaseStatName = Cell(row, 10);
			BaseStat = ParseFloat(Cell(row, 11));
			CalculationFactor = ParseFloat(Cell(row, 12));
			UnlockRequirement = ParseInt(Cell(row, 13));
			UpgradeValue = ParseInt(Cell(row, 14));
		}

		public int GetRequireFragment(int targetLevel)
		{
			return BaseShard * (int)Math.Pow(1.35f, targetLevel);
		}

		public int GetRequiredDiamond(int targetLevel)
		{
			return BaseDiamond * (int)Math.Pow(1.28f, targetLevel);
		}

		public int GetCurrentBaseStat(int targetLevel)
		{
			return UpgradeValue * (targetLevel - 1);
		}
	}
}
