using System.Collections.Generic;
using SimpleJSON;
using Sirenix.Serialization;

namespace GoogleSheetData.Scripts
{
	public class GameEventRecord : IGoogleSheetParsable
	{
		public string Id;

		public int Day;

		public string Slot;

		public string Type;

		public List<string> RequiredTags;

		public List<string> ExcludedTags;

		[OdinSerialize]
		public Dictionary<string, int> RequiredStats;

		public List<string> NextTags;

		[OdinSerialize]
		public Dictionary<string, int> StatChanges;

		public string PlaceHolder;

		public string ItemId;

		public List<int> ChatId;

		public List<int> ChoiceId;

		public void FromGoogleSheetRow(JSONNode row)
		{
		}
	}
}
