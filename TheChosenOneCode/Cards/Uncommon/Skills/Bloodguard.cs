using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class Bloodguard()
	: UncommonCard(1, CardType.Skill, TargetType.Self)
{
	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new BlockVar(6m, ValueProp.Move),
		new CalculationBaseVar(0m),
		new CalculationExtraVar(3m),
		new CalculatedBlockVar(ValueProp.Move)
			.WithMultiplier((card, _) => card.Owner.Creature.GetPowerAmount<RitualPower>())
	];

	protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RitualPower>()];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
		if (!Owner.Creature.HasPower<RitualPower>())
			return;

		await CreatureCmd.GainBlock(
			Owner.Creature, 
			DynamicVars.CalculatedBlock.Calculate(Owner.Creature), 
			DynamicVars.CalculatedBlock.Props , 
			cardPlay);
	}

	protected override void OnUpgrade()
	{
		DynamicVars.Block.UpgradeValueBy(2m);
	}
}