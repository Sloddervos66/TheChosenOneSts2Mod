using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace TheChosenOne.TheChosenOneCode.Minions;

public sealed class IllusionMinion : BaseMinion
{
    private const string DamageMultiplier = "DamageMultiplier";
    private const string DisappearTurns = "DisappearTurns";
    
    public override int MaxInitialHp => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new(DamageMultiplier, 50m), 
        new(DisappearTurns, 2m)
    ];

    protected override bool IsMinionInteractable => false;
}