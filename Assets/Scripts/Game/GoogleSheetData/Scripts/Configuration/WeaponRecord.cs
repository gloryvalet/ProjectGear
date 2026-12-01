using System;
using SimpleJSON;
using static GoogleSheetData.Scripts.GoogleSheetParser;

namespace GoogleSheetData.Scripts.Configuration
{
	[Serializable]
	public class WeaponRecord : IGoogleSheetParsable
	{
		public string Id;

		public string Name;

		public string AdddressPath;

		public int AttackBase;

		public int Speed;

		public bool CanPierce;

		public string DamageType;

		public float Range;

		public float Duration;

		public float PenetrationLengthMultiplier;

		public int DamageElements;

		public int CriticalRate;

		public int PathType;

		public string EffectId;

		public float BulletSize;

		public void FromGoogleSheetRow(JSONNode row)
		{
			Id = Cell(row, 0);
			Name = Cell(row, 1);
			AdddressPath = Cell(row, 2);
			AttackBase = ParseInt(Cell(row, 3));
			Speed = ParseInt(Cell(row, 4));
			CanPierce = ParseBool(Cell(row, 5));
			DamageType = Cell(row, 6);
			Range = ParseFloat(Cell(row, 7));
			Duration = ParseFloat(Cell(row, 8));
			PenetrationLengthMultiplier = ParseFloat(Cell(row, 9));
			DamageElements = ParseInt(Cell(row, 10));
			CriticalRate = ParseInt(Cell(row, 11));
			PathType = ParseInt(Cell(row, 12));
			EffectId = Cell(row, 13);
			BulletSize = ParseFloat(Cell(row, 14));
		}
	}
}
