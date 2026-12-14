using System.Runtime.InteropServices;
using Il2CppInterop.Common;
using Il2CppInterop.Runtime.Runtime;
using MelonLoader.NativeUtils;
using Il2CppQuantum;
using Il2CppQuantum_Game;
using Il2CppPhoton.Deterministic;

namespace DascoDynamics.Patches;

public static unsafe class GetPriceNativeHook
{
    public delegate int dGetPrice(IntPtr framePtr, IntPtr shopItemPtr, int tags, long bargainChanceRaw, IntPtr methodInfo);
    private static readonly dGetPrice _detourDelegate = Detour;
    private static NativeHook<dGetPrice>? _hook;

    public static void Init()
    {
        var fieldInfo = Il2CppInteropUtils.GetIl2CppMethodInfoPointerFieldForGeneratedMethod(typeof(ShopSystem).GetMethod("GetPrice"));
        IntPtr methodInfoPtr = (IntPtr)fieldInfo.GetValue(null)!;
        IntPtr nativeFunctionPtr = UnityVersionHandler.Wrap((Il2CppMethodInfo*)methodInfoPtr).MethodPointer;

        _hook = new NativeHook<dGetPrice>(nativeFunctionPtr, Marshal.GetFunctionPointerForDelegate(_detourDelegate));
        _hook.Attach();
    }


    public static void Unhook()
    {
        _hook?.Detach();
    }

    private static int Detour(IntPtr framePtr, IntPtr shopItemPtr, int tagsRaw, long bargainChanceRaw, IntPtr methodInfo)
    {
        int defaultCost = _hook!.Trampoline(framePtr, shopItemPtr, tagsRaw, bargainChanceRaw, methodInfo);

        Frame f = new Frame(framePtr);

        RNGSession* rngSession = f.RNG;
        ref ShopItem shopItem = ref *(ShopItem*)shopItemPtr;
        ShopTags tags = (ShopTags)tagsRaw;
        FP bargainChance = new FP { RawValue = bargainChanceRaw };

        return Configurables.HandleWeaponPricing(f, defaultCost, rngSession, shopItem, tags, bargainChance);
    }
}
