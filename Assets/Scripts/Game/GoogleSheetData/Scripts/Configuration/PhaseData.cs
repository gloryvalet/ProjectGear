using System.Collections.Generic;
using UnityEngine;

namespace GoogleSheetData.Scripts.Configuration
{
	[CreateAssetMenu(fileName = "PhaseData", menuName = "Tools/PhaseData")]
	public class PhaseData : BaseGoogleData<PhaseRecord>
	{
		public override void SetData(List<PhaseRecord> list)
		{
			if (data.Count > list.Count)
			{
				data.RemoveRange(list.Count, data.Count - list.Count);
			}

			for (int index = 0; index < list.Count; index++)
			{
				PhaseRecord row = list[index];
				if (index >= data.Count)
				{
					data.Add(row);
					continue;
				}

				PhaseRecord phase = data[index];
				phase.Id = row.Id;
				phase.Enemys = row.Enemys;
				phase.SpawnType = row.SpawnType;
			}
		}
	}
}
