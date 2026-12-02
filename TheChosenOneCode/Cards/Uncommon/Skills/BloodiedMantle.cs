using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class BloodiedMantle()
    : UncommonCard(1, CardType.Skill, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(9m, ValueProp.Move),
        new PowerVar<BleedingPower>(1m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(
            Owner.Creature, 
            DynamicVars.Block.BaseValue,
            ValueProp.Move | ValueProp.Unpowered,
            cardPlay
        );
        if (CombatState is null)
            return;

        var enemies = CombatState.Enemies;
        foreach (var enemy in enemies)
        {
            await PowerCmd.Apply<BleedingPower>(
                choiceContext,
                enemy,
                DynamicVars[nameof(BleedingPower)].BaseValue,
                Owner.Creature,
                this
            );
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}