using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Extensions;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Attacks;

public sealed class UnleashThePack() 
    : UncommonCard(2, CardType.Attack, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        
        var minions = Owner.Creature.Pets.GetMinions();
        if (minions.Count == 0)
            return;

        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.Cast, Owner.Character.CastAnimDelay);
        foreach (var minion in minions)
        {
            await DamageCmd
                .Attack(DynamicVars.Damage.BaseValue)
                .FromMonster(minion)
                .Targeting(cardPlay.Target)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}