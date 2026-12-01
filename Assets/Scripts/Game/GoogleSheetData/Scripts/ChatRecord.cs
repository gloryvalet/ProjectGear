using System;
using SimpleJSON;

namespace GoogleSheetData.Scripts
{
	[Serializable]
	public class ChatRecord : IGoogleSheetParsable
	{
		public string Id;

		public string Text;

		public bool IsMy;

		public void FromGoogleSheetRow(JSONNode row)
		{
		}
	}
}
