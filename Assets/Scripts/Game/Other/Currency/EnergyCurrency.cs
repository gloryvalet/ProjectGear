using Data;
using GameAction;
using Manager;
using Plugins.Tick;
using TMPro;

namespace Other.Currency
{
	public class EnergyCurrency : CurrencyView, ITickable
	{
		public int maxValue;

		public float recoveryTime;

		public TextMeshProUGUI tmpRecovery;

		private GameData gameData;

		protected override void Start()
		{
			base.Start();
			gameData = GameDataManager.Instance.GameData;
			GameManager.Instance.AddTick(this);
			CheckToRecovery();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (gameData != null && UnityEngine.Object.FindFirstObjectByType<GameManager>() is { } manager)
				manager.RemoveTick(this);
		}

		protected override void UpdateCurrency(UpdateCurrency obj)
		{
			base.UpdateCurrency(obj);
			if (obj.Key == key)
				CheckToRecovery();
		}

		private void CheckToRecovery()
		{
			if (UserData.GetCurrency(key) >= maxValue)
				gameData.IsRecovering = false;
			else if (!gameData.IsRecovering)
			{
				gameData.CurrentRecoveryTime = recoveryTime;
				gameData.IsRecovering = true;
			}
		}

		public void Tick()
		{
			if (tmpRecovery)
				tmpRecovery.text = gameData.IsRecovering ? gameData.CurrentRecoveryTime.ToMMSS() : string.Empty;
		}
	}
}
