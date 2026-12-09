using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Awakened;

public sealed class UnbridledFury() : AwakenedCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<UnbridledFuryPower>(3m),
        new PowerVar<UnbridledFuryPower>(AwakenedDamage, 7m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var powerAmount = IsAwakened
            ? DynamicVars[AwakenedDamage].BaseValue
            : DynamicVars[nameof(UnbridledFuryPower)].BaseValue;
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.PowerUp, Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<UnbridledFuryPower>(
            choiceContext,
            Owner.Creature,
            powerAmount,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(UnbridledFuryPower)].UpgradeValueBy(2m);
        DynamicVars[AwakenedDamage].UpgradeValueBy(3m);
    }
}