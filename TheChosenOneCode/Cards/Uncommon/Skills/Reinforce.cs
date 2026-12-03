using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheChosenOne.TheChosenOneCode.Enums;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class Reinforce() 
	: UncommonCard(1, CardType.Skill, TargetType.AnyAlly)
{
	public override CardStatus Status => CardStatus.BuffAlly;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new MaxHpVar(4m),
		new HealVar(4m)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (cardPlay.Target?.Monster is not BaseMinion minion)
			return;

		await CreatureCmd.GainMaxHp(minion.Creature, DynamicVars.MaxHp.BaseValue);
		await CreatureCmd.Heal(minion.Creature, DynamicVars.MaxHp.BaseValue);
	}

	protected override void OnUpgrade()
	{
		DynamicVars.MaxHp.UpgradeValueBy(2m);
		DynamicVars.Heal.UpgradeValueBy(2m);
	}
}