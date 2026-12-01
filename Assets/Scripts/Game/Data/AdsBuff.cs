using System;
using Manager;
using UnityEngine;

namespace Data
{
	[Serializable]
	public class AdsBuff
	{
		public float AdsBuffCoreGearSpeedReduction;

		public float AdsBuffHealth;

		public float AdsBuffDamage;

		private DateTime _healthStartTime;

		private DateTime _damageStartTime;

		private DateTime _speedStartTime;

		private float _healthDuration;

		private float _damageDuration;

		private float _speedDuration;

		private const string PREFIX = "AdsBuff_";

		public bool IsHealthActive => GetHealthRemaining() > 0f;

		public bool IsDamageActive => GetDamageRemaining() > 0f;

		public bool IsSpeedActive => GetSpeedRemaining() > 0f;

		public void ApplyHealthBuff(float amount, float duration)
		{
			AdsBuffHealth = amount;
			_healthStartTime = DateTime.Now;
			_healthDuration += duration;
			RecordClaim();
		}

		public void ApplyDamageBuff(float amount, float duration)
		{
			AdsBuffDamage = amount;
			_damageStartTime = DateTime.Now;
			_damageDuration += duration;
			RecordClaim();
		}

		public void ApplySpeedBuff(float amount, float duration)
		{
			AdsBuffCoreGearSpeedReduction = Mathf.Clamp01(amount);
			_speedStartTime = DateTime.Now;
			_speedDuration = duration;
			RecordClaim();
		}

		private void RecordClaim()
		{
			GameDataManager.Instance.GameData.UserBoosterCount++;
			Save();
		}

		public void Update()
		{
			DateTime now = DateTime.Now;
			if (_healthDuration > 0f && (now - _healthStartTime).TotalSeconds > _healthDuration)
			{
				AdsBuffHealth = 0f;
				_healthDuration = 0f;
			}
			if (_damageDuration > 0f && (now - _damageStartTime).TotalSeconds > _damageDuration)
			{
				AdsBuffDamage = 0f;
				_damageDuration = 0f;
			}
			if (_speedDuration > 0f && (now - _speedStartTime).TotalSeconds > _speedDuration)
			{
				AdsBuffCoreGearSpeedReduction = 0f;
				_speedDuration = 0f;
			}
		}

		public float GetHealthRemaining()
		{
			return GetRemaining(_healthStartTime, _healthDuration);
		}

		public float GetDamageRemaining()
		{
			return GetRemaining(_damageStartTime, _damageDuration);
		}

		public float GetSpeedRemaining()
		{
			return GetRemaining(_speedStartTime, _speedDuration);
		}

		private float GetRemaining(DateTime start, float duration)
		{
			if (duration <= 0f)
				return 0f;

			float remaining = duration - (float)(DateTime.Now - start).TotalSeconds;
			return remaining < 0f ? 0f : remaining;
		}

		public void Save()
		{
			SaveBuff("Health", _healthStartTime, _healthDuration, AdsBuffHealth);
			SaveBuff("Damage", _damageStartTime, _damageDuration, AdsBuffDamage);
			SaveBuff("Speed", _speedStartTime, _speedDuration, AdsBuffCoreGearSpeedReduction);
			PlayerPrefs.Save();
		}

		public void Load()
		{
			LoadBuff("Health", ref _healthStartTime, ref _healthDuration, ref AdsBuffHealth);
			LoadBuff("Damage", ref _damageStartTime, ref _damageDuration, ref AdsBuffDamage);
			LoadBuff("Speed", ref _speedStartTime, ref _speedDuration, ref AdsBuffCoreGearSpeedReduction);
		}

		private static void SaveBuff(string name, DateTime start, float duration, float value)
		{
			string key = PREFIX + name;
			PlayerPrefs.SetString(key + "Start", start.ToBinary().ToString());
			PlayerPrefs.SetFloat(key + "Dur", duration);
			PlayerPrefs.SetFloat(key + "Val", value);
		}

		private void LoadBuff(string name, ref DateTime start, ref float duration, ref float value)
		{
			string key = PREFIX + name;
			string startKey = key + "Start";
			if (!PlayerPrefs.HasKey(startKey))
				return;

			start = DateTime.FromBinary(long.Parse(PlayerPrefs.GetString(startKey)));
			duration = PlayerPrefs.GetFloat(key + "Dur");
			value = PlayerPrefs.GetFloat(key + "Val");
			if (GetRemaining(start, duration) <= 0f)
			{
				duration = 0f;
				value = 0f;
			}
		}
	}
}
