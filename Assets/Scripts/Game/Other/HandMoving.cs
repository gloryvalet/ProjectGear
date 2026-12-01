using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Other
{
	public class HandMoving : MonoBehaviour
	{
		public Transform root;

		public Transform target;

		public Transform hand;

		private Tween tween;

		private void Awake()
		{
			if (!hand)
				return;

			foreach (Graphic graphic in hand.GetComponentsInChildren<Graphic>(true))
				graphic.raycastTarget = false;
		}

		private void OnEnable()
		{
			tween?.Kill();
			if (!root || !target || !hand)
				return;

			hand.position = root.position;
			tween = hand.DOMove(target.position, 2f).SetLoops(-1, LoopType.Restart);
		}

		private void OnDisable()
		{
			tween?.Kill();
			tween = null;
			if (root && hand)
				hand.position = root.position;
		}
	}
}
