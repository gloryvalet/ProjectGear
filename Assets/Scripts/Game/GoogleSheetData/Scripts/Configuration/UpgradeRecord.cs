using System;
using System.Collections.Generic;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class UpgradeRecord : IGoogleSheetParsable
	{
		public string Id;

		public int GamePlayExperiencePerLevel;

		public List<SlotRecord> Slot1Record;

		public List<SlotRecord> Slot2Record;

		public List<SlotRecord> Slot3Record;

		public List<SlotRecord> Slot4Record;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			GamePlayExperiencePerLevel = ParseInt(Cell(row, 1));
			Slot1Record = ParseSlotRecord(Cell(row, 2));
			Slot2Record = ParseSlotRecord(Cell(row, 3));
			Slot3Record = ParseSlotRecord(Cell(row, 4));
			Slot4Record = ParseSlotRecord(Cell(row, 5));
		}

		public List<SlotRecord> ParseSlotRecord(string raw, char pairSeparator = ',', char kvSeparator = ':')
		{
			var result = new List<SlotRecord>();
			foreach (var (key, value) in ParsePairs(raw, pairSeparator, kvSeparator))
			{
				if (int.TryParse(value, out int count))
				{
					result.Add(new SlotRecord { GearId = key, Weight = count });
				}
			}
			return result;
		}
	}
}
