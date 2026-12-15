using Il2CppPhoton.Deterministic;
using Il2CppQuantum_Weapons;
using Il2CppQuantum_Systems;
using Il2CppQuantum_Core;
using Il2CppQuantum;
using MelonLoader;
using HarmonyLib;

namespace DascoDynamics;

public static class BouncyEMP__patchCollection
{

    public static bool EMPChargeIsTryingDamage;

    [HarmonyPatch(typeof(EMPGrenadeSystem))]
    public static class EMPGrenadeSystem__patches
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(EMPGrenadeSystem.EMPGrenadeEffect_PrePhysics))]
        public unsafe static void EMPGrenadeEffect_PrePhysics__postfix(Frame f, EntityRef grenadeEntity)
        {

            if (!Configurables.Misc.EnableBouncyEMP) return;

            EMPgrenade* empGrenade = f.GetPointer<EMPgrenade>(grenadeEntity);
            Grenade* grenade = f.GetPointer<Grenade>(grenadeEntity);
            EMPStage empStage = EMPGrenadeSystem.GetStage(ref *grenade, ref *empGrenade);
            Transform3D* transform3d = f.GetPointer<Transform3D>(grenadeEntity);
            PhysicsBody3D* body3d = f.GetPointer<PhysicsBody3D>(grenadeEntity);
            if (empStage is EMPStage.Pulsing && empGrenade->pulseTimer == EMPGrenadeSystem.PulseIntervalTicks)
            {

                Health* health = f.GetPointer<Health>(grenadeEntity);
                int healthCapacity = 15 * 8;
                health->healthCapacity = healthCapacity;

                body3d->Mass = FP._10 * 8;
                body3d->Drag = FP._10 * 5;


                var empStat = WeaponStats.stats[(int)EquipmentID.EMPgrenade];
                Explosion explosion = empStat.secondaryStats.CreateExplosion(grenade->killTag, EquipmentID.EMPgrenade, FPVector3.Zero);

                explosion.damageData.machineDamage = 0;
                explosion.damageData.organicDamage = 0;

                ExplosionSystem_PrePhysics.Spawn(f, transform3d->Position, grenade->bouncePos, EquipmentID.EMPgrenade, explosion, true);
            }

            if (empStage is EMPStage.Recharging)
            {
                body3d->Mass = FP._0_05; // default was 0.05;
                body3d->Drag = FP._0_10 * 5; // default was 0.5;
            }
        }
    }
}
