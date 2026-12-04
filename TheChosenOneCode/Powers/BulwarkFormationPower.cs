using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using TheChosenOne.TheChosenOneCode.Cards.Token;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Extensions;
using TheChosenOne.TheChosenOneCode.Minions;
using HoverTipExtensions = TheChosenOne.TheChosenOneCode.Extensions.HoverTipExtensions;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class BulwarkFormationPower : TheChosenOnePower
{
	private const string CurrentTurn = "CurrentTurn";
	
	public override PowerType Type => PowerType.Buff;
	public override PowerStackType StackType => PowerStackType.Counter;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new(CurrentTurn, 2m)];

	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipExtensions.FromMonster<BulwarkSlimeMinion>(), 
		HoverTipFactory.FromCard<SlimeGuard>()
	];

	public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
	{
		if (player != Owner.Player)
			return;

		if (DynamicVars[CurrentTurn].BaseValue > 0)
			return;

		await CreatureCmd.TriggerAnim(Owner, TriggerAnimNames.Cast, Owner.Player.Character.CastAnimDelay);
		for (var i = 0; i < Amount; i++)
		{
			await player.AddMinion<BulwarkSlimeMinion>();
		}
		DynamicVars[CurrentTurn].UpgradeValueBy(2m);
	}

	public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
	{
		if (side != CombatSide.Enemy)
			return Task.CompletedTask;
		
		var currentTurn = DynamicVars[CurrentTurn].BaseValue;
		if (currentTurn > 0)
		{
			DynamicVars[CurrentTurn].UpgradeValueBy(-1m);
		}

		return Task.CompletedTask;
	}
}