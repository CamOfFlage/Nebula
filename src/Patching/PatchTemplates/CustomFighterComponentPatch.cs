using Nebula.Patching;

namespace Nebula.Combat;

public abstract class CustomFighterComponentPatch : NebulaPatch
{
    protected override PatchHandler GetPatchHandler() => CustomFighterComponentPatchHandler.Instance;
    public abstract string FighterId { get; }
    public abstract Type CustomComponent { get; }
}