using System;
using System.Collections.Generic;
using System.Linq;

// Curiosities found during one run. A find stays pending until the level is completed;
// only then does it become permanent (CampaignProgress). A checkpoint retry keeps finds made
// before the active checkpoint was reached; a full restart discards every pending find.
public sealed class CuriosityRun
{
    readonly HashSet<string> permanent;
    // Pending curiosity -> active checkpoint when it was found.
    readonly Dictionary<string, int> pending = new Dictionary<string, int>(StringComparer.Ordinal);

    public CuriosityRun(IEnumerable<string> permanentlyCollected)
    {
        permanent = new HashSet<string>(permanentlyCollected ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
    }

    public string[] Pending => pending.Keys.OrderBy(id => id, StringComparer.Ordinal).ToArray();

    public bool IsPermanent(string id) => permanent.Contains(id);

    // A collected curiosity (permanent or pending) is not offered again in this run.
    public bool IsCollected(string id) => permanent.Contains(id) || pending.ContainsKey(id);

    public bool TryCollect(string id, int activeCheckpoint)
    {
        if (!CampaignProgress.IsValidCuriosityId(id)) throw new ArgumentException("Invalid curiosity id: " + id);
        if (activeCheckpoint < 0) throw new ArgumentOutOfRangeException(nameof(activeCheckpoint));
        if (IsCollected(id)) return false;
        pending[id] = activeCheckpoint;
        return true;
    }

    // Respawning at the active checkpoint replays everything after it, so finds made since
    // that checkpoint are offered again instead of being kept.
    public void Retry(int activeCheckpoint)
    {
        foreach (var id in pending.Where(find => find.Value >= activeCheckpoint).Select(find => find.Key).ToList())
            pending.Remove(id);
    }

    public void Restart() => pending.Clear();

    // Call after CampaignProgress saved the completion; the finds are permanent from then on.
    public void Commit()
    {
        permanent.UnionWith(pending.Keys);
        pending.Clear();
    }
}
