using Cysharp.Threading.Tasks;
using DG.Tweening;
using Other;
using UnityEngine;
using UnityEngine.UI;

namespace Manager
{
	public class TransitionManager : MonoSingleton<TransitionManager>
	{
		public CanvasGroup bg;

		public Image backBg;

		private Tween foregroundFade;
		private Tween backgroundFade;
		private Tween foregroundReset;
		private Tween backgroundReset;

		public UniTask Intro(float duration, float delay = 0f)
		{
			foregroundFade?.Kill();
			foregroundReset?.Kill();
			foregroundReset = bg.DOFade(0f, 0f).SetLink(bg.gameObject);
			bg.gameObject.SetActive(true);
			foregroundFade = bg.DOFade(1f, duration).SetDelay(delay).SetLink(bg.gameObject);
			return UniTask.WaitForSeconds(duration + delay);
		}

		public async UniTask Outro(float duration, float delay = 0f)
		{
			foregroundFade?.Kill();
			Tween fade = bg.DOFade(0f, duration).SetDelay(delay).SetLink(bg.gameObject);
			foregroundFade = fade;
			await UniTask.WaitForSeconds(duration + delay);
			if (bg && foregroundFade == fade)
			{
				bg.gameObject.SetActive(false);
			}
		}

		public UniTask IntroBlack(float duration, float delay = 0f)
		{
			backgroundFade?.Kill();
			backgroundReset?.Kill();
			backgroundReset = backBg.DOFade(0f, 0f).SetLink(backBg.gameObject);
			backBg.gameObject.SetActive(true);
			backgroundFade = backBg.DOFade(1f, duration).SetDelay(delay).SetLink(backBg.gameObject);
			return UniTask.WaitForSeconds(duration + delay);
		}

		public async UniTask OutroBlack(float duration, float delay = 0f)
		{
			backgroundFade?.Kill();
			Tween fade = backBg.DOFade(0f, duration).SetDelay(delay).SetLink(backBg.gameObject);
			backgroundFade = fade;
			await UniTask.WaitForSeconds(duration + delay);
			if (backBg && backgroundFade == fade)
			{
				backBg.gameObject.SetActive(false);
			}
		}
	}
}
