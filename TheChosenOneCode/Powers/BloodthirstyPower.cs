using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class BloodthirstyPower : TheChosenOnePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker != Owner)
            return;

        var list = command.Results.ToList();
        if (list.Count == 0)
            return;

        foreach (var target in list
                     .SelectMany(item => item)
                     .Where(result => result.Receiver is { IsEnemy: true, IsAlive: true })
                     .Select(result => result.Receiver))
        {
            await PowerCmd.Apply<BleedingPower>(choiceContext, target, Amount, target, command?.CardPlay?.Card);
        }
    }
}