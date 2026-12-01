using BaseLib.Cards.Variables;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using TheChosenOne.TheChosenOneCode.Constants;

namespace TheChosenOne.TheChosenOneCode.Cards.Ancient;

public class Recognition()
    : TheChosenOneCard(3, CardType.Skill, CardRarity.Ancient, TargetType.Self)
{
    private const string HealingAmount = "HealingAmount";
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new HealVar(1m),
        new PowerVar<PlatingPower>(10m),
        new PowerVar<RitualPower>(2m),
        new CalculationBaseVar(0m),
        new CalculationExtraVar(1m),
        new CalculatedVar(HealingAmount)
            .WithMultiplier((card, _) => Math.Floor((card.Owner.Creature.MaxHp - card.Owner.Creature.CurrentHp) / 5m))
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<PlatingPower>(),
        HoverTipFactory.FromPower<RitualPower>()
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.Cast, Owner.Character.CastAnimDelay);
        await CreatureCmd.Heal(Owner.Creature, DynamicVars[HealingAmount].PreviewValue);
        await PowerCmd.Apply<PlatingPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(PlatingPower)].BaseValue,
            Owner.Creature,
            this
        );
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
        DynamicVars.Heal.UpgradeValueBy(1m);
        DynamicVars.CalculationExtra.UpgradeValueBy(1m);
    }
}