using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TheChosenOne.TheChosenOneCode.Extensions;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class BattleFormation() 
	: UncommonCard(2, CardType.Skill, TargetType.Self)
{
	protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5m, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		var minions = Owner.Creature.Pets.GetMinions();
		if (minions.Count == 0)
			return;

		foreach (var minion in minions)
		{
			await CreatureCmd.GainBlock(minion.Creature, DynamicVars.Block, cardPlay);
		}
	}

	protected override void OnUpgrade()
	{
		DynamicVars.Block.UpgradeValueBy(3m);
	}
}