using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using TheChosenOne.TheChosenOneCode.Enums;

namespace TheChosenOne.TheChosenOneCode.Cards;

public abstract class AwakenedCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : TheChosenOneCard(cost, type, rarity, target)
{
	public bool IsPreviewMode { get; set; }
	
	public override bool AllowCrossCharacterGeneration => false;

	protected const string AwakenedDamage = "AwakenedDamage";
    
    protected bool IsAwakened => 
	    IsPreviewMode ||
	    (IsInCombat && Owner.Character is Character.TheChosenOne { CurrentState: CharacterState.Awakened });

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        description.Add("IsAwakened", IsAwakened);
    }
}