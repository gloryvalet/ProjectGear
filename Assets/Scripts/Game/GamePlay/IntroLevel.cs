using Cysharp.Threading.Tasks;
using DG.Tweening;
using Manager;
using TMPro;
using UnityEngine;
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine.UI;
#endif

namespace GamePlay
{
	public class IntroLevel : MonoBehaviour
	{
		public GameObject iconHard;

		public GameObject bossWarning;

		[SerializeField] private TextMeshProUGUI tmpTitle;

		public TextMeshProUGUI tmpRound;

		public CanvasGroup hardFade;

		public CanvasGroup canvasGroup;

		public CanvasGroup textGroup;

		public Material line;

		private void Start()
		{
#if UNITY_EDITOR
			UsePlayModeMaterial();
#endif
			var level = GameDataManager.Instance.GamePlaySessionData.levelRecord;
			if (tmpTitle)
				tmpTitle.text = $"LEVEL {level.Order}";
			tmpRound.text = level.Phases.Count == 1 ? "1 WAVE" : $"{level.Phases.Count} WAVES";
			canvasGroup.alpha = 0f;
			textGroup.alpha = 0f;
			bossWarning.SetActive(false);
			iconHard.SetActive(level.DifficultyType == "Hard");

			canvasGroup.DOFade(1f, 0.65f).OnComplete(() =>
			{
				textGroup.DOFade(1f, 0.35f);
				((RectTransform)textGroup.transform).DOAnchorPosX(0f, 0.75f).SetEase(Ease.OutBack);
			});
			Hide().Forget();
		}

#if UNITY_EDITOR
		// Keep the shared scrolling phase across scene loads without changing the authoring material.
		private static readonly Dictionary<Material, Material> playModeMaterials = new Dictionary<Material, Material>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetPlayModeMaterials()
		{
			foreach (Material material in playModeMaterials.Values)
			{
				if (material)
					DestroyImmediate(material);
			}
			playModeMaterials.Clear();
		}

		private void UsePlayModeMaterial()
		{
			if (!line)
				return;

			Material source = line;
			if (!playModeMaterials.TryGetValue(source, out Material material) || !material)
			{
				material = new Material(source) { hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild };
				playModeMaterials[source] = material;
			}

			foreach (Image image in bossWarning.GetComponentsInChildren<Image>(true))
			{
				if (image.material == source)
					image.material = material;
			}
			line = material;
		}
#endif

		private void OnDestroy()
		{
			canvasGroup.DOKill();
			textGroup.DOKill();
			textGroup.transform.DOKill();
			hardFade.DOKill();
		}

		private void Update()
		{
			if (line)
				line.mainTextureOffset -= new Vector2(Time.deltaTime, 0f);
		}

		public void CheckToInitBossWarning()
		{
			ShowBossWarning().Forget();
		}

		private async UniTask ShowBossWarning()
		{
			bossWarning.SetActive(true);
			GameDataManager.Instance.GamePlaySessionData.isDead = true;
			hardFade.DOFade(0.5f, 0f);
			hardFade.DOFade(1f, 0.75f).SetLoops(-5, LoopType.Yoyo);

			bool canceled = await UniTask.WaitForSeconds(5f, cancellationToken: destroyCancellationToken).SuppressCancellationThrow();
			if (canceled)
				return;

			hardFade.DOKill();
			bossWarning.SetActive(false);
			GameDataManager.Instance.GamePlaySessionData.isDead = false;
		}

		private async UniTask Hide()
		{
			bool canceled = await UniTask.WaitForSeconds(3f, cancellationToken: destroyCancellationToken).SuppressCancellationThrow();
			if (canceled)
				return;

			canvasGroup.DOFade(0f, 0.85f).OnComplete(() =>
			{
				canvasGroup.gameObject.SetActive(false);
				GamePlayManager.Instance.ShowOpeningSelection();
			});
		}
	}
}
