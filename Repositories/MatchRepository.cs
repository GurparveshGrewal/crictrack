using CricTrack.Core;
using CricTrack.Data;
using CricTrack.Exceptions;
using CricTrack.Models;

namespace CricTrack.Repositories;

public class MatchRepository(CricTrackDbContext dbContext) : IMatchRepository
{
    public async Task<Match?> GetMatchByIdAsync(Guid id)
    {
        if (id == Guid.Empty) throw new InvalidMatchException("Invalid match id");

        var match = await dbContext.Matches.FindAsync(id);

        return match;
    }

    public async Task MatchStart(Match match)
    {
        match.Start();
    }

    public async Task ConductToss(Match match, int winningTeamId,
        TossDecision decision)
    {
        match.ConductToss(winningTeamId, decision);
    }

    public async Task SaveChangesAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}