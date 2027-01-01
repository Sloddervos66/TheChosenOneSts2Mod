using MegaCrit.Sts2.Core.Combat;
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
	    
	    return minion;
    }

    public static async Task<BaseMinion?> AddMinion(this Player player, BaseMinion source, bool upgraded = false)
    {
	    if (ModelDb.GetById<MonsterModel>(source.Id).ToMutable() is not BaseMinion minion ||
	        player.Creature.CombatState is not { } combatState)
		    return null;

	    var pet = combatState.CreateCreature(minion, player.Creature.Side, null);
	    await PlayerCmd.AddPet(pet, player);
	    
	    if (upgraded)
		    minion.Upgrade();

	    return minion;
    }
}