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
        
        var description = new LocString(
            "monsters",
            monster.Id.Entry + ".description"
        );
        monster.DynamicVars.AddTo(description);
        description.Add("MaxInitialHp", monster.MaxInitialHp);
        
        return new HoverTip(monster.Title, description);
    }
}