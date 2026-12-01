using System.Collections.Generic;

namespace Plugins.Tick
{
	public class TickManager
	{
		private readonly List<ITickable> tickables = new List<ITickable>();

		private readonly List<IFixedTickable> fixedTickables = new List<IFixedTickable>();

		private readonly List<ILateTickable> lateTickables = new List<ILateTickable>();

		public void Add(object obj)
		{
			if (obj is ITickable normal) tickables.Add(normal);
			if (obj is IFixedTickable fixedTick) fixedTickables.Add(fixedTick);
			if (obj is ILateTickable late) lateTickables.Add(late);
		}

		public void Remove(object obj)
		{
			if (obj is ITickable normal) tickables.Remove(normal);
			if (obj is IFixedTickable fixedTick) fixedTickables.Remove(fixedTick);
			if (obj is ILateTickable late) lateTickables.Remove(late);
		}

		public void Tick()
		{
			for (int i = tickables.Count - 1; i >= 0; i--)
			{
				tickables[i].Tick();
			}
		}

		public void FixedTick()
		{
			for (int i = fixedTickables.Count - 1; i >= 0; i--)
			{
				fixedTickables[i].FixedTick();
			}
		}

		public void LateTick()
		{
			for (int i = lateTickables.Count - 1; i >= 0; i--)
			{
				lateTickables[i].LateTick();
			}
		}
	}
}
