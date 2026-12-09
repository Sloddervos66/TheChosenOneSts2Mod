using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Awakened;

public sealed class RuinousPresence() : AwakenedCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<RuinousPresencePower>(3m),
        new PowerVar<RuinousPresencePower>(AwakenedDamage, 6m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var powerAmount = IsAwakened
            ? DynamicVars[AwakenedDamage].BaseValue
            : DynamicVars[nameof(RuinousPresencePower)].BaseValue;
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.PowerUp, Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<RuinousPresencePower>(
            choiceContext,
            Owner.Creature,
            powerAmount,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(RuinousPresencePower)].UpgradeValueBy(4m);
        DynamicVars[AwakenedDamage].UpgradeValueBy(2m);
    }
}