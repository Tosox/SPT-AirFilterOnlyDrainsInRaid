using HarmonyLib;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Eft.Common;
using System.Reflection;
using Tosox.AirFilterOnlyDrainsInRaid.Server.Services;

namespace Tosox.AirFilterOnlyDrainsInRaid.Server.Patches
{
    [Injectable]
    public class UpdateAirFiltersPatch : AbstractPatch
    {
        private static RaidStateService _raidState = null!;

        public UpdateAirFiltersPatch(RaidStateService raidState)
        {
            _raidState = raidState;
        }

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(HideoutHelper), "UpdateAirFilters");
        }

        [PatchPrefix]
        public static bool PatchPrefix(PmcData pmcData)
        {
            var sessionId = pmcData.SessionId ?? pmcData.Id;
            return sessionId == null || _raidState.IsInRaid(sessionId.Value);
        }
    }
}
