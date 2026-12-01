using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using TheChosenOne.TheChosenOneCode.Constants;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class Invocation()
    : UncommonCard(2, CardType.Skill, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RitualPower>()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.Cast, Owner.Character.CastAnimDelay);
        
        var currentRitual = Owner.Creature.GetPower<RitualPower>();
        if (currentRitual is null)
            return;
        
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, currentRitual.Amount, Owner.Creature, this);
        if (IsUpgraded)
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, currentRitual.Amount, Owner.Creature, this);

        await PowerCmd.Remove<RitualPower>(Owner.Creature);
    }
}