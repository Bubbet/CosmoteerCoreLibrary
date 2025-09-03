using Cosmoteer.Localization;
using Halfling.ObjectText;

namespace CosmoteerCoreLibrary
{
    public static class StringsExtensions
    {
        static StringsExtensions()
        {
            Strings.LanguageLoaded += (_, _) =>
            {
                s_cachedStrings.Clear();
                s_cachedCounts.Clear();
            };
        }
        private static Dictionary<string, string[]> s_cachedStrings = [];
        private static Dictionary<string, int> s_cachedCounts = [];
        
        /// <summary>
        /// Returns the string matching the specified key.
        /// </summary>
        // Token: 0x06004365 RID: 17253 RVA: 0x00A5B554 File Offset: 0x00A5B554
        public static string[] GetTexts(string key)
        {
            if (key == null)
            {
                throw new ArgumentNullException("key");
            }

            if (!Strings.IsLoaded)
            {
                throw new InvalidOperationException("Cannot call GetText() before strings are loaded.");
            }

            string[] ret;
            if (!s_cachedStrings.TryGetValue(key, out ret))
            {
                OTParentNode node;
                if (TryFindStrings(Strings.s_loadedStrings, key, out node, false) ||
                    TryFindStrings(Strings.s_defaultStrings, key, out node, true))
                {
                    ret = node.LocalChildren.Select(x => ((OTFieldNode)x).ToString()).ToArray();
                }
                else
                {
                    ret = [];
                }

                s_cachedStrings.TryAdd(key, ret);
            }

            return ret;
        }
        
        
        /// <summary>
        /// Returns the string matching the specified key.
        /// </summary>
        // Token: 0x06004365 RID: 17253 RVA: 0x00A5B554 File Offset: 0x00A5B554
        public static int GetCount(string key)
        {
            if (key == null)
            {
                throw new ArgumentNullException("key");
            }

            if (!Strings.IsLoaded)
            {
                throw new InvalidOperationException("Cannot call GetText() before strings are loaded.");
            }

            int ret;
            if (!s_cachedCounts.TryGetValue(key, out ret))
            {
                OTParentNode node;
                if (TryFindStrings(Strings.s_loadedStrings, key, out node, false) ||
                    TryFindStrings(Strings.s_defaultStrings, key, out node, true))
                {
                    ret = node.LocalChildren.Count;
                }
                else
                {
                    ret = -1;
                }

                s_cachedCounts.TryAdd(key, ret);
            }

            return ret;
        }

        /// <summary>
        /// Attempts to find the specified string in any of the specified files.
        /// </summary>
        // Token: 0x06004373 RID: 17267 RVA: 0x00A5BD30 File Offset: 0x00A5BD30
        private static bool TryFindStrings(List<OTFile> files, string key, out OTParentNode node,
            bool allowEmptyArray)
        {
            for (int i = files.Count - 1; i >= 0; i--)
            {
                IOTNode j;
                if (files[i].TryFindAtPath(key, out j, true))
                {
                    node = (OTParentNode)j;
                    if (allowEmptyArray || node.Count > 0)
                    {
                        return true;
                    }
                }
            }

            node = null;
            return false;
        }
    }
}