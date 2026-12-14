using Il2CppPhoton.Deterministic;
using Il2CppQuantum.Physics3D;
using Il2CppQuantum_Weapons;
using Il2CppQuantum;
using HarmonyLib;
using MelonLoader;

namespace DascoDynamics.Patches;

[HarmonyPatch(typeof(StickyWeaponSystem))]
public static class StickyWeaponSystem__patches
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(StickyWeaponSystem.TryStick))]
    public static unsafe void TryStick__postfix(Frame f,
        EntityRef weaponEntity,
        EntityRef humanoidEntity,
        EntityRef hitEntity,
        FPVector3 hitWorldPoint,
        FPVector3 localAnchor,
        bool terrain,
        JointType3D jointType)
    {

        StickyWeapon* stickyWeapon = f.GetPointer<StickyWeapon>(weaponEntity);
        Equipment* equipment = f.GetPointer<Equipment>(weaponEntity);

        if (equipment->eqID == EquipmentID.Chain)
        {
            stickyWeapon->mandatoryStickTime = Configurables.Chain.MandatoryStickTime;
            stickyWeapon->maxStickTime = Configurables.Chain.MaxStickTime;
            stickyWeapon->tags = Configurables.Chain.Tags;
        }

        if (equipment->eqID == EquipmentID.Crowbar)
        {
            stickyWeapon->mandatoryStickTime = Configurables.Crowbar.MandatoryStickTime;
            stickyWeapon->maxStickTime = Configurables.Crowbar.MaxStickTime;
            stickyWeapon->tags = Configurables.Crowbar.Tags;
        }

    }
}
