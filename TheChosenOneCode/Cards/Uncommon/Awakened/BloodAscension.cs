using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Awakened;

public sealed class BloodAscension() : AwakenedCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
	public override bool AllowCrossCharacterGeneration => false;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new PowerVar<RitualPower>(5m),
		new PowerVar<StrengthPower>(2m)
	];

	public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
		IsAwakened
			? [HoverTipFactory.FromPower<StrengthPower>()]
			: [HoverTipFactory.FromPower<RitualPower>()];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (Owner.Character is not Character.TheChosenOne character)
			return;
		
		if (IsAwakened)
		{
			await PowerCmd.Apply<StrengthPower>(
				choiceContext,
				Owner.Creature,
				DynamicVars[nameof(StrengthPower)].BaseValue,
				Owner.Creature,
				this
			);
			return;
		}

		if (Owner.Creature.GetPowerAmount<RitualPower>() >= DynamicVars[nameof(RitualPower)].BaseValue) 
			await character.Awaken(choiceContext, Owner, this);
	}

	protected override void OnUpgrade()
	{
		DynamicVars[nameof(RitualPower)].UpgradeValueBy(-2m);
		DynamicVars[nameof(StrengthPower)].UpgradeValueBy(1m);
	}
}