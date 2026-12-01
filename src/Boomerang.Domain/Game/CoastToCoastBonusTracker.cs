namespace Boomerang.Domain.Game;

/// <summary>
/// Keeps track of the Coast to Coast bonuses awarded so far: first completion(s) score 7, second 3, later 1.
/// Players completing in the same round share the same points. Use one instance per game.
/// </summary>
public sealed class CoastToCoastBonusTracker
{
    private static readonly int[] TierPoints = { 7, 3, 1 };

    private readonly HashSet<string> _east;
    private readonly HashSet<string> _west;
    private readonly Dictionary<string, List<string>> _graph = new();
    private readonly Dictionary<int, int> _pointsPerRound = new();
    private int _awardedCount;

    public CoastToCoastBonusTracker(
        IEnumerable<string> eastCoastSites,
        IEnumerable<string> westCoastSites,
        IEnumerable<(string From, string To)> connections)
    {
        _east = new HashSet<string>(eastCoastSites);
        _west = new HashSet<string>(westCoastSites);
        foreach ((string from, string to) in connections)
        {
            AddEdge(from, to);
            AddEdge(to, from);
        }
    }

    /// <summary>Whether the visited sites connect an east coast site to a west coast site.</summary>
    public bool IsConnected(Func<string, bool> isVisited)
    {
        var seen = new HashSet<string>();
        var queue = new Queue<string>();
        foreach (string site in _east.Where(isVisited))
        {
            seen.Add(site);
            queue.Enqueue(site);
        }

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();
            if (_west.Contains(current)) return true;
            if (!_graph.TryGetValue(current, out List<string>? neighbours)) continue;
            foreach (string next in neighbours)
                if (isVisited(next) && seen.Add(next))
                    queue.Enqueue(next);
        }
        return false;
    }

    /// <summary>Registers a player completing a connection in the round and returns the points they earn.</summary>
    public int Award(int round)
    {
        if (!_pointsPerRound.TryGetValue(round, out int points))
        {
            points = TierPoints[Math.Min(_awardedCount, TierPoints.Length - 1)];
            _pointsPerRound[round] = points;
        }
        _awardedCount++;
        return points;
    }

    private void AddEdge(string from, string to)
    {
        if (!_graph.TryGetValue(from, out List<string>? list))
            _graph[from] = list = new List<string>();
        list.Add(to);
    }
}
