namespace TheChosenOne.TheChosenOneCode.Minions;

public sealed class CultistMinion() : BaseMinion()
{
	public override int MaxInitialHp => 
		IsUpgraded
			? 10
			: 8;
	
	
}