using AtomicropsAP.Archipelago;
using AtomicropsAP.Hooks;
using AtomicropsAP.Utils;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace AtomicropsAP
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGUID = "com.NuclearNecrosis.AtomicropsAP";
        public const string PluginName = "AtomicropsAP";
        public const string PluginVersion = "0.0.1";

        public const string ModDisplayInfo = $"{PluginName} v{PluginVersion}";
        private const string APDisplayInfo = $"Archipelago v{ArchipelagoClient.APVersion}";
        public static ManualLogSource BepinLogger;
        public static ArchipelagoClient ArchipelagoClient;

        public static SaveDataHooks SaveDataHooks;
        public static YearHook YearHook;

        public static void Log(string message, bool logToAP = true)
        {
            BepinLogger.LogInfo(message);
            ArchipelagoConsole.LogMessage(message);
        }

        private void Awake()
        {
            // Plugin startup logic
            BepinLogger = Logger;
            ArchipelagoClient = new ArchipelagoClient();
            ArchipelagoConsole.Awake();

            SaveDataHooks = new SaveDataHooks();
            YearHook = new YearHook();

            ArchipelagoConsole.LogMessage($"{ModDisplayInfo} loaded!");
        }
        private void Update()
        {
#if DEBUG
            if (UnityEngine.Input.GetKeyDown(KeyCode.F1)) 
            {
                Atomicrops.Game.GameState.GameStateManager.GoToTown();
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.F2))
            {
                Atomicrops.Game.GameState.GameStateManager.GoToFarmForFinalBoss();
            }

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                SaveDataHooks.TractorShopUnlocked = !SaveDataHooks.TractorShopUnlocked;
                Log($"Tractor Shop {SaveDataHooks.TractorShopUnlocked}");
                if (SaveDataHooks.TractorShopInstance)
                {
                    SaveDataHooks.TractorShopInstance.Stock();
                }
            }
#endif      
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                SaveDataHooks.GardeningShopUnlocked = !SaveDataHooks.GardeningShopUnlocked;
                Log($"Gardening Shop {SaveDataHooks.GardeningShopUnlocked}");
                if (SaveDataHooks.GardeningShopInstance) 
                {
                    SaveDataHooks.GardeningShopInstance.Stock();
                }
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                SaveDataHooks.GunShopUnlocked = !SaveDataHooks.GunShopUnlocked;
                Log($"Gun Shop {SaveDataHooks.GunShopUnlocked}");
                if (SaveDataHooks.GunShopInstance)
                {
                    SaveDataHooks.GunShopInstance.Stock();
                }
            }

            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                SaveDataHooks.MedicalShopUnlocked = !SaveDataHooks.MedicalShopUnlocked;
                Log($"Medical Shop {SaveDataHooks.MedicalShopUnlocked}");
                if (SaveDataHooks.MedicalShopInstance)
                {
                    SaveDataHooks.MedicalShopInstance.Stock();
                }
            }

            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                SaveDataHooks.EligibleShopUnlocked = !SaveDataHooks.EligibleShopUnlocked;
                Log($"Eligible Shop {SaveDataHooks.EligibleShopUnlocked}");
                if (SaveDataHooks.EligibleShopUpperInstance)
                {
                    SaveDataHooks.EligibleShopUpperInstance.OnEnable();
                }
                if (SaveDataHooks.EligibleShopLowerInstance)
                {
                    SaveDataHooks.EligibleShopLowerInstance.OnEnable();
                }
            }
        }

        private void OnGUI()
        {
            // show the mod is currently loaded in the corner
            GUI.Label(new Rect(16, 16, 300, 20), ModDisplayInfo);
            ArchipelagoConsole.OnGUI();

            string statusMessage;
            // show the Archipelago Version and whether we're connected or not
            if (ArchipelagoClient.Authenticated)
            {
                // if your game doesn't usually show the cursor this line may be necessary
                // Cursor.visible = false;

                statusMessage = " Status: Connected";
                GUI.Label(new Rect(16, 50, 300, 20), APDisplayInfo + statusMessage);
            }
            else
            {
                // if your game doesn't usually show the cursor this line may be necessary
                // Cursor.visible = true;

                statusMessage = " Status: Disconnected";
                GUI.Label(new Rect(16, 50, 300, 20), APDisplayInfo + statusMessage);
                GUI.Label(new Rect(16, 70, 150, 20), "Host: ");
                GUI.Label(new Rect(16, 90, 150, 20), "Player Name: ");
                GUI.Label(new Rect(16, 110, 150, 20), "Password: ");

                ArchipelagoClient.ServerData.Uri = GUI.TextField(new Rect(150, 70, 150, 20),
                    ArchipelagoClient.ServerData.Uri);
                ArchipelagoClient.ServerData.SlotName = GUI.TextField(new Rect(150, 90, 150, 20),
                    ArchipelagoClient.ServerData.SlotName);
                ArchipelagoClient.ServerData.Password = GUI.TextField(new Rect(150, 110, 150, 20),
                    ArchipelagoClient.ServerData.Password);

                // requires that the player at least puts *something* in the slot name
                if (GUI.Button(new Rect(16, 130, 100, 20), "Connect") &&
                    !ArchipelagoClient.ServerData.SlotName.IsNullOrWhiteSpace())
                {
                    ArchipelagoClient.Connect();
                }
            }
            // this is a good place to create and add a bunch of debug buttons
        }
    }
}