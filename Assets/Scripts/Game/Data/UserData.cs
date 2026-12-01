using System;
using System.Collections.Generic;
using Other;
using UnityEngine;

namespace Data
{
	public static class UserData
	{
		private const string UserLevelKey = "UserLevel";

		public static void SetUserLevelOrder(int level)
		{
			PlayerPrefs.SetInt(UserLevelKey, level);
		}

		public static void SetUsername(string username)
		{
			PlayerPrefs.SetString(PlayerPrefsKey.UsernameKey, username);
		}

		public static void SetSoundEnabled(bool isEnabled)
		{
			PlayerPrefs.SetInt("SoundEnabled", isEnabled ? 1 : 0);
		}

		public static void AddCurrency(int amount, string key = "Coin")
		{
			SetCurrency(key, GetCurrency(key) + amount);
		}

		public static void PayCurrency(int amount, string key = "Coin")
		{
			int balance = GetCurrency(key);
			if (balance >= amount)
				SetCurrency(key, balance - amount);
		}

		private static void SetCurrency(string key, int balance)
		{
			PlayerPrefs.SetInt(key, balance);
			global::GameAction.GameAction.Fire(new global::GameAction.UpdateCurrency { Key = key, Value = balance });
		}

		public static void SetMusicEnabled(bool isEnabled)
		{
			PlayerPrefs.SetInt("MusicEnabled", isEnabled ? 1 : 0);
		}

		public static void SetBool(string key, bool value)
		{
			PlayerPrefs.SetInt(key, value ? 1 : 0);
		}

		public static void SetList(List<string> list, string key)
		{
			PlayerPrefs.SetString(key, string.Join(",", list));
		}

		public static void SetList(List<int> list, string key)
		{
			PlayerPrefs.SetString(key, string.Join(",", list));
		}

		public static void AddFragment(string fragment, int amount)
		{
			PlayerPrefs.SetInt("fragment_" + fragment, GetFragment(fragment) + amount);
		}

		public static void PayFragment(string fragment, int amount)
		{
			string key = "fragment_" + fragment;
			if (PlayerPrefs.HasKey(key))
				PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key) - amount);
		}

		public static void AddFragmentLevel(string fragment, int amount, int limitLevel)
		{
			PlayerPrefs.SetInt("fragment_level_" + fragment, Mathf.Min(limitLevel, GetFragmentLevel(fragment) + amount));
		}

		public static void UnlockItem(string key)
		{
			PlayerPrefs.SetInt(key, 1);
		}

		public static void Save()
		{
			PlayerPrefs.Save();
		}

		public static bool IsNewDay(string source)
		{
			string key = "LastSaveDay_" + source;
			long today = DateTime.UtcNow.Date.ToBinary();
			if (long.TryParse(PlayerPrefs.GetString(key), out long stored) && stored == today)
				return false;

			PlayerPrefs.SetString(key, today.ToString());
			return true;
		}

		public static void SetToday(string source)
		{
			PlayerPrefs.SetString("LastSaveDay_" + source, DateTime.UtcNow.Date.ToBinary().ToString());
		}

		public static bool SpeedAvailable(out float speed)
		{
			speed = PlayerPrefs.GetFloat("GameSpeedUp", 0f);
			return speed > 0f || AdsSpeedAvailable(out speed);
		}

		public static void SetSpeed(float speed)
		{
			PlayerPrefs.SetFloat("GameSpeedUp", speed);
		}

		public static void SetAdsSpeed(float speed, float durationSeconds)
		{
			PlayerPrefs.SetFloat("AdsSpeedUpValue", speed);
			PlayerPrefs.SetString("AdsSpeedUpExpiry", DateTime.UtcNow.AddSeconds(durationSeconds).ToBinary().ToString());
			PlayerPrefs.Save();
		}

		public static bool AdsSpeedAvailable(out float speed)
		{
			speed = 0f;
			if (!long.TryParse(PlayerPrefs.GetString("AdsSpeedUpExpiry", string.Empty), out long value))
				return false;

			try
			{
				if (DateTime.UtcNow >= DateTime.FromBinary(value))
					return false;
			}
			catch (ArgumentException)
			{
				return false;
			}

			speed = PlayerPrefs.GetFloat("AdsSpeedUpValue", 0f);
			return speed > 0f;
		}

		public static void SetNoAds(bool owned)
		{
			PlayerPrefs.SetInt(GameConstants.NoAdsKey, owned ? 1 : 0);
			PlayerPrefs.Save();
		}

		public static bool HasNoAds()
		{
			return PlayerPrefs.GetInt(GameConstants.NoAdsKey, 0) == 1;
		}

		public static bool IsTutorial(string key)
		{
			return PlayerPrefs.HasKey(key);
		}

		public static void TutorialDone(string key)
		{
			PlayerPrefs.SetInt(key, 1);
		}

		public static string GetUsername()
		{
			return PlayerPrefs.GetString(PlayerPrefsKey.UsernameKey, "Guest");
		}

		public static int GetUserLevelOrder()
		{
			return PlayerPrefs.GetInt(UserLevelKey, 0);
		}

		public static int GetCurrency(string key = "Coin")
		{
			return PlayerPrefs.GetInt(key, 0);
		}

		public static bool IsEnoughCurrency(int amount, string key = "Coin")
		{
			return GetCurrency(key) >= amount;
		}

		public static bool IsSoundEnabled()
		{
			return PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
		}

		public static bool IsMusicEnabled()
		{
			return PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
		}

		public static bool GetBool(string key)
		{
			return PlayerPrefs.GetInt(key, 0) == 1;
		}

		public static List<string> GetList(string key)
		{
			string value = PlayerPrefs.GetString(key);
			return string.IsNullOrEmpty(value) ? new List<string>() : new List<string>(value.Split(','));
		}

		public static List<int> GetListInt(string key)
		{
			var result = new List<int>();
			foreach (string value in GetList(key))
				if (int.TryParse(value, out int number))
					result.Add(number);
			return result;
		}

		public static bool IsItemUnlocked(string key)
		{
			return PlayerPrefs.HasKey(key);
		}

		public static int GetFragment(string fragment)
		{
			return PlayerPrefs.GetInt("fragment_" + fragment, 0);
		}

		public static int GetFragmentLevel(string fragment)
		{
			string key = "fragment_level_" + fragment;
			if (!PlayerPrefs.HasKey(key))
				PlayerPrefs.SetInt(key, 1);

			return PlayerPrefs.GetInt(key);
		}
	}
}
