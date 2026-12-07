using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Awakened;

public sealed class UnrelentingAssault() : AwakenedCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<UnrelentingAssaultPower>(2m),
        new PowerVar<UnrelentingAssaultPower>(AwakenedDamage, 4m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.PowerUp, Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<UnrelentingAssaultPower>(
            choiceContext,
            Owner.Creature,
            IsAwakened 
                ? DynamicVars[AwakenedDamage].BaseValue 
                : DynamicVars[nameof(UnrelentingAssaultPower)].BaseValue,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(UnrelentingAssaultPower)].UpgradeValueBy(1m);
        DynamicVars[AwakenedDamage].UpgradeValueBy(1m);
    }
}