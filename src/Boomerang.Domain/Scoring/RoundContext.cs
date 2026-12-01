using Boomerang.Domain.Models;

namespace Boomerang.Domain.Scoring;

/// <summary>Everything a scoring rule may look at. Rules must not modify anything.</summary>
public sealed class RoundContext
{
    private readonly ScoreSheet _sheet;

    public RoundContext(IReadOnlyList<Card> draft, ScoreSheet sheet)
    {
        if (draft.Count < 2)
            throw new ArgumentException("A round needs at least a Throw card and a Catch card.", nameof(draft));
        Draft = draft.ToList().AsReadOnly();
        _sheet = sheet;
    }

    /// <summary>Points the player scored in a category in earlier rounds.</summary>
    public int PointsEarlier(string category) => _sheet.CategoryTotal(category);

    /// <summary>Zero-based
    public int RoundIndex => _sheet.Rounds.Count;

    /// <summary>Whether the site was visited in an earlier round or is on one of this round's cards.</summary>
    public bool HasVisitedIncludingRound(string site) => HasVisited(site) || Draft.Any(c => c.Site == site);

    /// <summary>The player's cards in
    public IReadOnlyList<Card> Draft { get; }
    public Card Throw => Draft[0];
    public Card Catch => Draft[^1];

    public IEnumerable<Symbol> SymbolsOf(string category) => Draft.SelectMany(c => c.SymbolsOf(category));

    /// <summary>Whether the site was visited in an earlier round.</summary>
    public bool HasVisited(string site) => _sheet.HasVisited(site);

    /// <summary>Whether the one-off scoring item was already claimed in an earlier round.</summary>
    public bool IsClaimed(string key) => _sheet.IsClaimed(key);
}
