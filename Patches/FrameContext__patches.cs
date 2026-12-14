using Il2CppPhoton.Deterministic;
using Il2CppQuantum.Physics3D;
using Il2CppQuantum_Weapons;
using Il2CppQuantum_Game;
using Il2CppQuantum.Core;
using Il2CppQuantum;
using HarmonyLib;
using MelonLoader;

namespace DascoDynamics.Patches;

#if DEBUG
[HarmonyPatch(typeof(FrameContext))]
public static class FrameContext__patches
{

    static Il2CppSystem.Collections.Generic.List<EntityRef> entityRefs = new();
    [HarmonyPostfix]
    [HarmonyPatch(nameof(FrameContext.OnFrameSimulationBegin))]
    public static unsafe void OnFrameSimulationBegin__postfix(FrameBase f)
    {

        if (!f.IsVerified)
            return;

        entityRefs.EnsureCapacity(f._usedCount - f._freeCount);
        f.GetAllEntityRefs(entityRefs);
        if (f.TryCast<Frame>() is Frame frame)
        {

            foreach (EntityRef entityRef in entityRefs)
            {
                if (f.Has<HoverBike>(entityRef))
                {
                    HoverBike* bike = f.GetPointer<HoverBike>(entityRef);
                    if (bike->honking)
                    {
                        MelonLogger.Msg("Honkin my shitt");
                        MelonLogger.Msg(frame.RuntimeConfig.Seed);
                    }
                }
            }

        }
        entityRefs.Clear();
    }
}

#endif
