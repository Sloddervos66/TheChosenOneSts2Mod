using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using TheChosenOne.TheChosenOneCode.Cards.Token;

namespace TheChosenOne.TheChosenOneCode.Minions;

public class RedLouseMinion() : BaseMinion()
{
    public override int MaxInitialHp => 
        IsUpgraded
            ? 8
            : 6;

    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<LouseStrike>(IsUpgraded)];

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (Creature.IsDead || player != Creature.PetOwner)
            return;
        
        var strike = combatState.CreateCard<LouseStrike>(player);
        if (IsUpgraded) 
            strike.UpgradeInternal();
        
        await CardPileCmd.AddGeneratedCardToCombat(strike, PileType.Hand, null);
    }
}