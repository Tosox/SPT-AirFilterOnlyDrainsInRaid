using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Services.Profile;
using System.Collections.Concurrent;

namespace Tosox.AirFilterOnlyDrainsInRaid.Server.Services
{
    [Injectable(InjectionType.Singleton)]
    public class RaidStateService(
        HideoutHelper hideoutHelper,
        ProfileHelper profileHelper,
        ProfileActivityService profileActivity
    )
    {
        // Keyed by session id, so FIKA players are tracked separately
        // Used as a concurrent set, the value is unused
        private readonly ConcurrentDictionary<MongoId, byte> _inRaid = new();

        public void OnRaidStart(MongoId sessionId, string? playerSide)
        {
            if (!string.Equals(playerSide, "pmc", StringComparison.OrdinalIgnoreCase))
                return;

            FlushHideout(sessionId);
            _inRaid[sessionId] = 0;
        }

        public void OnRaidEnd(MongoId sessionId)
        {
            if (!_inRaid.ContainsKey(sessionId))
                return;

            FlushHideout(sessionId);
            _inRaid.TryRemove(sessionId, out _);
        }

        // Clears a raid the client never ended (crash, ALT+F4)
        public void OnGameStart(MongoId sessionId)
        {
            _inRaid.TryRemove(sessionId, out _);
        }

        public bool IsInRaid(MongoId sessionId)
        {
            if (!_inRaid.ContainsKey(sessionId))
                return false;

            // The client sends a keepalive at least every 140s, so 5 minutes of silence means it's gone
            if (profileActivity.ActiveWithinLastMinutes(sessionId, 5))
                return true;

            _inRaid.TryRemove(sessionId, out _);
            return false;
        }

        private void FlushHideout(MongoId sessionId)
        {
            // UpdatePlayerHideout throws on profiles without a hideout
            if (profileHelper.GetPmcProfile(sessionId)?.Hideout != null)
                hideoutHelper.UpdatePlayerHideout(sessionId);
        }
    }
}
