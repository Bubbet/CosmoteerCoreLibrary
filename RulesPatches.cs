using System.Collections;
using System.Reflection;
using Cosmoteer.Data;
using Halfling.Serialization;
using Halfling.Serialization.Generic;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace CosmoteerCoreLibrary
{
    [HarmonyPatch]
    public static class RulesPatches
    {
        [HarmonyILManipulator, HarmonyPatch(typeof(Rules), MethodType.Constructor, typeof(GenericSerialReader), typeof(ProgressTracker))]
        public static void PatchRulesConstructor(ILContext il)
        {
            var c = new ILCursor(il);
            c.GotoNext(x => x.MatchCallOrCallvirt<GenericSerialReader>(nameof(GenericSerialReader.ReflectiveRead)));
            c.GotoPrev(MoveType.After, x => x.MatchCallOrCallvirt(out var method) && method.Name == nameof(SerialState.SetCustomObject));
            c.Emit(OpCodes.Ldloc_0);
            c.EmitDelegate<Action<SerialState>>(state =>
            {
                foreach (var extraCustomObject in ModCustomObjects)
                {
                    Instance.Log.LogInfo($"Adding extra custom object {extraCustomObject.GetType()}");
                    state.SetCustomObject(extraCustomObject.GetType(), extraCustomObject);
                }
            });
        }

        private static IEnumerable _modCustomObjects;
        public static IEnumerable ModCustomObjects
        {
            get
            {
                if (_modCustomObjects != null) return _modCustomObjects;
                var objs = new List<object>();
                var attrType = typeof(ModCustomObjectAttribute);
                var flags = BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance;
                foreach (var f in LoadedTypes.SelectMany(t => t.GetFields(flags).Where(f => f.IsDefined(attrType, false))))
                {
                    if (!f.IsStatic)
                    {
                        Instance.Log.LogWarning($"Field {f.Name} on type {f.DeclaringType} is not static. ExtraCustomObject will be ignored.");
                        continue;
                    }
                    var value = f.GetValue(null);
                    if (value == null)
                    {
                        Instance.Log.LogWarning($"Field {f.Name} on type {f.DeclaringType} is null. ExtraCustomObject will be ignored.");
                        continue;
                    }
                    objs.Add(value);
                }
                _modCustomObjects = objs;
                return _modCustomObjects;
            }
        }
    }
}