using BoneLib;
using BoneLib.BoneMenu;
using BoneLib.Notifications;
using HarmonyLib;
using Il2CppSLZ.Marrow;
using Il2CppSLZ.VRMK;
using MelonLoader;
using UnityEngine;
using Page = BoneLib.BoneMenu.Page;

[assembly: MelonInfo(typeof(LimitlessVelocity.Core), "Vehicle Overloader", "1.0.0", "Cirket", null)]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace LimitlessVelocity
{
    public class Core : MelonMod
    {
        //public static float playerSpeedMultiplier = 1f;
        public static float vehicleSpeedMultiplier = 2f;
        public static bool isEnabled;
        private static bool _preferencesSetup = false;


        public static MelonPreferences_Category MelonPrefCategory;
        public static MelonPreferences_Entry<bool> MelonPrefEnabled;
        public static MelonPreferences_Entry<float> VehicleSpeedSetting;

        public static Page mainPage;
        public static BoolElement enabledElement;
        public static FloatElement strengthElement;
        public static string bundlePath;
        public static AssetBundle bundle;
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("LimitlessVelocity Initialized.");
            SetupMelonPrefs();
            SetupBoneMenu();
        }

        public static void SetupMelonPrefs()
        {
            MelonPrefCategory = MelonPreferences.CreateCategory("VehicleOverloader");
            MelonPrefEnabled = MelonPrefCategory.CreateEntry("isEnabled", true);
            VehicleSpeedSetting = MelonPrefCategory.CreateEntry<float>("Vehicle Speed Multiplier", vehicleSpeedMultiplier);

            isEnabled = MelonPrefEnabled.Value;
            vehicleSpeedMultiplier = VehicleSpeedSetting.Value;

            _preferencesSetup = true;
        }

        public override void OnPreferencesLoaded()
        {
            if (!_preferencesSetup)
            {
                return;
            }

            isEnabled = MelonPrefEnabled.Value;
            vehicleSpeedMultiplier = VehicleSpeedSetting.Value;

            enabledElement.Value = isEnabled;
            strengthElement.Value = vehicleSpeedMultiplier;
        }
        public static void SetupBoneMenu()
        {
            mainPage = Page.Root.CreatePage("Vehicle Overloader", Color.red);
            enabledElement = mainPage.CreateBool("Enabled", Color.white, isEnabled, OnSetEnabled);
            strengthElement = mainPage.CreateFloat("Vehicle Speed Multiplier", Color.red, vehicleSpeedMultiplier, 0.5f, 0.5f, 100f, OnSetStrength);

            FunctionElement resetElement = mainPage.CreateFunction("Reset Preferences", Color.red, OnResetPreferences);
        }

        public static void OnSetStrength(float value)
        {
            vehicleSpeedMultiplier = value;
            VehicleSpeedSetting.Value = vehicleSpeedMultiplier;
            MelonPrefCategory.SaveToFile(false);
            
        }

        public static void OnSetEnabled(bool value)
        {
            isEnabled = value;
            MelonPrefEnabled.Value = isEnabled;
            MelonPrefCategory.SaveToFile(false);
        }

        public static void OnResetPreferences()
        {
            vehicleSpeedMultiplier = 2f;
            VehicleSpeedSetting.Value = vehicleSpeedMultiplier;
            strengthElement.Value = vehicleSpeedMultiplier;
            MelonPrefCategory.SaveToFile(false);

            Notifier.Send(new Notification()
            {
                PopupLength = 4,
                Type = NotificationType.Information,
                ShowTitleOnPopup = true,
                Title = "Vehicle Overloader",
                Message = "Preferences have been reset."
            });
        }


        // old idea
        //[HarmonyPatch(typeof(Il2CppSLZ.VRMK.Avatar), "ComputeBaseStats")]
        //public static class AvatarComputeStatChange
        //{
        //    public static void Postfix(Il2CppSLZ.VRMK.Avatar __instance)
        //    {
        //        __instance._speed = __instance._speed * Core.playerSpeedMultiplier;
        //        Melon<Core>.Logger.Msg("Overloaded player speed.");
        //    }
        //}

        [HarmonyPatch(typeof(Atv), "Start")]

        public static class AtvGoFastAsFuckBoiii
        {
            public static void Postfix(Atv __instance)
            {
                __instance.maxSpeed = __instance.maxSpeed * Core.vehicleSpeedMultiplier;
                Melon<Core>.Logger.Msg("Overloaded " + __instance.gameObject.name + "'s max speed.");
            }
        }
    }

}