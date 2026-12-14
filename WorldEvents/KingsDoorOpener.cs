using Alkawa.Gameplay;
using Alkawa.Gameplay.Player.Components;

namespace TLCArchipelago_Client
{
    //Class for handling the opening and closing of the palace door, which leads to the endgame. This will always be tied to the key of kings, which will be the major end goal of basically every archipelago run. 
    public static class DoorOpener
    {
        public static bool Unlocked;
        static float enforceUntil;
        static float applyAfter;
        static bool wasLoaded;
        static bool loggedMiss;
        static bool lastUnlocked;
        static float nextTick;
        static UnityEngine.GameObject cached;
        const string DoorScene = "CIT_UPP_18_Darius_Door_Design";
        const string RootName = "Design";
        const string PathInRoot = "CIT UPP 18 DARIUS DOOR/_NPC_/MAN_Activate_Alkara_AfterDarius/MAN_Deactivate_Opening_Darius_Door";

        public static void Tick()
        {
            float t0 = UnityEngine.Time.unscaledTime;
            if (t0 < nextTick) return;
            nextTick = t0 + 1f;
            try
            {
                var p = ItemDelivery.GetPlayer();
                if (p != null && !p.IsInjectingProgressionData)
                    Unlocked = p.PlayerInventory.GetItemAmount(EItemType.QuestItem_KingsKey) > 0;
        
                var sc = UnityEngine.SceneManagement.SceneManager.GetSceneByName(DoorScene);

                bool loaded = sc.IsValid() && sc.isLoaded;
                float now = UnityEngine.Time.realtimeSinceStartup;
                if (loaded && !wasLoaded)
                {
                    applyAfter = now + 2.5f;
                    enforceUntil = now + 8f;
                    cached = null;
                    loggedMiss = false;
                    Plugin.BepinLogger.LogInfo("DoorOpener: door scene loaded");
                }
                if (!loaded) cached = null;
                wasLoaded = loaded;
                if (Unlocked != lastUnlocked)
                {
                    lastUnlocked = Unlocked;
                    if (loaded)
                    {
                        applyAfter = now + 0.5f;
                        enforceUntil = now + 8f;
                        Plugin.BepinLogger.LogInfo($"DoorOpener: unlocked changed to {Unlocked}, applying");
                    }
                }
                if (!loaded || now < applyAfter || now > enforceUntil) return;

                if (cached == null)
                {
                    foreach (var root in sc.GetRootGameObjects())
                    {
                        if (root == null || root.name != RootName) continue;
                        var t = root.transform.Find(PathInRoot);
                        if (t != null) { cached = t.gameObject; break; }
                    }
                    if (cached == null && !loggedMiss) { loggedMiss = true; Plugin.BepinLogger.LogInfo("DoorOpener: door object not found"); }
                }
                if (cached != null && cached.activeSelf != Unlocked)
                {
                    cached.SetActive(Unlocked);
                    Plugin.BepinLogger.LogInfo($"DoorOpener: set door object = {Unlocked}");
                }
            }
            catch (System.Exception ex) { Plugin.BepinLogger.LogInfo("DoorOpener failed: " + ex.Message); }
        }
    }
}