using MegaCrit.Sts2.Core.Entities.Creatures;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Extensions;

public static class ReadOnlyListExtensions
{
	public static List<Creature> GetMinions(this IReadOnlyList<Creature> list)
	{
		return list
			.Where(p => p is { Monster: BaseMinion, IsAlive: true })
			.ToList();
	}
}