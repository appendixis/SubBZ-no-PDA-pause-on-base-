using BepInEx;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Json;
using Nautilus.Options;
using Nautilus.Options.Attributes;
using UnityEngine;
using UWE;

namespace NoPausePDAOnBase
{
    [Menu("No PDA Pause On Base")]
    public class ModConfig : ConfigFile
    {
        [Toggle("Disable pause PDA on base",
                Tooltip = "When checked, the game will NOT pause when opening PDA while inside a base. Outside the base, pause works as normal.")]
        public bool DisablePauseOnBase = true;
    }

    [BepInPlugin("com.appendixis.nopausepdaonbase", "No PDA Pause On Base", "1.0.0")]
    [BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
    public class MainPlugin : BaseUnityPlugin
    {
        private static ModConfig _config;

        private void Awake()
        {
            _config = OptionsPanelHandler.RegisterModOptions<ModConfig>();
            Harmony.CreateAndPatchAll(typeof(PDA_ManagedUpdate_Patch));
            Logger.LogInfo("No PDA Pause On Base mod loaded!");
        }

        public static bool IsModEnabled()
        {
            return _config?.DisablePauseOnBase ?? true;
        }
    }

    [HarmonyPatch(typeof(PDA))]
    [HarmonyPatch("ManagedUpdate")]
    public static class PDA_ManagedUpdate_Patch
    {
        [HarmonyPostfix]
        public static void Postfix()
        {
            if (MainPlugin.IsModEnabled() && Player.main != null && Player.main.IsInBase())
            {
                if (FreezeTime.GetTopmostId() == FreezeTime.Id.PDA)
                {
                    FreezeTime.Set(FreezeTime.Id.PDA, 0f);
                }
            }
        }
    }
}