using Boomerang.Domain.Editions.Shared;
using Boomerang.Domain.Game;
using Boomerang.Domain.Scoring;

namespace Boomerang.Domain.Editions.USA;

public sealed class CoastToCoastRule : IScoringRule
{
    private readonly CoastToCoastBonusTracker _tracker;

    public CoastToCoastRule(CoastToCoastBonusTracker tracker) => _tracker = tracker;

    public string Category => ScoreCategories.CoastToCoast;

    public RuleOutcome Evaluate(RoundContext context)
    {
        if (context.PointsEarlier(Category) > 0)
            return RuleOutcome.Fixed(0);

        return _tracker.IsConnected(context.HasVisitedIncludingRound)
            ? RuleOutcome.Fixed(_tracker.Award(context.RoundIndex))
            : RuleOutcome.Fixed(0);
    }
}
