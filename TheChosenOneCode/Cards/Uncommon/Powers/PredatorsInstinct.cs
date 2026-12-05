using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Powers;

public sealed class PredatorsInstinct() 
    : UncommonCard(1, CardType.Power, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PredatorsInstinctPower>(1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.PowerUp, Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<PredatorsInstinctPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(PredatorsInstinctPower)].BaseValue,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars[nameof(PredatorsInstinctPower)].UpgradeValueBy(1m);
    }
}