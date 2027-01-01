using Il2CppInterop.Runtime;
using Nebula.Patching;
using Noname.Worldless.Combat;

namespace Nebula.Combat;

internal class CustomFighterComponentPatchHandler : PatchHandler
{
    public static CustomFighterComponentPatchHandler Instance;
    public override Type GetPatchType() => typeof(CustomFighterComponentPatch);

    public void PatchFighter(Fighter fighter)
    {
        if (HandleEarly(fighter))
        {
            Plugin.logger.LogDebug("CustomFighterComponent patcher called before all patches loaded, waiting!");
            return;
        }
        Plugin.logger.LogDebug($"CustomFighterComponent patcher patching {fighter.name}");
        foreach (NebulaPatch nebulaPatch in Patches)
        {
            CustomFighterComponentPatch patch = nebulaPatch as CustomFighterComponentPatch;
            if (patch == null) return;
            if (fighter.name == patch.FighterId)
            {
                fighter.gameObject.AddComponent(Il2CppType.From(patch.CustomComponent));
            }
        }
    }
}