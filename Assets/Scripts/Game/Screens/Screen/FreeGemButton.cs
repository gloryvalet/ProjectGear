using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class FreeGemButton : MonoBehaviour
	{
		public GameObject lockState;
		public GameObject unlockState;
		public GameObject claimedState;
		public Button btnClaim;
		public TextMeshProUGUI tmpAmount;
		public int amount;
		public int currentIndex;

		private FreeGemsPopup popup;

		public void InitByState(FreeGemButtonState state, int index, FreeGemsPopup popup)
		{
			this.popup = popup;
			currentIndex = index;
			lockState.SetActive(state == FreeGemButtonState.Lock);
			unlockState.SetActive(state == FreeGemButtonState.Unlock);
			claimedState.SetActive(state == FreeGemButtonState.Claimed);
			btnClaim.onClick.RemoveAllListeners();
			tmpAmount.text = amount.ToString();
			if (state == FreeGemButtonState.Unlock)
				btnClaim.onClick.AddListener(OnClickClaim);
		}

		private void OnClickClaim()
		{
			unlockState.SetActive(false);
			claimedState.SetActive(true);
			btnClaim.onClick.RemoveAllListeners();
			popup.OnClickClaim(this);
			UserData.AddCurrency(amount, "Diamond");
		}
	}
}
