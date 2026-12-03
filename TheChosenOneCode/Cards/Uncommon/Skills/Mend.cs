using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class Mend() 
	: UncommonCard(1, CardType.Skill, TargetType.Self)
{
	protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(4m)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		var minions = Owner.Creature.Pets.Where(p => p.Monster is BaseMinion).ToList();
		if (minions.Count == 0)
			return;

		foreach (var minion in minions)
		{
			await CreatureCmd
				.Heal(minion, DynamicVars.Heal.BaseValue);
		}
	}

	protected override void OnUpgrade()
	{
		DynamicVars.Heal.UpgradeValueBy(2m);
	}
}