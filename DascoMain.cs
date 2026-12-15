using MelonLoader;
using Il2CppQuantum_Weapons;
using Il2CppQuantum_Core;
using AirframeAPI.Registration;

[assembly: AirframeModTags(typeof(DascoDynamics.DascoMain), BuildInfo.Tags, VersionPreference.ExactHash)]
[assembly: MelonInfo(typeof(DascoDynamics.DascoMain), BuildInfo.Name, BuildInfo.Version, BuildInfo.Authors)]

namespace DascoDynamics;

public class DascoMain : MelonMod
{

    public override void OnLateInitializeMelon()
    {
        if (Configurables.Misc.EnableCustomWeaponPricing)
            Patches.GetPriceNativeHook.Init();
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (sceneName is "MenuScene")
            LoadStats();
    }

    public void OnGizmoLoaded()
    {
        LoadStats();
    }

    public void LoadStats()
    {
        if (Configurables.Misc.EnableStatRebalances)
            Configurables.HandleWeaponStats();
        ApplyEasyConfigurables();
    }

    public override void OnDeinitializeMelon()
    {
        Patches.GetPriceNativeHook.Unhook();
    }

    public void ApplyEasyConfigurables()
    {

        ShotgunSystem.maxDot = Configurables.Shotgun.MaxDot;

        CaltropSystem_PrePhysics.caltropRadius = Configurables.Caltrops.caltropRadius;
        CaltropSystem_PrePhysics.maxHuntDist = Configurables.Caltrops.maxHuntDistance;
        CaltropSystem_PostPhysics.attachDamage = Configurables.Caltrops.AttachDamage;

        AntiYeetWorkaroundSystemPostPhysics.angVel_threshold = Configurables.AntiYeet.AngularVelThreshold;
        AntiYeetWorkaroundSystemPostPhysics.vel_threshold = Configurables.AntiYeet.VelThreshold;

        TrafficSignSystem_PrePhysics.range = Configurables.TrafficSign.Range;
        TrafficSignSystem_PrePhysics.PoleLength = Configurables.TrafficSign.PoleLength;

        ChainSystem.length = Configurables.Chain.Length;
        ChainSystem.range = Configurables.Chain.Range;
        ChainSystem.maxConnectLength = Configurables.Chain.MaxConnectLength;

        ChainsawSystem.sawLength = Configurables.ChainSaw.Range;
    }



}
