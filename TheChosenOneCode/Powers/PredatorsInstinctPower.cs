using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class PredatorsInstinctPower : TheChosenOnePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker?.Monster is not BaseMinion minion ||
            minion.Creature.PetOwner != Owner.Player)
            return;

        var list = command.Results.ToList();
        foreach (var result in list.SelectMany(results => results))
        {
            if (result.Receiver.IsDead)
                continue;
            
            await PowerCmd.Apply<BleedingPower>(
                choiceContext,
                result.Receiver,
                Amount,
                Owner,
                null
            );
        }
    }
}