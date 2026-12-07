using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class UnrelentingAssaultPower : TheChosenOnePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Player != Owner.Player ||
            cardPlay.Card.Type != CardType.Attack ||
            Owner.CombatState is null)
            return;

        var randomEnemy = Owner.Player.RunState.Rng.CombatTargets.NextItem(Owner.CombatState.HittableEnemies);
        if (randomEnemy is null)
            return;

        
        await CreatureCmd.Damage(
            choiceContext,
            randomEnemy,
            Amount,
            ValueProp.Move,
            null,
            null
        );
    }
}