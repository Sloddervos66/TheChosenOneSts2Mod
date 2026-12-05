using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace TheChosenOne.TheChosenOneCode.Minions;

public sealed class IllusionMinion : BaseMinion
{
    private const string DamageMultiplier = "DamageMultiplier";
    private const string DisappearTurns = "DisappearTurns";
    
    public override int MaxInitialHp => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new(DamageMultiplier, 50m), 
        new(DisappearTurns, 2m)
    ];
    protected override bool IsMinionInteractable => false;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        MainFile.Logger.Info(
            $"[Illusion] Attack source: {command.Attacker} | " +
            $"IsPlayer: {command.Attacker?.Player == Creature.PetOwner} | " +
            $"IsIllusion: {command.Attacker?.Monster is IllusionMinion}");
        
        var shouldAttack =
            command.Attacker is not null &&
            Creature.IsAlive &&
            command.Attacker != Creature &&
            command.Attacker.Monster is not IllusionMinion &&
            !command.Attacker.IsEnemy &&
            (command.Attacker.Player == Creature.PetOwner ||
             (Creature.PetOwner?.Creature.Pets.Any(c => c == command.Attacker) ?? false));
        if (!shouldAttack)
            return;

        var results = command.Results.ToList();
        MainFile.Logger.Info($"[Illusion] Attacker: {command.Attacker}");
        MainFile.Logger.Info($"[Illusion] Result groups: {results.Count}");
        
        foreach (var list in results)
        {
            foreach (var result in list)
            {
                MainFile.Logger.Info($"[Illusion] Result: {result.TotalDamage} damage to {result.Receiver}");
                
                var damageDealt = result.TotalDamage;
                var target = result.Receiver;

                if (target.IsDead)
                    continue;

                var multiplier = DynamicVars[DamageMultiplier].BaseValue / 100;
                await DamageCmd
                    .Attack(Math.Floor(damageDealt * multiplier))
                    .FromMonster(this)
                    .Targeting(target)
                    .Execute(choiceContext);
            }
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Enemy)
            DynamicVars[DisappearTurns].UpgradeValueBy(-1m);

        if (DynamicVars[DisappearTurns].BaseValue == 0)
            await Die();
    }

    protected override void OnUpgrade()
    {
        DynamicVars[DamageMultiplier].UpgradeValueBy(25m);
    }

    private async Task Die()
    {
        await CreatureCmd.Kill(Creature);
    }
}