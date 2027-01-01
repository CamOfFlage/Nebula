using HarmonyLib;
using Noname.Worldless.Combat;

namespace Nebula.Combat.Hooks;

[HarmonyPatch(typeof(Fighter))]
public class FighterHooks
{
    [HarmonyPatch(nameof(Fighter.Init))]
    [HarmonyPrefix]
    private static void FighterInit(Fighter __instance)
    {
        CustomFighterComponentPatchHandler.Instance.PatchFighter(__instance);
    }
}