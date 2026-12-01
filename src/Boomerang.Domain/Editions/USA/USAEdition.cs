using Boomerang.Domain.Editions.Shared;
using Boomerang.Domain.Game;
using Boomerang.Domain.Models;
using Boomerang.Domain.Scoring;

namespace Boomerang.Domain.Editions.USA;

public sealed class USAEdition : IGameEdition
{
    /// <summary>Sites on the east coast (one end of a connection).</summary>
    public static readonly IReadOnlyList<string> EastCoastSites = new string[] { };

    /// <summary>Sites on the west coast (the other end of a connection).</summary>
    public static readonly IReadOnlyList<string> WestCoastSites = new string[] { };

    /// <summary>Undirected connections between sites (road or railway, unspecified).</summary>
    public static readonly IReadOnlyList<(string From, string To)> Connections = new (string, string)[] { };

    public string Name => "Boomerang USA";
    public IReadOnlyList<Card> Cards { get; } = new List<Card>();
    public IReadOnlyList<Region> Regions { get; } = new List<Region>();
    public IReadOnlyList<IScoringRule> ScoringRules { get; }
    public int Rounds => 4;
    public int HandSize => 7;
    public int MinPlayers => 2;
    public int MaxPlayers => 4;
    public int RegionBonus => 3;
    public string TieBreakCategory => ScoreCategories.ThrowAndCatch;

    public USAEdition()
    {
        ScoringRules = new IScoringRule[]
        {
            new CoastToCoastRule(new CoastToCoastBonusTracker(EastCoastSites, WestCoastSites, Connections))
        };
    }
}
