using Il2CppQuantum;
using Il2CppPhoton.Deterministic;
namespace DascoDynamics;

public static partial class Configurables
{

    public static class Misc
    {
        public static bool EnableCustomWeaponPricing = true;
        public static bool EnableStatRebalances = true;
        public static bool EnableBouncyEMP = true;

    }

    public static class AntiYeet
    {
        public static readonly FP AngularVelThreshold = FP.FromFloat_UNSAFE(256f);
        public static readonly FP VelThreshold = FP.FromFloat_UNSAFE(16f);

    }

    /// IF YOU CHANGE A VALUE I WOULD RECOMMEND WRITING A COMMENT TO WHAT IT WAS ORIGINALLY SO YOU CAN RESTORE DEFAULT IF YOU DONT LIKE CHANGE
    public static class Chain
    {
        public const int MaxStickTime = 250;
        public const int MandatoryStickTime = 15;
        public const StickyWeaponTags Tags = StickyWeaponTags.checkTerrain | StickyWeaponTags.stickingToEntity | StickyWeaponTags.mayBeHoldingOnToCosmetic;

        public static readonly FP Length = FP.FromFloat_UNSAFE(1.68f);
        public static readonly FP Range = FP._5;
        public static readonly FP MaxConnectLength = FP._4; // this is the length of the chain while its sticking onto an entity

    }

    public static class ChainSaw
    {
        public static readonly FP Range = FixedPointDefinitions.fp0_4;
    }

    public static class TrafficSign
    {
        public static readonly FP Range = FP.FromFloat_UNSAFE(15f);
        public static readonly FP PoleLength = FP.FromFloat_UNSAFE(1.1f);

    }

    public static class Crowbar
    {
        public const int MaxStickTime = 140;
        public const int MandatoryStickTime = 4;

        public const StickyWeaponTags Tags = StickyWeaponTags.stickingToEntity | StickyWeaponTags.mayBeHoldingOnToCosmetic;
    }

    public static class Shotgun
    {
        public static readonly FP MaxDot = FP._0_75;
    }

    public static class Caltrops
    {
        public static readonly FP caltropRadius = FP._0_05;
        public static readonly FP maxHuntDistance = FP._4;

        public static readonly DamageData AttachDamage = new()
        {
            damageDecal = DamageDecalID.None,
            damageSourceID = 106,
            damageType = DamageType.Pierce,

            machineDamage = FP.FromFloat_UNSAFE(0.35f),
            organicDamage = FP.FromFloat_UNSAFE(0.5f),

            pushImpulse = FP.FromFloat_UNSAFE(0.35f),
            screenShakeFac = FP.FromFloat_UNSAFE(1f),
            stunFac = FP.FromFloat_UNSAFE(2f),
            unsaddleFac = FP.FromFloat_UNSAFE(1f),
        };
    }
}
