using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class SacrificialBlood() 
    : UncommonCard(2, CardType.Skill, TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BleedingPower>(), 
        HoverTipFactory.FromPower<RitualPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.Cast, Owner.Character.CastAnimDelay);
        
        var bleeding = cardPlay.Target.GetPower<BleedingPower>();
        if (bleeding is not { Amount: > 0 })
            return;
        
        await PowerCmd.Remove<BleedingPower>(cardPlay.Target);
        await PowerCmd.Apply<RitualPower>(choiceContext, Owner.Creature, bleeding.Amount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}