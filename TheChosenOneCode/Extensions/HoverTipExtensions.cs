using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using TheChosenOne.TheChosenOneCode.Minions;

namespace TheChosenOne.TheChosenOneCode.Extensions;

public static class HoverTipExtensions
{
    public static IHoverTip FromMonster<T>(bool upgraded = false) where T : BaseMinion
    {
        var monster = ModelDb.Monster<T>();
        monster.IsUpgraded = upgraded;
        
        return GetHoverTipFromMinion(monster, false);
    }

    public static IHoverTip FromMonster(BaseMinion monster, bool inCombat)
    {
        return GetHoverTipFromMinion(monster, inCombat);
    }

    private static HoverTip GetHoverTipFromMinion(BaseMinion minion, bool inCombat)
    {
        var description = inCombat
            ? minion.CombatDescription
            : minion.Description;
        
        minion.DynamicVars.AddTo(description);
        description.Add("MaxInitialHp", minion.MaxInitialHp);

        return new HoverTip(minion.Title, description);
    }
}