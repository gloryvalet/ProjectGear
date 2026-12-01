namespace Other
{
	public static class GameConstants
	{
		public class SpawnType
		{
			public const string Random = "Random";

			public const string Sequent = "Sequent";
		}

		public class BuyType
		{
			public const string Coin = "Coin";

			public const string Ads = "Ads";
		}

		public class CurrencyKey
		{
			public const string Ticket = "Ticket";

			public const string Coin = "Coin";

			public const string Diamond = "Diamond";

			public const string Energy = "Energy";
		}

		public class IAPPack
		{
			public const string StaterPack1 = "speed_up";

			public const string StaterPack2 = "speed_up";

			public const string GemPack1 = "gem_1";

			public const string GemPack2 = "gem_2";

			public const string GemPack3 = "gem_3";

			public const string GemPack4 = "gem_4";

			public const string GemPack5 = "gem_5";

			public const string GemPack6 = "gem_6";
		}

		public const string MainSceneName = "2.MainScene";

		public const string NoAdsKey = "NoAds";

		public const string GameSceneName = "3.GamePlayScene";

		public const string GamePlaySpeedUp = "GameSpeedUp";

		public const string AdsSpeedUpValue = "AdsSpeedUpValue";

		public const string AdsSpeedUpExpiry = "AdsSpeedUpExpiry";

		public static string GetProductId(IAPProductId id)
		{
			return id switch
			{
				IAPProductId.StaterPack1 => IAPPack.StaterPack1,
				IAPProductId.StaterPack2 => IAPPack.StaterPack2,
				IAPProductId.GemPack1 => IAPPack.GemPack1,
				IAPProductId.GemPack2 => IAPPack.GemPack2,
				IAPProductId.GemPack3 => IAPPack.GemPack3,
				IAPProductId.GemPack4 => IAPPack.GemPack4,
				IAPProductId.GemPack5 => IAPPack.GemPack5,
				IAPProductId.GemPack6 => IAPPack.GemPack6,
				_ => null
			};
		}
	}
}
