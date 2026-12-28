using BepInEx;
using BepInEx.Unity.IL2CPP;
using Tosox.AirFilterOnlyDrainsInRaid.Patches;

namespace Tosox.AirFilterOnlyDrainsInRaid
{
    [BepInPlugin(ModInfo.ModGuid, ModInfo.Name, ModInfo.Version)]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            new AirFilterUpdatePatch().Enable();
            new AirFilterStartPatch().Enable();

            Log.LogInfo("Plugin loaded successfully");
        }
    }
}
