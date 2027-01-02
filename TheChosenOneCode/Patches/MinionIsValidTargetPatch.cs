using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using TheChosenOne.TheChosenOneCode.Cards;
using TheChosenOne.TheChosenOneCode.Enums;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Patches;

[HarmonyPatch]
public class MinionIsValidTargetPatch
{
    public static MethodBase TargetMethod()
    {
        return AccessTools.Method(
            typeof(CardModel),
            nameof(CardModel.IsValidTarget),
            [typeof(Creature)]
        );
    }
    
    public static void Postfix(CardModel __instance, Creature? __0, ref bool __result)
    {
        if (__instance is not TheChosenOneCard card)
            return;

        if ((card.Status != CardStatus.Sacrifice && card.Status != CardStatus.BuffAlly) ||
            card.TargetType != TargetType.AnyAlly)
            return;

        var isLivingMinion = __0 is { IsAlive: true, Monster: BaseMinion };
        if (card.Status == CardStatus.Sacrifice)
            __result = isLivingMinion;
        else if (isLivingMinion)
            __result = true;
    }
}