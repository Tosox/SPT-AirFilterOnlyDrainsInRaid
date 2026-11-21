using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Match;
using SPTarkov.Server.Core.Utils;
using Tosox.AirFilterOnlyDrainsInRaid.Server.Services;

namespace Tosox.AirFilterOnlyDrainsInRaid.Server.Routers
{
    [Injectable]
    public class RaidRouter(JsonUtil jsonUtil, RaidStateService raidState) : StaticRouter(jsonUtil,
    [
        new RouteAction<StartLocalRaidRequestData>("/client/match/local/start", (_, info, sessionId, output, _) =>
        {
            raidState.OnRaidStart(sessionId, info.PlayerSide);
            return new ValueTask<string>(output!);
        }),
        new RouteAction<EndLocalRaidRequestData>("/client/match/local/end", (_, _, sessionId, output, _) =>
        {
            raidState.OnRaidEnd(sessionId);
            return new ValueTask<string>(output!);
        }),
        new RouteAction<EmptyRequestData>("/client/game/start", (_, _, sessionId, output, _) =>
        {
            raidState.OnGameStart(sessionId);
            return new ValueTask<string>(output!);
        })
    ]);
}
