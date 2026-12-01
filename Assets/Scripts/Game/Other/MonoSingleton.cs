using UnityEngine;

namespace Other
{
	public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
	{
		private static T _instance;

		private static readonly object _lock = new object();

		public static T Instance
		{
			get
			{
				lock (_lock)
				{
					if (_instance == null)
					{
						_instance = FindFirstObjectByType<T>();
						if (_instance == null)
						{
							var host = new GameObject(typeof(T).Name);
							_instance = host.AddComponent<T>();
							DontDestroyOnLoad(host);
						}
					}

					return _instance;
				}
			}
		}

		protected virtual void Awake()
		{
			lock (_lock)
			{
				if (_instance != null && _instance != this)
				{
					Destroy(gameObject);
					return;
				}

				_instance = (T)this;
				DontDestroyOnLoad(gameObject);
			}
		}
	}
}
