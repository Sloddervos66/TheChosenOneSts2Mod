using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TheChosenOne.TheChosenOneCode.Extensions;

namespace TheChosenOne.TheChosenOneCode.Minions;

public sealed class GargoyleMinion() : BaseMinion()
{
    public override int MaxInitialHp => IsUpgraded 
        ? 20 
        : 15;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(4m, ValueProp.Move)
    ];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Creature.IsDead || player != Creature.PetOwner)
            return;

        await CreatureCmd.GainBlock(player.Creature, DynamicVars.Block, null);
        
        var minions = player.Creature.Pets.GetMinions();
        if (minions.Count == 0)
            return;

        foreach (var minion in minions)
        {
            await CreatureCmd.GainBlock(minion.Creature, DynamicVars.Block, null);
        }
    }
}