using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using TheChosenOne.TheChosenOneCode.Extensions;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class UndyingLegionPower : TheChosenOnePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
	    new MaxHpVar(1m),
        new PowerVar<IntangiblePower>(1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => IsUpgraded 
        ? [HoverTipFactory.FromPower<IntangiblePower>()] 
        : [];
    
    private bool _isUpgraded;
    public bool IsUpgraded
    {
	    get => _isUpgraded;
	    set
	    {
		    AssertMutable();
		    _isUpgraded = value;
		    DynamicVars.MaxHp.BaseValue = value ? 2m : 1m;
	    }
    }

    public override LocString Description => IsUpgraded
	    ? new LocString(locTable, Id.Entry + ".upgradedDescription")
	    : base.Description;

    protected override string SmartDescriptionLocKey => IsUpgraded
	    ? Id.Entry + ".upgradedSmartDescription"
	    : base.SmartDescriptionLocKey;

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented ||
            creature.Monster is not BaseMinion { WasResummoned: false } deadMinion ||
            Owner.Player is not { } player ||
            creature.PetOwner != player)
            return;

        var minion = await player.AddMinion(deadMinion, deadMinion.IsUpgraded);
        if (minion is null)
	        return;

        minion.WasResummoned = true;
        var newCreature = minion.Creature;
        newCreature.SetCurrentHpInternal(DynamicVars.MaxHp.BaseValue);

        if (IsUpgraded) {
	        await PowerCmd.Apply<IntangiblePower>(
		        choiceContext,
		        newCreature,
		        DynamicVars[nameof(IntangiblePower)].BaseValue,
		        Owner,
		        null
	        );
        }
    }
}