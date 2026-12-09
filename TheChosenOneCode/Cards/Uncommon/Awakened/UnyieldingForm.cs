using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Awakened;

public sealed class UnyieldingForm() : AwakenedCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<UnyieldingForcePower>(2m),
        new PowerVar<UnyieldingForcePower>(AwakenedDamage, 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var powerAmount = IsAwakened
            ? DynamicVars[AwakenedDamage].BaseValue
            : DynamicVars[nameof(UnyieldingForcePower)].BaseValue;
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.PowerUp, Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<UnyieldingForcePower>(
            choiceContext,
            Owner.Creature,
            powerAmount,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(UnyieldingForcePower)].UpgradeValueBy(2m);
        DynamicVars[AwakenedDamage].UpgradeValueBy(1m);
    }
}