using Cysharp.Threading.Tasks;
using GameAction;
using Manager;
using Screens.Common;
using Screens.Manager;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class StoreScreen : BaseScreen
	{
		public Button btnBack;
		public StoreItemPack[] storeItemPacks;
		public StoreGemItem[] storeGemItems;

		protected override void Initialize()
		{
			btnBack.onClick.RemoveListener(OnClickBack);
			btnBack.onClick.AddListener(OnClickBack);
			foreach (var pack in storeItemPacks)
			{
				pack.btnBuy.onClick.RemoveListener(NotifyUnavailable);
				pack.btnBuy.onClick.AddListener(NotifyUnavailable);
			}
		}

		public override void OpenScreen()
		{
			EnsureInitialized();
			base.OpenScreen();
			for (int i = 0; i < storeItemPacks.Length; i++)
				storeItemPacks[i].OnOpen(0.1f * i);
			for (int i = 0; i < storeGemItems.Length; i++)
				storeGemItems[i].OnOpen(0.1f * i);
		}

		private void OnClickBack()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				ScreenManager.Instance.OpenScreen<MainScreen>().Forget();
		}

		internal static void NotifyUnavailable()
		{
			if (!GameDataManager.Instance.GameData.IsDoubleClick())
				global::GameAction.GameAction.Fire(new ShowToastSignal { Content = "This Bundle Is Not Available Yet" });
		}
	}
}
