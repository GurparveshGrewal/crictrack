using CricTrack.Core;

namespace CricTrack.DTO;

public record ConductTossRequest(
    int WinningTeamId,
    TossDecision Decision);