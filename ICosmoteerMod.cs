using Cosmoteer.Mods;

namespace CosmoteerCoreLibrary
{
    public interface ICosmoteerMod
    {
        public ModInfo Info { get; set; }

        virtual void PrefixApplyPreloadMods()
        {
        }

        virtual void PostfixApplyPreloadMods()
        {
        }
    }
}