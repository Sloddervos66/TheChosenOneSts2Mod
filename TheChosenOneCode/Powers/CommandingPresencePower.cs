using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using TheChosenOne.TheChosenOneCode.Extensions;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class CommandingPresencePower : TheChosenOnePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker != Owner)
            return;

        var minions = Owner.Pets.GetMinions();
        if (minions.Count == 0)
            return;

        var results = command.Results.SelectMany(r => r).ToList();
        foreach (var result in results)
        {
            foreach (var minion in minions)
            {
                if (result.Receiver.IsDead)
                    break;
                
                await DamageCmd
                    .Attack(Amount)
                    .FromMonster(minion)
                    .Targeting(result.Receiver)
                    .Execute(choiceContext);
            }
        }
    }
}