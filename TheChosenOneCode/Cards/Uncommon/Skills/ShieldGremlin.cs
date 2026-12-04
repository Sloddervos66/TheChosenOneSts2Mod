using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TheChosenOne.TheChosenOneCode.Extensions;
using TheChosenOne.TheChosenOneCode.Minions;
using HoverTipExtensions = TheChosenOne.TheChosenOneCode.Extensions.HoverTipExtensions;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class ShieldGremlin()
    : UncommonCard(2, CardType.Skill, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5m, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipExtensions.FromMonster<ShieldGremlinMinion>(IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await Owner.AddMinion<ShieldGremlinMinion>(IsUpgraded);
        if (IsUpgraded)
            await CreatureCmd
                .GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }
}