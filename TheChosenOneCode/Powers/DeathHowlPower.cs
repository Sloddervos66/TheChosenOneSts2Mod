using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using TheChosenOne.TheChosenOneCode.Extensions;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class DeathHowlPower : TheChosenOnePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public async Task HandleMinionDeath(BaseMinion minion)
    {
        var actualOwner = minion.Creature.PetOwner;
        
        if (actualOwner is null ||
            actualOwner != Owner.Player)
            return;
        
        var otherMinions = actualOwner.Creature.Pets
            .GetMinions()
            .Where(m => m != minion)
            .ToList();
        if (otherMinions.Count == 0 ||
            Owner.CombatState is null)
            return;
        
        foreach (var otherMinion in otherMinions)
        {
            var randomEnemy = actualOwner.RunState.Rng.CombatTargets.NextItem(Owner.CombatState.HittableEnemies);
            if (randomEnemy is null)
                continue;

            await DamageCmd
                .Attack(Amount)
                .FromMonster(otherMinion)
                .Targeting(randomEnemy)
                .Execute(new ThrowingPlayerChoiceContext());
        }
    }
}