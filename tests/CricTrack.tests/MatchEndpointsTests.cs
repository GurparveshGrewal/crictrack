using CricTrack.Endpoints;
using CricTrack.Models;
using CricTrack.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CricTrack.tests.CricTrack.tests;

public class FakeMatchRepository(Match? match) : IMatchRepository
{
	private readonly Match? _currentMatch = match; 

    public Task<Match?> GetMatchByIdAsync(Guid id)
    {
		if(_currentMatch == null) return Task.FromResult<Match?>(null);
        return Task.FromResult<Match?>(_currentMatch?.Id == id?_currentMatch : null );
    }
}

public class MatchEndpointsTests
{
    [Fact]
    public async Task GetMatchByMatchId_WhenMatchDoesNotExist_ReturnsNotFound()
    {
        // arrange
        var repository = new FakeMatchRepository(null);
        var matchId = Guid.NewGuid();

        // act
        var result = await MatchEndpoints.GetMatchById(matchId, repository);

        // assert
        Assert.IsType<NotFound>(result);
    }

	[Fact]
	public async Task GetMatchById_WhenMatchExists_ReturnsOk()
	{
    	// Arrange
    	Guid id = Guid.NewGuid();
    	Match expectedMatch = new Match(10, 20, id);
    	var repository = new FakeMatchRepository(expectedMatch);

    	// Act
		var result = await MatchEndpoints.GetMatchById(id, repository);

	   // Assert
		var okResult = Assert.IsType<Ok<Match>>(result);
		Assert.Equal(expectedMatch.Id, okResult.Value?.Id);
	}
}