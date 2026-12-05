using MegaCrit.Sts2.Core.Entities.Creatures;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Extensions;

public static class ReadOnlyListExtensions
{
	public static List<BaseMinion> GetMinions(this IReadOnlyList<Creature> list)
	{
		return list
			.Where(p => p.IsAlive)
			.Select(p => p.Monster)
			.OfType<BaseMinion>()
			.ToList();
	}
}