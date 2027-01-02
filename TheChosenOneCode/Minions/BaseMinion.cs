using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using TheChosenOne.TheChosenOneCode.Cards;
using TheChosenOne.TheChosenOneCode.Enums;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Minions;

public abstract class BaseMinion() : CustomPetModel(true)
{
    public DynamicVarSet DynamicVars
    {
	    get
	    {
		    if (_dynamicVars is not null)
			    return _dynamicVars;

		    _dynamicVars = new DynamicVarSet(CanonicalVars);
		    _dynamicVars.InitializeWithOwner(this);

		    return _dynamicVars;
	    }
    }

    public virtual LocString Description => new("monsters", $"{Id.Entry}.description");
    public virtual LocString CombatDescription => new("monsters", $"{Id.Entry}.combat_description");
    public virtual IEnumerable<IHoverTip> ExtraHoverTips => [];
    
    public override int MinInitialHp => MaxInitialHp;

    public bool IsUpgraded { get; private set; }
    public bool WasResummoned { get; set; }
    
    protected virtual IEnumerable<DynamicVar> CanonicalVars => [];
    protected virtual bool IsMinionInteractable => true;

    private DynamicVarSet? _dynamicVars;
    
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var moveState = new MoveState("NOTHING_MOVE", _ => Task.CompletedTask);
        moveState.FollowUpState = moveState;
        return new MonsterMoveStateMachine([moveState], moveState);
    }

    protected virtual void OnUpgrade()
    {
    }

    public void Upgrade()
    {
        if (IsUpgraded)
            return;

        IsUpgraded = true;
        OnUpgrade();
        DynamicVars.RecalculateForUpgradeOrEnchant();
    }

    public BaseMinion Clone()
    {
        return (BaseMinion)MemberwiseClone();
    }
    
    public override Creature ModifyUnblockedDamageTarget(Creature target, decimal amount, ValueProp props, Creature? dealer)
    {
        var shouldRedirect =
            target.Side == CombatSide.Player &&
            Creature.PetOwner == target.Player &&
            Creature.IsAlive &&
            IsMinionInteractable;
        
        return base.ModifyUnblockedDamageTarget(
            shouldRedirect
                ? Creature 
                : target,
            amount, props, dealer);
    }

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature creature, 
        CardModel? source, 
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (creature != Creature)
            return;
        
        var wasSacrificed = source is TheChosenOneCard card &&
                        card.HasStatus(CardStatus.Sacrifice);

        if (wasSacrificed)
        { 
            await TriggerSacrificedPowers(choiceContext);
        }
        await TriggerDeathPowers();
    }

    private async Task TriggerSacrificedPowers(PlayerChoiceContext choiceContext)
    {
        var owner = Creature.PetOwner;
        if (owner is null)
            return;

        foreach (var power in owner.Creature.Powers.OfType<IOnMinionSacrificed>().ToList())
        {
            await power.OnMinionSacrificed(choiceContext);
        }
    }

    private async Task TriggerDeathPowers()
    {
        var owner = Creature.PetOwner;
        if (owner is null)
            return;

        foreach (var power in owner.Creature.Powers)
        {
            if (power is DeathHowlPower deathHowl)
                await deathHowl.HandleMinionDeath(this);
        }
    }
}