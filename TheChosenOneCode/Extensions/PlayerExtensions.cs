using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using TheChosenOne.TheChosenOneCode.Minions;
using TheChosenOne.TheChosenOneCode.Powers;

namespace TheChosenOne.TheChosenOneCode.Extensions;

public static class PlayerExtensions
{
    public static bool HasRelic<T>(this Player player) where T : RelicModel
    {
        var found = player.GetRelic<T>();
        return found != null;
    }

    public static async Task<TMinion?> AddMinion<TMinion>(this Player player, bool upgraded = false) where TMinion : BaseMinion
    {
	    var pet = await PlayerCmd.AddPet<TMinion>(player);
	    if (pet.Monster is not TMinion minion)
		    return null;
	    
	    if (upgraded)
		    minion.Upgrade();
	    
	    player.RegisterMinion(minion);
	    
	    return minion;
    }
    
    private static void RegisterMinion(this Player player, BaseMinion minion)
    {
	    player.Creature.GetPower<BloodOfferingPower>()?.RegisterMinion(minion);
    }
}