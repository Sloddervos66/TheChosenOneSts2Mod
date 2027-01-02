using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace TheChosenOne.TheChosenOneCode.Powers;

public interface IOnMinionSacrificed
{
    /// <summary>
    /// This method assumes the minion was sacrificed, so ONLY use it in said context.
    /// </summary>
    public Task OnMinionSacrificed(PlayerChoiceContext choiceContext);
}