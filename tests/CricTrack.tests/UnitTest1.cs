namespace CricTrack.Tests;
using Xunit;
using CricTrack.Models;
using CricTrack.Core;
using CricTrack.Exceptions;

public class MatchTests
{
 	[Fact]
    public void ShouldRejectIfSameTeam()
    {
		// Arrange 
		int team1 = 10;
		int team2 = 10;

		// Act + Assert
		Assert.Throws<InvalidMatchException>(()=> new Match(team1,team2)); // deffered execution
    }

	[Fact]
	public void CreatingMatchWithDiffTeam(){
		// arrange
		int teamA = 10; 
		int teamB = 20;

		// act
		// bool isValid = teamA != teamB; - we are testing comparison operatpr in this 
		Match match = new Match(teamA, teamB); 
		
		// assert
		Assert.Equal(teamA, match.TeamAId);
		Assert.Equal(teamB, match.TeamBId);
	}

	[Fact]
	public void TwoMatchWithDiffMatchId(){
		// arrange
		int teamA = 10; 
		int teamB = 20;

		// act
		// bool isValid = teamA != teamB; - we are testing comparison operatpr in this 
		Match match1 = new Match(teamA, teamB); 
		Match match2 = new Match(teamA, teamB); 
		
		// assert
		Assert.NotEqual(match1.Id, match2.Id);
	}

	[Fact]
	public void IdPreserveCheck(){
		// arrange
		int teamA = 10; 
		int teamB = 20;
		Guid id = Guid.Parse("11223344-5566-7788-99AA-BBCCDDEEFF00");

		// act
		// bool isValid = teamA != teamB; - we are testing comparison operatpr in this 
		Match match1 = new Match(teamA, teamB, id); 
		
		// assert
		Assert.Equal(match1.Id, id);
	}

	[Fact]
	public void IdNoPreserveCheck(){
		// arrange
		
		int teamA = 10; 
		int teamB = 20;
		Guid id = Guid.Parse("11223344-5566-7788-99AA-BBCCDDEEFF00");

		// act
		// bool isValid = teamA != teamB; - we are testing comparison operatpr in this 
		Match match1 = new Match(teamA, teamB); 
		
		// assert
		Assert.NotEqual(id,match1.Id);
	}

	[Fact]
	public void CreatingMatchWithEmptyGuid_ShouldThrowInvalidMatchException()
	{
		// Arrange
		int teamA = 10; 
		int teamB = 20;

		// Act + Assert
		Assert.Throws<InvalidMatchException>(()=> new Match(teamA, teamB,Guid.Empty));
	}
	
	[Fact]
	public void Start_WhenMatchIsUpcoming_ChangesStatusToLive(){
		// arrange
		int teamAId = 100;
		int teamBId = 200;
		var match = new Match(teamAId, teamBId);
		
		// act
		match.Start();
		
		// assert
		Assert.Equal(MatchStatus.Live, match.Status);
	}

	[Fact]
	public void Start_WhenMatchIsAlreadyLive_ShouldThrowInvalidMatchException(){
		// arrange
		int teamAId = 100;
		int teamBId = 200;
		var match = new Match(teamAId, teamBId);
		
		// act
		match.Start();

		// assert
		Assert.Throws<InvalidMatchException>(() => match.Start());
	}
}
