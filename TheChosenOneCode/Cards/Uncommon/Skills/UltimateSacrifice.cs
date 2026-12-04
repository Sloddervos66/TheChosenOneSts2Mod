using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using TheChosenOne.TheChosenOneCode.Enums;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Skills;

public sealed class UltimateSacrifice()
    : UncommonCard(2, CardType.Skill, TargetType.AnyAlly)
{
    private const string TargetCount = "TargetCount";
    
    public override CardStatus Status => CardStatus.Sacrifice;

    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new DamageVar(10m, ValueProp.Move),
        new(TargetCount, 3m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target?.Monster is not BaseMinion minion ||
            CombatState is null)
            return;

        await CreatureCmd.Kill(minion.Creature, this);
        await DamageCmd
            .Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .WithHitCount(DynamicVars[TargetCount].IntValue)
            .TargetingRandomOpponents(CombatState)
            .WithHitFx(DefaultAttackVfx)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}