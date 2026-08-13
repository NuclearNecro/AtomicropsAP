using Atomicrops.Game.Data;
using SharedLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtomicropsAP.Hooks
{
    public class SaveDataHooks
    {
        public SaveDataHooks() 
        {
            On.SaveLoadUtils.Save += SaveLoadUtils_Save;
            On.Atomicrops.Game.Data.ProfileModelController.Load += ProfileModelController_Load;
            On.Atomicrops.Game.Data.GameDataSaveLoad.LoadFromDisk += GameDataSaveLoad_LoadFromDisk;
            On.Atomicrops.Game.Data.GameDataSaveLoad.HasSaveFile += GameDataSaveLoad_HasSaveFile;
        }

        private bool GameDataSaveLoad_HasSaveFile(On.Atomicrops.Game.Data.GameDataSaveLoad.orig_HasSaveFile orig, string fileName)
        {
            return false;
        }

        private void GameDataSaveLoad_LoadFromDisk(On.Atomicrops.Game.Data.GameDataSaveLoad.orig_LoadFromDisk orig, GameData data, string fileName)
        {
            // Do nothing
        }

        private void ProfileModelController_Load(On.Atomicrops.Game.Data.ProfileModelController.orig_Load orig)
        {
            ProfileModelController._init();
            ProfileModelController._model = new ProfileModel();
            ProfileModelController._model.EnsureAndVersionUp();
            ProfileModelController._model.TutorialComplete = new Atomicrops.Core.Models.BoolModel(true);
            ProfileModelController._model.IntroCinematicPlayed = new Atomicrops.Core.Models.BoolModel(true);
        }

        private void SaveLoadUtils_Save(On.SaveLoadUtils.orig_Save orig, object data, string fileNameNoExt, bool ascii, bool doBackup)
        {
            // Do nothing
        }
    }
}
