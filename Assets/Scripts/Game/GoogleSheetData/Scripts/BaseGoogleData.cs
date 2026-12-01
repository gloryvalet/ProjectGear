using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace GoogleSheetData.Scripts
{
	public abstract class BaseGoogleData<T> : SerializedScriptableObject where T : IGoogleSheetParsable
	{
		public List<T> data = new List<T>();

		public virtual void SetData(List<T> list)
		{
			data = list;
		}

		public List<T> GetData()
		{
			return data;
		}
	}
}
