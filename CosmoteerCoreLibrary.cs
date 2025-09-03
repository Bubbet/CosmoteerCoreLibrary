global using static CosmoteerCoreLibrary.CosmoteerCoreLibrary;
using BepInEx;
using BepInEx.NET.Common;

namespace CosmoteerCoreLibrary
{
    [BepInPlugin(GUID, NAME, VERSION)]
    public class CosmoteerCoreLibrary : BasePlugin
    {
        public const string GUID = "dev.bubbet.cosmoteercorelibrary";
        public const string NAME = "Cosmoteer Core Library";
        public const string VERSION = "1.0.0";
        
        public static CosmoteerCoreLibrary Instance = null!;
        public static readonly List<PluginInfo> OrderedPlugins = [];
        private static IEnumerable<Type>? _loadedTypes;

        public static IEnumerable<Type> LoadedTypes => _loadedTypes ??= AppDomain.CurrentDomain.GetAssemblies().SelectMany(Halfling.Extensions.GetLoadableTypes);

        public override void Load()
        {
            Instance = this;
            NetChainloader.Instance.PluginLoaded += info =>
            {
                OrderedPlugins.Add(info);
            };
            HarmonyInstance.PatchAll();
        }
    }
}