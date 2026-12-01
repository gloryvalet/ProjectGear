using System;
using SimpleJSON;

namespace GoogleSheetData.Scripts
{
	[Serializable]
	public class InventoryRecord : IGoogleSheetParsable
	{
		public string Id;

		public string Name;

		public string Description;

		public string IconPath;

		public void FromGoogleSheetRow(JSONNode row)
		{
		}
	}
}
