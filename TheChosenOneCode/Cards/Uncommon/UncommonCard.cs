using MegaCrit.Sts2.Core.Entities.Cards;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon;

public abstract class UncommonCard(int cost, CardType type, TargetType targetType)
    : TheChosenOneCard(cost, type, CardRarity.Uncommon, targetType)
{
    
}