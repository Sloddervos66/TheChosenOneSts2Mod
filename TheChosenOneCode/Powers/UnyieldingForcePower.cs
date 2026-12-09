using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TheChosenOne.TheChosenOneCode.Enums;

namespace TheChosenOne.TheChosenOneCode.Powers;

public sealed class UnyieldingForcePower : TheChosenOnePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override LocString Description => new("powers", $"{Id.Entry}.{(IsAwakened ? "descriptionAwakened" : "description")}");

    protected override string SmartDescriptionLocKey =>
        $"{Id.Entry}.{(IsAwakened ? "smartDescriptionAwakened" : "smartDescription")}";
    
    private bool IsAwakened => Owner.Player?.Character is Character.TheChosenOne { CurrentState: CharacterState.Awakened };
    private bool _hasAlreadyGainedBlock;

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext, 
        Creature? dealer, 
        DamageResult result, 
        ValueProp props,
        Creature target, 
        CardModel? cardSource)
    {
        if (dealer != Owner ||
            !IsAwakened)
            return;

        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Move | ValueProp.Unpowered, null);
    }

    public override async Task AfterBlockGained(
        Creature creature, 
        decimal amount, 
        ValueProp props,
        CardModel? cardSource)
    {
        if (amount < 1m ||
            creature != Owner ||
            IsAwakened ||
            _hasAlreadyGainedBlock)
            return;

        _hasAlreadyGainedBlock = true;
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Move | ValueProp.Unpowered, null);
        
        _hasAlreadyGainedBlock = false;
    }
}