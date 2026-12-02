using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace TheChosenOne.TheChosenOneCode.Minions;

public sealed class CultistMinion() : BaseMinion()
{
	public override int MaxInitialHp => 
		IsUpgraded
			? 10
			: 8;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RitualPower>(1m)];
	public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RitualPower>()];

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		if (player != Creature.PetOwner ||
		    Creature.IsDead)
			return;

		await PowerCmd.Apply<RitualPower>(
			choiceContext, 
			player.Creature, 
			DynamicVars[nameof(RitualPower)].BaseValue, 
			Creature, 
			null
		);
	}
}