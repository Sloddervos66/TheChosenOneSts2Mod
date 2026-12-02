using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheChosenOne.TheChosenOneCode.Minions;

public sealed class ShieldGremlinMinion() : BaseMinion()
{
    public override int MaxInitialHp => 
        IsUpgraded 
            ? 10 
            : 8;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5m, ValueProp.Move)];

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || Creature.PetOwner is null)
            return;

        await CreatureCmd
            .GainBlock(Creature.PetOwner.Creature, DynamicVars.Block, null);
    }
}