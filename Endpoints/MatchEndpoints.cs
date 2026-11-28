using CricTrack.DTO;
using CricTrack.Models;
using CricTrack.Repositories;

namespace CricTrack.Endpoints;

public static class MatchEndpoints
{
    public static async Task<IResult> GetMatchById(Guid id, IMatchRepository repository)
    {
        var match = await repository.GetMatchByIdAsync(id);

        return match == null ? Results.NotFound() : Results.Ok(match);
    }

    public static async Task<IResult> MatchStart(Guid id, IMatchRepository repository)
    {
        // fetching the match
        var match = await repository.GetMatchByIdAsync(id);
        if (match == null) return Results.NotFound();

        // starting the match
        await repository.MatchStart(match);
        await repository.SaveChangesAsync();

        return Results.Ok(match);
    }

    public static async Task<IResult> ConductToss(Guid id, ConductTossRequest conductTossRequest,
        IMatchRepository repository)
    {
        // fetching the match
        var match = await repository.GetMatchByIdAsync(id);
        if (match == null) return Results.NotFound();

        // starting the match
        await repository.ConductToss(match, conductTossRequest.WinningTeamId, conductTossRequest.Decision);
        await repository.SaveChangesAsync();

        return Results.Ok(match);
    }
}