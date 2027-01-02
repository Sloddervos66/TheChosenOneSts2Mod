using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace TheChosenOne.TheChosenOneCode.Powers;

public class BloodOfferingPower : TheChosenOnePower, IOnMinionSacrificed
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public async Task OnMinionSacrificed(PlayerChoiceContext choiceContext)
    {
        await PowerCmd.Apply<RitualPower>(
            choiceContext,
            Owner,
            Amount,
            Owner,
            null
        );
    }
}