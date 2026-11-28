using CricTrack.Core;

namespace CricTrack.Models;

public class Inning
{
    public Guid Id { get; private set; } // we use private set to make the code compatible for EF Core
    public Guid MatchId { get; private set; }
    public InningStatus Status { get; private set; }
    public int Sequence { get; private set; }
    public int BattingTeam { get; private set; }

    public Inning(
        Guid matchId, int sequence, int battingTeam)
    {
        if (matchId == Guid.Empty)
        {
            // create customised exception
            throw new ArgumentException($"{nameof(matchId)} cannot be empty", nameof(matchId));
        }

        if (sequence is <= 0 or > 2)
        {
            // create customised exception
            throw new ArgumentException($"{nameof(sequence)} must be between 0 and 2", nameof(sequence));
        }

        if (battingTeam <= 0)
        {
            // create customised exception
            throw new ArgumentException($"{nameof(battingTeam)} Invalid Batting team Id", nameof(battingTeam));
        }

        Id = Guid.NewGuid();
        MatchId = matchId;
        Status = InningStatus.NotStarted;
        Sequence = sequence;
        BattingTeam = battingTeam;
    }
}