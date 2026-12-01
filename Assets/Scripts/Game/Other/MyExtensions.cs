using Data;

using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using GoogleSheetData.Scripts.Configuration;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Other
{
	public static class MyExtensions
	{
		public enum RoundMode
		{
			Floor = 0,
			Round = 1,
			Ceil = 2
		}

		private static readonly (int value, string symbol)[] RomanNumerals =
		{
			(1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
			(100, "C"), (90, "XC"), (50, "L"), (40, "XL"),
			(10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")
		};

		public static bool IsNullOrEmpty(this string stringToCheck)
		{
			return string.IsNullOrEmpty(stringToCheck);
		}

		public static bool AreAllElementsInOtherList<T>(this List<T> listA, List<T> listB)
		{
			return false;
		}

		public static bool HasAnyElementInOtherList<T>(this List<T> listA, List<T> listB)
		{
			return false;
		}

		public static void DestroyAllChild(this Transform parent)
		{
			if (parent == null)
				return;

			for (int index = parent.childCount - 1; index >= 0; index--)
			{
				UnityEngine.Object.Destroy(parent.GetChild(index).gameObject);
			}
		}

		public static async UniTask LoadScene(string sceneName)
		{
			AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
			operation.allowSceneActivation = false;
			try
			{
				await UniTask.WaitUntil(() => operation.progress >= 0.9f);
			}
			finally
			{
				operation.allowSceneActivation = true;
			}

			await operation.ToUniTask();

			Scene scene = SceneManager.GetSceneByName(sceneName);
			if (scene.IsValid() && scene.isLoaded)
			{
				SceneManager.SetActiveScene(scene);
			}
			else
			{
				Debug.LogError($"Could not activate the loaded scene \"{sceneName}\".");
			}
		}

		public static void Shuffle<T>(this List<T> list)
		{
		}

		public static T GetRandomByWeight<T>(Dictionary<T, int> weights)
		{
			if (weights == null || weights.Count == 0)
				throw new ArgumentException("At least one weighted entry is required.", nameof(weights));

			int totalWeight = 0;
			foreach (int weight in weights.Values)
				totalWeight += Mathf.Max(0, weight);
			if (totalWeight <= 0)
				throw new ArgumentException("At least one weight must be positive.", nameof(weights));

			int choice = UnityEngine.Random.Range(0, totalWeight);
			foreach (var entry in weights)
			{
				choice -= Mathf.Max(0, entry.Value);
				if (choice < 0)
					return entry.Key;
			}
			throw new InvalidOperationException("The weighted choice exceeded the total weight.");
		}

		public static string ToRoman(this int number)
		{
			if (number < 1)
				return string.Empty;

			var result = new StringBuilder();
			foreach (var (value, symbol) in RomanNumerals)
			{
				while (number >= value)
				{
					result.Append(symbol);
					number -= value;
				}
			}
			return result.ToString();
		}

		public static T GetRandomElement<T>(this List<T> list)
		{
			return default;
		}

		public static int DamageByCriticalRate(this int baseDamage, int criticalRate, out bool isCritical)
		{
			isCritical = UnityEngine.Random.Range(0, 100) < criticalRate;
			return baseDamage << (isCritical ? 1 : 0);
		}

		public static string ToMMSS(this float seconds, RoundMode roundMode = RoundMode.Floor)
		{
			int total = roundMode switch
			{
				RoundMode.Round => Mathf.RoundToInt(seconds),
				RoundMode.Ceil => Mathf.CeilToInt(seconds),
				_ => Mathf.FloorToInt(seconds)
			};
			return $"{total / 60}:{total % 60:00}";
		}

		public static FragmentState FindFragmentState(FragmentRecord fragmentRecord, int fragmentLevel)
		{
			if (!fragmentRecord.IsFree && !UserData.IsItemUnlocked(fragmentRecord.Id))
				return FragmentState.Lock;
			return fragmentLevel >= fragmentRecord.MaxLevel ? FragmentState.MaxLevel : FragmentState.Progress;
		}

		public static void PlayCollectAnimation(Transform coinTrans, Transform target, float randomDelayRange = 0.35f, Action onComplete = null)
		{
			Vector3 jumpTarget = coinTrans.position + (Vector3)(UnityEngine.Random.insideUnitCircle * 1.8f);
			DOTween.Sequence().SetRecyclable(true).SetLink(coinTrans.gameObject)
				.Append(coinTrans.DOJump(jumpTarget, 2f, 1, 0.45f).SetEase(Ease.OutQuad))
				.AppendInterval(0.5f)
				.AppendCallback(FlyToTarget)
				.Play();

			void FlyToTarget()
			{
				Vector3 destination = target.position;
				Vector3 recoil = coinTrans.position - (destination - coinTrans.position).normalized * 1.25f;
				DOTween.Sequence().SetRecyclable(true).SetLink(coinTrans.gameObject)
					.Append(coinTrans.DOMove(recoil, 0.12f).SetEase(Ease.OutQuad))
					.Append(coinTrans.DOMove(destination, 0.75f).SetEase(Ease.OutSine))
					.OnComplete(() =>
					{
						DOVirtual.DelayedCall(0.01f, () =>
						{
							if (coinTrans && coinTrans.gameObject.activeSelf)
								coinTrans.gameObject.Despawn();
						}, ignoreTimeScale: true).SetLink(coinTrans.gameObject);
						onComplete?.Invoke();
					});
			}
		}
	}
}
