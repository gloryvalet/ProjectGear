using SimpleJSON;

namespace GoogleSheetData.Scripts
{
	public interface IGoogleSheetParsable
	{
		void FromGoogleSheetRow(JSONNode row);
	}
}
