using CricTrack.Core;
using CricTrack.Models;

namespace CricTrack.Repositories;

public interface IMatchRepository
{
    Task<Match?> GetMatchByIdAsync(Guid id);

    Task MatchStart(Match match);

    Task ConductToss(Match match, int winningTeamId,
        TossDecision decision);

    Task SaveChangesAsync();
}