using UnityEngine;

namespace Other
{
	public class AutoScaler : MonoBehaviour
	{
		public float baseWidth = 1080f;

		public float baseHeight = 1920f;

		public float Scale { get; private set; } = 1f;

		private void Awake()
		{
			UpdateScale();
		}

		private void UpdateScale()
		{
			float baseAspect = baseWidth / baseHeight;
			float screenAspect = (float)Screen.width / Screen.height;
			Scale = Mathf.Min(1f, baseAspect / screenAspect);
			transform.localScale = Vector3.one * Scale;
		}
	}
}
