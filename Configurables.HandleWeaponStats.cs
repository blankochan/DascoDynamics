using Il2CppQuantum;
using Il2CppQuantum_Weapons;
using Il2CppPhoton.Deterministic;

namespace DascoDynamics;

public static partial class Configurables
{

    public static void HandleWeaponStats()
    {

        var empStat = WeaponStats.stats[(int)EquipmentID.EMPgrenade];
        empStat.secondaryStats.startAmount = 99;
        empStat.secondaryStats.damage.organicDamage = FP.FromFloat_UNSAFE(1f);
        empStat.secondaryStats.damage.machineDamage = FP.FromFloat_UNSAFE(1f);
        //empStat.secondaryStats.fuseTime = 1;
        empStat.secondaryStats.damage.pushImpulse = FP.FromFloat_UNSAFE(250f);
        empStat.secondaryStats.damage.unsaddleFac = FP.FromFloat_UNSAFE(25f);

        WeaponStats.stats[(int)EquipmentID.EMPgrenade] = empStat;
    }

}
