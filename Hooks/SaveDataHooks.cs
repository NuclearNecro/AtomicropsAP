using Atomicrops.Game.Data;
using SharedLib;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtomicropsAP.Hooks
{
    public class SaveDataHooks
    {
        public SaveDataHooks()
        {
            On.SaveLoadUtils.Save += (_, _, _, _, _) => { };
            On.Atomicrops.Game.Data.ProfileModelController.Load += ProfileModelController_Load;
            On.Atomicrops.Game.Data.GameDataSaveLoad.LoadFromDisk += (_, _, _) => { };
            On.Atomicrops.Game.Data.GameDataSaveLoad.HasSaveFile += GameDataSaveLoad_HasSaveFile;
            On.AchievementSaveLoad._saveUnlock += AchievementSaveLoad__saveUnlock;
            On.SitchMetaDlc16ShopUnlock.Awake += (_, _) => { };
            On.Atomicrops.Game.Scenes.Farm.FarmSceneManager._cropsSafeMessage += FarmSceneManager__cropsSafeMessage;
            On.TractorShop.Stock += TractorShop_Stock;
            On.GardeningShop.Stock += GardeningShop_Stock; ;
            On.GunShop.Stock += GunShop_Stock; ;
            On.MedicalShop.Stock += MedicalShop_Stock; ;
            On.EligibleShop.OnEnable += EligibleShop_OnEnable; ;
        }

        public static bool EligibleShopUnlocked;
        public static EligibleShop EligibleShopUpperInstance;
        public static EligibleShop EligibleShopLowerInstance;
        private void EligibleShop_OnEnable(On.EligibleShop.orig_OnEnable orig, EligibleShop self)
        {
            if (EligibleShopUnlocked)
            {
                orig(self);
            }
            else
            {
                if (self.transform.position.y > 5)
                {
                    EligibleShopUpperInstance = self;
                }
                else
                {
                    EligibleShopLowerInstance = self;
                }
                Plugin.Log(self.transform.position.ToString());
            }
        }

        public static bool MedicalShopUnlocked;
        public static MedicalShop MedicalShopInstance;
        private void MedicalShop_Stock(On.MedicalShop.orig_Stock orig, MedicalShop self)
        {
            if (MedicalShopUnlocked)
            {
                orig(self);
            }
            else
            {
                MedicalShopInstance = self;
            }
        }

        public static bool GunShopUnlocked;
        public static GunShop GunShopInstance;
        private void GunShop_Stock(On.GunShop.orig_Stock orig, GunShop self)
        {
            if (GunShopUnlocked)
            {
                orig(self);
            }
            else 
            {
                GunShopInstance = self; 
            }
        }

        public static bool GardeningShopUnlocked;
        public static GardeningShop GardeningShopInstance;

        private void GardeningShop_Stock(On.GardeningShop.orig_Stock orig, GardeningShop self)
        {
            if (GardeningShopUnlocked)
            {
                orig(self);
            }
            else
            {
                GardeningShopInstance = self;
            }
        }

        public static bool TractorShopUnlocked;
        public static TractorShop TractorShopInstance;
        private void TractorShop_Stock(On.TractorShop.orig_Stock orig, TractorShop self)
        {
            if (TractorShopUnlocked)
            {
                orig(self);
            }
            else
            {
                TractorShopInstance = self;
            }
        }

        private System.Collections.IEnumerator FarmSceneManager__cropsSafeMessage(On.Atomicrops.Game.Scenes.Farm.FarmSceneManager.orig__cropsSafeMessage orig, Atomicrops.Game.Scenes.Farm.FarmSceneManager self)
        {
            yield return null;
        }

        private IEnumerable<UnityEngine.WaitForSecondsRealtime> AchievementSaveLoad__saveUnlock(On.AchievementSaveLoad.orig__saveUnlock orig, AchievementSaveLoad self, AchievementDef def)
        {
            yield return null;
        }

        private bool GameDataSaveLoad_HasSaveFile(On.Atomicrops.Game.Data.GameDataSaveLoad.orig_HasSaveFile orig, string fileName)
        {
            return false;
        }

        private void ProfileModelController_Load(On.Atomicrops.Game.Data.ProfileModelController.orig_Load orig)
        {
            ProfileModelController._init();
            ProfileModelController._model = new ProfileModel();
            ProfileModelController._model.EnsureAndVersionUp();
            ProfileModelController._model.TutorialComplete = new Atomicrops.Core.Models.BoolModel(true);
            ProfileModelController._model.IntroCinematicPlayed = new Atomicrops.Core.Models.BoolModel(true);
            ProfileModelController._model.TutorialGunBreakComplete = new Atomicrops.Core.Models.BoolModel(true);
            ProfileModelController._model.TutorialFirstDayGoExplore = true;
            ProfileModelController._model.TutorialFirstHit = true;
            ProfileModelController._model.TutorialOverkill = true;
        }
    }
}
