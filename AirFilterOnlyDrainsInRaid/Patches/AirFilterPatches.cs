using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Tosox.AirFilterOnlyDrainsInRaid.Patches
{
    internal class AirFilterUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AirFilteringUnitBehaviour), nameof(AirFilteringUnitBehaviour.Update));
        }

        [PatchPrefix]
        public static bool Prefix()
        {
            return false;
        }
    }

    internal class AirFilterStartPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AirFilteringUnitBehaviour), nameof(AirFilteringUnitBehaviour.Start));
        }

        [PatchPrefix]
        public static bool Prefix()
        {
            return false;
        }
    }
}
