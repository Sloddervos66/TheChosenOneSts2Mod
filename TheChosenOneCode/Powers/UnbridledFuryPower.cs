using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class UnbridledFuryPower : TheChosenOnePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(
        Creature? target, 
        decimal amount, 
        ValueProp props, 
        Creature? dealer, 
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (!props.IsPoweredAttack() ||
            cardSource is null ||
            cardSource.Owner.Creature != Owner)
            return 0m;

        var pile = cardSource.Pile;
        if (pile is not null &&
            pile.Type == PileType.Play &&
            cardSource.CurrentPlayIndex > 0)
            return 0m;

        var attacksPlayedThisTurn = CombatManager.Instance.History.CardPlaysStarted.Count(e =>
            e.HappenedThisTurn(CombatState) &&
            e.CardPlay.Card.Type == CardType.Attack &&
            e.CardPlay.Player == Owner.Player
        );
        var currentAttackAlreadyCounted = 
            pile is not null && 
            pile.Type == PileType.Play && 
            cardPlay is not null 
                ? 1 
                : 0;
        if (attacksPlayedThisTurn > currentAttackAlreadyCounted)
            return 0m;
        
        return Amount;
    }
}