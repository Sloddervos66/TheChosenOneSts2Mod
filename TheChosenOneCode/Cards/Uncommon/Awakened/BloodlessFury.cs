using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Awakened;

public sealed class BloodlessFury() : AwakenedCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8m, ValueProp.Move),
        new DamageVar(AwakenedDamage, 12m, ValueProp.Move),
        new PowerVar<RitualPower>(1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        IsAwakened 
            ? [HoverTipFactory.FromPower<RitualPower>()] 
            : [];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd
            .Attack(IsAwakened
                ? DynamicVars[AwakenedDamage].BaseValue
                : DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(DefaultAttackVfx)
            .Execute(choiceContext);

        if (IsAwakened && cardPlay.Target.IsDead)
            await PowerCmd.Apply<RitualPower>(
                choiceContext,
                Owner.Creature,
                DynamicVars[nameof(RitualPower)].BaseValue,
                Owner.Creature,
                this
            );
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars[AwakenedDamage].UpgradeValueBy(3m);
    }
}