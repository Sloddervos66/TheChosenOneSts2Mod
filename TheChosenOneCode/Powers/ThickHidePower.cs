using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class ThickHidePower : TheChosenOnePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override decimal ModifyHpLostBeforeOsty(
        Creature target, 
        decimal amount, 
        ValueProp props, 
        Creature? dealer,
        CardModel? cardSource,
        DamagePreviewTiming timing)
    {
        return ShouldReduceDamage(target)
            ? Math.Max(amount - Amount, 0m)
            : amount;
    }
    
    private static bool ShouldReduceDamage(Creature target)
    {
        if (target.Player is not null)
            return target.Pets.Any(p => p.IsAlive);

        return target.PetOwner is not null && 
               target.PetOwner.Creature.HasPower<ThickHidePower>();
    }
}
