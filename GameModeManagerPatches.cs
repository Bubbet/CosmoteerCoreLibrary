using System.Reflection;
using Cosmoteer.Game.Multiplayer;
using Cosmoteer.Modes;
using HarmonyLib;

namespace CosmoteerCoreLibrary
{
    [HarmonyPatch]
    public static class GameModeManagerPatches
    {
        [HarmonyPostfix, HarmonyPatch(typeof(GameModeManager), nameof(GameModeManager.AllowMPInput))]
        public static void PrefixAllowMPInput(MPInput mpInput, ref bool __result)
        {
            if (!__result)
            {
                __result |= ModMpInputs.Contains(mpInput.GetType());
            }
        }
        
        private static IEnumerable<Type> _modMPInputs;
        public static IEnumerable<Type> ModMpInputs
        {
            get
            {
                if (_modMPInputs != null) return _modMPInputs;
                var attrType = typeof(ModMPInputAttribute);
                var flags = BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance;
                var objs = LoadedTypes.Where(f => f.IsDefined(attrType)).ToList();
                _modMPInputs = objs;
                return _modMPInputs;
            }
        }
    }
}