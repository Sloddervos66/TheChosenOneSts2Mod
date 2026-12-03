using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Powers;

public sealed class ThickHide()
    : UncommonCard(2, CardType.Power, TargetType.Self)
{
    private const string DamageReduction = "DamageReduction";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new(DamageReduction, 1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.PowerUp, Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<ThickHidePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[DamageReduction].BaseValue,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars[DamageReduction].UpgradeValueBy(1m);
    }
}