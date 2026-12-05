using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Models;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Patches;

[HarmonyPatch(typeof(AttackCommand), nameof(AttackCommand.FromMonster))]
public class FromMonsterPatch
{
    public static bool Prefix(AttackCommand __instance, MonsterModel __0, ref AttackCommand __result)
    {
        if (__0 is not BaseMinion) 
            return true;
        
        Traverse.Create(__instance)
            .Property(nameof(AttackCommand.Attacker))
            .SetValue(__0.Creature);
            
        var sourceType = typeof(AttackCommand).GetNestedType(
            "SourceType",
            BindingFlags.NonPublic);
        var monsterSource = Enum.Parse(sourceType!, "Monster");
        
        Traverse.Create(__instance)
            .Field("_sourceType")
            .SetValue(monsterSource);

        __result = __instance.WithNoAttackerAnim();
        
        return false;
    }
}