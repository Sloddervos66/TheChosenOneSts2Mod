using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using TheChosenOne.TheChosenOneCode.Cards.Token;
using TheChosenOne.TheChosenOneCode.Constants;
using TheChosenOne.TheChosenOneCode.Minions;
using TheChosenOne.TheChosenOneCode.Powers;
using HoverTipExtensions = TheChosenOne.TheChosenOneCode.Extensions.HoverTipExtensions;

namespace TheChosenOne.TheChosenOneCode.Cards.Uncommon.Powers;

public sealed class BulwarkFormation() 
	: UncommonCard(2, CardType.Power, TargetType.Self)
{
	protected override IEnumerable<IHoverTip> ExtraHoverTips =>
	[
		HoverTipExtensions.FromMonster<BulwarkSlimeMinion>(), 
		HoverTipFactory.FromCard<SlimeGuard>()
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CreatureCmd.TriggerAnim(Owner.Creature, TriggerAnimNames.PowerUp, Owner.Character.PowerUpAnimDelay);
		await PowerCmd.Apply<BulwarkFormationPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
	}

	protected override void OnUpgrade()
	{
		EnergyCost.UpgradeBy(-1);
	}
}