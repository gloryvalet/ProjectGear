using UnityEngine;

namespace Screens.Common
{
	public class BaseScreen : MonoBehaviour, IBaseScreen
	{
		private bool initialized;

		private void Start()
		{
			EnsureInitialized();
		}

		protected void EnsureInitialized()
		{
			if (initialized)
				return;

			Initialize();
			initialized = true;
		}

		protected virtual void Initialize()
		{
		}

		public virtual void OpenScreen()
		{
			gameObject.SetActive(true);
		}

		public virtual void CloseScreen()
		{
			gameObject.SetActive(false);
		}

		public virtual void TriggerScreen()
		{
		}
	}
}
