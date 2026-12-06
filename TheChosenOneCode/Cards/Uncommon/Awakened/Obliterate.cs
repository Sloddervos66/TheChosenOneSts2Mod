using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Awakened;

public sealed class Obliterate() : AwakenedCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new DamageVar(12m, ValueProp.Move),
		new DamageVar(AwakenedDamage, 22m, ValueProp.Move)
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
		await DamageCmd
			.Attack(IsAwakened
				? DynamicVars[AwakenedDamage].BaseValue
				: DynamicVars.Damage.BaseValue
			)
			.FromCard(this, cardPlay)
			.Targeting(cardPlay.Target)
			.WithHitFx(DefaultAttackVfx)
			.Execute(choiceContext);
	}

	protected override void OnUpgrade()
	{
		DynamicVars.Damage.UpgradeValueBy(3m);
		DynamicVars[AwakenedDamage].UpgradeValueBy(5m);
	}
}