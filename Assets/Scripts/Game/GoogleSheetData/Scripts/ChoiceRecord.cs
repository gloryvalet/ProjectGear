using System.Collections.Generic;
using SimpleJSON;
using Sirenix.Serialization;

namespace GoogleSheetData.Scripts
{
	public class ChoiceRecord : IGoogleSheetParsable
	{
		public string Id;

		public string Text;

		[OdinSerialize]
		public Dictionary<string, int> RequiredStats;

		public List<string> SuccessCheck;

		public List<string> FailureCheck;

		public void FromGoogleSheetRow(JSONNode row)
		{
		}
	}
}
