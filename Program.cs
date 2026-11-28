using CricTrack.Contracts;
using CricTrack.Data;
using CricTrack.Endpoints;
using CricTrack.Exceptions;
using CricTrack.Models;
using CricTrack.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// exception handling register
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// registering DB context
builder.Services.AddDbContext<CricTrackDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// registering repository
builder.Services.AddScoped<IMatchRepository, MatchRepository>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapPost("/api/matches", async (CreateMatchRequest request, CricTrackDbContext dbContext) =>
{
    var match = new Match(request.TeamAId, request.TeamBId);

    dbContext.Matches.Add(match);

    await dbContext.SaveChangesAsync();

    // return Results.Ok(match);
    return Results.Created($"/api/matches/{match.Id}", match);
    // }
    // catch (InvalidMatchException ex)
    // {
    //     return Results.BadRequest(new { message = ex.Message });
    // }
});

app.MapGet("/api/matches/{id:guid}", MatchEndpoints.GetMatchById);

app.MapPost("/api/matches/{id:guid}/start", MatchEndpoints.MatchStart);

// here id is mty route parameter - which identifies the resource - which match should we conduct the toss for 
app.MapPost("/api/matches/{id:guid}/conductToss", MatchEndpoints.ConductToss);

app.Run();