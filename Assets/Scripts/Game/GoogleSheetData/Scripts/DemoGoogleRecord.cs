using System;
using SimpleJSON;

namespace GoogleSheetData.Scripts
{
	[Serializable]
	public class DemoGoogleRecord : IGoogleSheetParsable
	{
		public string DemoClassId;

		public string DemoClassName;

		public void FromGoogleSheetRow(JSONNode row)
		{
		}
	}
}
