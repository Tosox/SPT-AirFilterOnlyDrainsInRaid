using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;

namespace Tosox.AirFilterOnlyDrainsInRaid.Server
{
    [Injectable(TypePriority = OnLoadOrder.Preload + 1)]
    public class AirFilterOnlyDrainsInRaid(
        ISptLogger<AirFilterOnlyDrainsInRaid> logger,
        IEnumerable<IRuntimePatch> patches
    ) : IOnLoad
    {
        public Task OnLoadAsync(CancellationToken cancellationToken)
        {
            foreach (var patch in patches)
                patch.Enable();

            logger.Info($"[{ModInfo.Name}] Air filters now only drain during PMC raids");
            return Task.CompletedTask;
        }
    }

    public record ModMetadata : IModMetadata
    {
        public string ModGuid { get; init; } = ModInfo.ModGuid;
        public string Name { get; init; } = ModInfo.Name;
        public string Author { get; init; } = ModInfo.Author;
        public List<string>? Contributors { get; init; } = ["Utjan"];
        public SemanticVersioning.Version Version { get; init; } = new(ModInfo.Version);
        public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.0");
        public bool HasPrepatcher { get; init; }
        public List<string>? Incompatibilities { get; init; }
        public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
        public string? Url { get; init; } = ModInfo.Url;
        public string License { get; init; } = "MIT";
    }
}
