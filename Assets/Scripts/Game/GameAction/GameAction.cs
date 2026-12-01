using System;
using System.Collections.Generic;

namespace GameAction
{
	public static class GameAction
	{
		private static readonly Dictionary<Type, Delegate> EventTable = new Dictionary<Type, Delegate>();

		public static void Subscribe<T>(Action<T> callback)
		{
			Type signalType = typeof(T);
			EventTable.TryGetValue(signalType, out Delegate subscribed);
			EventTable[signalType] = Delegate.Combine(subscribed, callback);
		}

		public static void Unsubscribe<T>(Action<T> callback)
		{
			Type signalType = typeof(T);
			if (!EventTable.TryGetValue(signalType, out Delegate subscribed))
			{
				return;
			}

			Delegate remaining = Delegate.Remove(subscribed, callback);
			if (remaining == null)
			{
				EventTable.Remove(signalType);
			}
			else
			{
				EventTable[signalType] = remaining;
			}
		}

		public static void Fire<T>(T signal)
		{
			if (EventTable.TryGetValue(typeof(T), out Delegate subscribed) && subscribed is Action<T> callback)
			{
				callback(signal);
			}
		}
	}
}
