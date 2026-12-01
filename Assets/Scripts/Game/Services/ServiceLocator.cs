using System;
using System.Collections.Generic;

namespace Services
{
	public static class ServiceLocator
	{
		private static readonly Dictionary<Type, object> services = new();

		public static void Register<T>(T service)
		{
			services[typeof(T)] = service;
		}

		public static void Unregister<T>()
		{
			services.Remove(typeof(T));
		}

		public static T Get<T>()
		{
			return services.TryGetValue(typeof(T), out object service) && service is T typed ? typed : default;
		}
	}
}
