using Il2CppQuantum;

using Il2CppPhoton.Deterministic;
namespace DascoDynamics;

public static partial class Configurables
{

    public enum PriceCategory : int
    {
        Mixed = 0,
        MeleeOnly = 1,
        RangedOnly = 2,
    }

    public static PriceCategory lastPriceCat;
    public const int MARK_UNPURCHASABLE = short.MaxValue;

    public static unsafe int HandleWeaponPricing(Frame f, int initalPrice, RNGSession* rngSession, ShopItem shopItem, ShopTags tags, FP barginChanceFP)
    {
        RaceGameState gameState;
        if (!f.TryGetSingleton<RaceGameState>(out gameState))
            return initalPrice;


        int circuitSeed = f.RuntimeConfig.circuit.uID.A;


        RaceGameStateMode currentMode = gameState.mode;
        ArenaType currentArenaType = gameState.currArenaType;

        int priceProfileRandomSeed = circuitSeed;
        priceProfileRandomSeed *= (gameState.currArenaIndex + 1) ^ gameState.lastArenaIndex + 1;
        priceProfileRandomSeed = Math.Abs(priceProfileRandomSeed);

        PriceCategory priceCategory = (PriceCategory)(priceProfileRandomSeed % 3);
        lastPriceCat = priceCategory;


        if (currentMode is RaceGameStateMode.Arena)// only during arenas
            if (shopItem.puTp is PickupType.Equipment) // change only Equipment
            {
                int desiredPrice = initalPrice;


                bool isItemMelee = EquipmentExtensions.IsMeleeWeapon(shopItem.eqID);
                bool isItemGun = EquipmentExtensions.IsGunWeapon(shopItem.eqID);

                if (priceCategory is PriceCategory.Mixed)
                    return desiredPrice;
                if (isItemGun && priceCategory is PriceCategory.MeleeOnly)
                    return MARK_UNPURCHASABLE;
                if (isItemMelee && priceCategory is PriceCategory.RangedOnly)
                    return MARK_UNPURCHASABLE;


            }



        return initalPrice; // return the original price if nothing wanted to change the price
    }



}
