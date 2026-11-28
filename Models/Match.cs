using CricTrack.Core;
using CricTrack.Exceptions;

namespace CricTrack.Models;

public class Match
{
    public Match(int teamA, int teamB, Guid? id = null)
    {
        if (teamA == teamB) throw new InvalidMatchException("Teams must be different");

        if (id == Guid.Empty) throw new InvalidMatchException("Id cannot be empty");

        Id = id ?? Guid.NewGuid();

        TeamAId = teamA;

        TeamBId = teamB;

        Status = MatchStatus.Upcoming;
    }

    private Match()
    {
    }

    public Guid Id { get; private set; }
    public int TeamAId { get; private set; }
    public int TeamBId { get; private set; }
    public MatchStatus Status { get; private set; }

    public int? TossWonBy { get; private set; }

    public TossDecision? Decision { get; private set; }


    private readonly List<Inning>
        _innings = new(); // first readonly means you cant reassign the innings after first initialization, but i can Add.

    public IReadOnlyList<Inning> Innings =>
        _innings.AsReadOnly(); // no external part can cast the object back to List<Inning>

    public void ConductToss(int winningTeamId, TossDecision decision)
    {
        if (Status != MatchStatus.Upcoming) throw new InvalidMatchException("The match has already been started");

        if (TossWonBy != null) throw new InvalidMatchException("Toss has already been conducted");

        if (winningTeamId != TeamAId && winningTeamId != TeamBId)
            throw new InvalidMatchException("Invalid Team ID");

        if (decision != TossDecision.Bat && decision != TossDecision.Bowl)
            throw new InvalidMatchException("Invalid Decision");


        TossWonBy = winningTeamId;
        Decision = decision;
    }

    public void Start()
    {
        if (Status != MatchStatus.Upcoming) throw new InvalidMatchException("The match has already been ended");

        if (TossWonBy == null || Decision == null)
            throw new InvalidMatchException("Toss is pending yet, cant start the match for now");

        if (_innings.Count != 0)
        {
            throw new InvalidMatchException("Invalid match state, inning already created");
        }

        CreateFirstInning();

        Status = MatchStatus.Live;
    }

    private void CreateFirstInning()
    {
        var batId = Decision == TossDecision.Bat ? TossWonBy == TeamAId ? TeamAId : TeamBId :
            TossWonBy == TeamAId ? TeamBId : TeamAId;

        _innings.Add(new Inning(Id, 1, batId)); // inning created 
    }
}