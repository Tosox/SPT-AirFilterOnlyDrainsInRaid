using BepInEx;
using SPT.Reflection.Patching;
using Tosox.AirFilterOnlyDrainsInRaid.Patches;

namespace Tosox.AirFilterOnlyDrainsInRaid
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        private readonly ModulePatch[] _patches =
        [
            new AirFilterUpdatePatch(),
            new AirFilterStartPatch()
        ];

        internal void Awake()
        {
            foreach (var patch in _patches)
                patch.Enable();

            Logger.LogInfo("Plugin loaded successfully");
        }

        internal void OnDestroy()
        {
            foreach (var patch in _patches)
                patch.Disable();
        }
    }
}
