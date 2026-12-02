using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using TheChosenOne.TheChosenOneCode.Cards.Token;

namespace TheChosenOne.TheChosenOneCode.Minions;

public sealed class JawWormMinion() : BaseMinion()
{
    public override int MaxInitialHp => 
        IsUpgraded 
            ? 13 
            : 10;

    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Gnash>(IsUpgraded)];

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (Creature.IsDead || player != Creature.PetOwner)
            return;

        var gnash = combatState.CreateCard<Gnash>(player);
        if (IsUpgraded)
            gnash.UpgradeInternal();
        
        await CardPileCmd.AddGeneratedCardToCombat(gnash, PileType.Hand, null);
    }
}