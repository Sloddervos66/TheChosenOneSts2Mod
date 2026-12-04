using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using TheChosenOne.TheChosenOneCode.Extensions;
using TheChosenOne.TheChosenOneCode.Minions;
using HoverTipExtensions = TheChosenOne.TheChosenOneCode.Extensions.HoverTipExtensions;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class Cultist()
	: UncommonCard(2, CardType.Skill, TargetType.Self)
{
	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RitualPower>(1m)];

	protected override IEnumerable<IHoverTip> ExtraHoverTips => 
		IsUpgraded 
			? [
				HoverTipExtensions.FromMonster<CultistMinion>(IsUpgraded),
				HoverTipFactory.FromPower<RitualPower>()
			] 
			: [HoverTipExtensions.FromMonster<CultistMinion>(IsUpgraded)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await Owner.AddMinion<CultistMinion>(IsUpgraded);
		if (IsUpgraded)
			await PowerCmd.Apply<RitualPower>(
				choiceContext, 
				Owner.Creature,
				DynamicVars[nameof(RitualPower)].BaseValue,
				Owner.Creature, 
				this
			);
	}
}