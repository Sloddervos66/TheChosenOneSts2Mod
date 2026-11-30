using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Attacks;

public sealed class BloodFrenzy() 
    : UncommonCard(1, CardType.Attack, TargetType.AnyEnemy)
{
    private const string BaseDamage = "BaseDamage";
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, 2m, ValueProp.Move),
        new DamageVar(2m, ValueProp.Move)
    ];

    private bool _wasUsedLastTurn;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd
            .Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(DefaultAttackVfx)
            .Execute(choiceContext);
        
        _wasUsedLastTurn = true;
        DynamicVars.Damage.BaseValue *= 2;
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player)
            return;

        if (!_wasUsedLastTurn) 
            DynamicVars.Damage.BaseValue = DynamicVars[BaseDamage].BaseValue;
        
        _wasUsedLastTurn = false;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars[BaseDamage].UpgradeValueBy(2m);
    }
}