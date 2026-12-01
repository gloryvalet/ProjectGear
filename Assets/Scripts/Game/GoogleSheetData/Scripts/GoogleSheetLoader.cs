using UnityEngine;

namespace GoogleSheetData.Scripts
{
	[CreateAssetMenu(fileName = "GoogleSheetLoader", menuName = "Tools/Google Sheet Loader")]
	public class GoogleSheetLoader : ScriptableObject
	{
		public string sheetID;

		public ScriptableObject[] googleDataAssets;
	}
}
