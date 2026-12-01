using Cysharp.Threading.Tasks;
using DG.Tweening;
using Manager;
using Other;
using Screens.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Screens.Screen
{
	public class LoadingScreen : BaseScreen
	{
		private const float LoadingFillDuration = 3f;
		private const float LeadInDuration = 0.5f;
		private const float TransitionDuration = 1f;

		public Image imgFill;

		protected override void Initialize()
		{
			imgFill.fillAmount = 0f;
		}

		public override void OpenScreen()
		{
			base.OpenScreen();
			EnsureInitialized();
			LoadMainScene().Forget();
		}

		private async UniTask LoadMainScene()
		{
			Tween fillTween = imgFill.DOFillAmount(1f, LoadingFillDuration).SetLink(gameObject);
			await UniTask.WaitForSeconds(LeadInDuration);
			TransitionManager.Instance.IntroBlack(TransitionDuration).Forget();
			await TransitionManager.Instance.Intro(TransitionDuration);
			fillTween.Kill();
			await MyExtensions.LoadScene("2.MainScene");
		}
	}
}
