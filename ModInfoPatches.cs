using Cosmoteer.Data;
using Cosmoteer.Mods;
using HarmonyLib;

namespace CosmoteerCoreLibrary
{
    [HarmonyPatch]
    public static class ModInfoPatches
    {
        private static bool _prefixApplyPreloadMods;
        [HarmonyPostfix, HarmonyPatch(typeof(ModInfo), nameof(ModInfo.LoadMods))]
        public static void LoadMods(List<ModInfo> __result)
        {
            if (_prefixApplyPreloadMods) return;
            Instance.Log.LogInfo("Applying Prefix Preload Mods");
            foreach (var pluginInfo in OrderedPlugins)
            {
                if (pluginInfo.Instance is not ICosmoteerMod mod) continue;
                var enabledModInfo = __result.Find(x => x.ID == pluginInfo.Metadata.GUID);
                if (enabledModInfo == null) continue;
                try
                {
                    mod.Info = enabledModInfo;
                    mod.PrefixApplyPreloadMods();
                }
                catch (Exception e)
                {
                    Instance.Log.LogError($"Error applying Prefix Preload Mods for {pluginInfo.Metadata.GUID}: {e}");
                }
            }
            _prefixApplyPreloadMods = true;
        }

        private static bool _prefixApplyPostloadMods;
        [HarmonyPostfix, HarmonyPatch(typeof(Assets), nameof(Assets.ApplyPreLoadMods))]
        public static void ApplyPreloadMods()
        {
            if (_prefixApplyPostloadMods) return;
            Instance.Log.LogInfo("Applying Postfix Preload Mods");
            foreach (var pluginInfo in OrderedPlugins)
            {
                if (pluginInfo.Instance is not ICosmoteerMod mod || mod.Info == null) continue;
                try
                {
                    mod.PostfixApplyPreloadMods();
                } catch (Exception e)
                {
                    Instance.Log.LogError($"Error applying Postfix Preload Mods for {pluginInfo.Metadata.GUID}: {e}");
                }
            }

            _prefixApplyPostloadMods = true;
        }
    }
}