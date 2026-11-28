using CricTrack.Models;
using Microsoft.EntityFrameworkCore;

namespace CricTrack.Data;

/* CricTrackDbContext is EF core's working session with DB, responsible for
 - Tracking entity changes
 - Querying and saving entities
 - Configuring how c# entities map to DB tables
 - Coordinating SaveChangesAsync()
 */
public class CricTrackDbContext(DbContextOptions<CricTrackDbContext> options)
    : DbContext(options) // options here is the metadata or configuration suppliled - which database provider and connection settings to use 
// base(options) passes those settings to parent DbContext constructor
{
    public DbSet<Match>
        Matches { get; set; } // represents the collection of Match entities that EF Core can query and save

    public DbSet<Inning>
        Innings
    {
        get;
        set;
    } // represents the collection of inning entities that EF Core can query and save The get; set; here controls access to the DbSet property itself. It doesn't mean that get reads database records and set inserts them.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Match>()
            .HasMany(m => m.Innings).WithOne()
            .HasForeignKey(i => i.MatchId)
            .OnDelete(DeleteBehavior
                .Restrict); // WithOne means each inning belongs to one match, match has many Innings, 

        modelBuilder.Entity<Match>()
            .Navigation(m => m.Innings).HasField("_innings").UsePropertyAccessMode(PropertyAccessMode.Field);
        // Configure backing field
        // Configure property access mode

        modelBuilder.Entity<Inning>()
            .HasIndex(i => new { i.MatchId, i.Sequence }) // why are we doing this - making unique composite 
            .IsUnique();

        /* Your domain validation protects against invalid operations within a loaded Match object. The unique index also protects the database when multiple operations race to insert the same innings sequence.*/
    }
}

/*
 *In our CricTrack relationship:
   - Match is the Principal Entity.
   - Inning is the Dependent Entity.
   Why? Because Inning contains the foreign key (MatchId) that references the primary key of Match.
 *
 *
 */