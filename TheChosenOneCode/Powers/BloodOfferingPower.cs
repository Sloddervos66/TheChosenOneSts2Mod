using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace TheChosenOne.TheChosenOneCode.Powers;

public class BloodOfferingPower : TheChosenOnePower, IOnMinionSacrificed
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>
    /// This method assumes the minion was sacrificed, so ONLY use it in said context.
    /// </summary>
    public async Task OnMinionSacrificed()
    {
        await PowerCmd.Apply<RitualPower>(
            new ThrowingPlayerChoiceContext(),
            Owner,
            Amount,
            Owner,
            null
        );
    }
}