using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using TheChosenOne.TheChosenOneCode.Minions;
using HoverTipExtensions = TheChosenOne.TheChosenOneCode.Extensions.HoverTipExtensions;

namespace TheChosenOne.TheChosenOneCode.Patches;

[HarmonyPatch(typeof(Creature), nameof(Creature.HoverTips), MethodType.Getter)]
public class MinionHoverTipsPatch
{
    public static void Postfix(Creature __instance, ref IEnumerable<IHoverTip> __result)
    {
        if (__instance.Monster is not BaseMinion minion)
            return;

        __result = __result
            .Append(HoverTipExtensions.FromMonster(minion, true))
            .Concat(minion.ExtraHoverTips);
    }
}