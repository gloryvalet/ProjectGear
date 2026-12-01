using System;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class GearsRecord : IGoogleSheetParsable
	{
		public string Id;

		public string Name;

		public string Description;

		public int Level;

		public string MergeId;

		public float FillToActive;

		public string ActiveObjectPath;

		public string GearsType;

		public string BuyType;

		public int Price;

		public int Sell;

		public float Power;

		public string WeaponId;

		public string FragmentId;

		public int VirtualPower;

		public string MergeTip;

		public string NewTip;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			Name = Cell(row, 1);
			Description = Cell(row, 2);
			Level = ParseInt(Cell(row, 3));
			MergeId = Cell(row, 4);
			FillToActive = ParseInt(Cell(row, 5));
			ActiveObjectPath = Cell(row, 6);
			GearsType = Cell(row, 7);
			BuyType = Cell(row, 8);
			Price = ParseInt(Cell(row, 9));
			Sell = ParseInt(Cell(row, 10));
			Power = ParseFloat(Cell(row, 11));
			WeaponId = Cell(row, 12);
			FragmentId = Cell(row, 13);
			VirtualPower = ParseInt(Cell(row, 14));
			MergeTip = Cell(row, 15);
			NewTip = Cell(row, 16);
		}
	}
}
