using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Reflection;
using ConfigTweaks;

namespace KeyForFishingDrag
{
    [BepInPlugin("com.theklander.KeyForFishingDrag", "KeyForFishingDrag", "1.0.0")]
    
    public class Plugin : BaseUnityPlugin
    {
        // ConfigTweaks will automatically bind this field to the config file
        [ConfigField("Drag Key", "Keybinds", Description = "The key to press to activate fishing drag mode")]
        public static KeyCode dragKey = KeyCode.D;

        private void Awake()
        {
            // Plugin startup logic
            Logger.LogInfo($"Plugin com.theklander.KeyForFishingDrag is loaded!");
            Logger.LogInfo($"Drag key set to: {dragKey}");

            // Apply Harmony patches
            Harmony.CreateAndPatchAll(typeof(FishingReelStatePatch));
        }
    }

    [HarmonyPatch(typeof(FishingReelState))]
    [HarmonyPatch("Execute")]
    public class FishingReelStatePatch
    {
        private static FieldInfo mDragPressedField = null;

        static void Postfix(FishingReelState __instance)
        {
            // Initialize reflection field if not already done
            if (mDragPressedField == null && FishingZone._FishingZoneUi != null)
            {
                mDragPressedField = FishingZone._FishingZoneUi.GetType().GetField("mDragPressed",
                    BindingFlags.NonPublic | BindingFlags.Instance);
            }

            // Check if drag key is pressed and set the drag state using reflection
            if (Input.GetKey(Plugin.dragKey))
            {
                if (FishingZone._FishingZoneUi != null && mDragPressedField != null)
                {
                    mDragPressedField.SetValue(FishingZone._FishingZoneUi, true);
                }
            }
            else if (Input.GetKeyUp(Plugin.dragKey))
            {
                if (FishingZone._FishingZoneUi != null && mDragPressedField != null)
                {
                    mDragPressedField.SetValue(FishingZone._FishingZoneUi, false);
                }
            }
        }
    }
}