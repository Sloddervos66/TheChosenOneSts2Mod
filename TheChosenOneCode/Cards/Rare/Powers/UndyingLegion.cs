using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Cards.Rare.Powers;

public sealed class UndyingLegion() : TheChosenOneCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new MaxHpVar(1m),
        new PowerVar<IntangiblePower>(1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => IsUpgraded 
        ? [HoverTipFactory.FromPower<IntangiblePower>()] 
        : [];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.PowerUp, Owner.Character.PowerUpAnimDelay);
        var undyingLegion = await PowerCmd.Apply<UndyingLegionPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        if (undyingLegion is null)
            return;
        
        if (IsUpgraded)
            undyingLegion.Upgrade();
    }

    protected override void OnUpgrade()
    {
	    DynamicVars.MaxHp.UpgradeValueBy(1m);
    }
}