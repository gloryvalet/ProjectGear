using System;
using SimpleJSON;

namespace GoogleSheetData.Scripts
{
	[Serializable]
	public class CharacterRecord : IGoogleSheetParsable
	{
		public string Id;

		public string Name;

		public string Summary;

		public string AvatarPath;

		public string EyePath;

		public string PhoneNumber;

		public void FromGoogleSheetRow(JSONNode row)
		{
		}
	}
}
