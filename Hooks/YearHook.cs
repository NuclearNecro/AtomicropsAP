using System;
using System.Collections.Generic;
using System.Text;

namespace AtomicropsAP.Hooks
{
    public class YearHook
    {
        public YearHook() 
        {
            On.YearUnlockChecker.CheckAndUnlock += (_) => { };
            On.Atomicrops.Game.Data.ProfileModelUtils.UnlockNextYear += ProfileModelUtils_UnlockNextYear;
        }

        private int ProfileModelUtils_UnlockNextYear(On.Atomicrops.Game.Data.ProfileModelUtils.orig_UnlockNextYear orig, Atomicrops.Game.Data.ProfileModel model, int currentYear)
        {
            return model.YearsUnlocked.Get();
        }
    }
}
