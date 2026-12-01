using System.Collections.Generic;
using SimpleJSON;
using Sirenix.Serialization;

namespace GoogleSheetData.Scripts
{
	public class ChoiceResult : IGoogleSheetParsable
	{
		public string Id;

		public string Tag;

		[OdinSerialize]
		public Dictionary<string, int> Stats;

		public string PlaceHolder;

		public void FromGoogleSheetRow(JSONNode row)
		{
		}
	}
}
