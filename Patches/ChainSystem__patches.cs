using Il2CppQuantum_Weapons;
using Il2CppQuantum;
using HarmonyLib;

namespace DascoDynamics.Patches;

#if LEGACY_CHAIN_HOOK_EDIT
[HarmonyPatch(typeof(ChainSystem))]
public static class ChainSystem__patches
{

    [HarmonyPostfix]
    [HarmonyPatch(nameof(ChainSystem.WhipFinished))]
    public unsafe static void WhipFinished(Frame f, ChainSystem.Filter filter, bool triggerHeld)
    {
        if (triggerHeld)
        {
            StickyWeapon* stickyWeapon = (StickyWeapon*)filter.stickyWeapon;
            stickyWeapon->maxStickTime = Configurables.Chain.MaxStickTime;
            stickyWeapon->mandatoryStickTime = Configurables.Chain.MandatoryStickTime;
            stickyWeapon->tags = Configurables.Chain.Tags;
        }
    }

}
#endif

