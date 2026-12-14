using Microsoft.EntityFrameworkCore;
using NZWalks.Models.Domain;

namespace NZWalks.Data;

public class NZWalksDbContext : DbContext
{
    public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions)
    {
        
    }

    public DbSet<Difficulty> Difficulties { get; set; }
    
    public DbSet<Region> Regions { get; set; }

    public DbSet<Walk> Walks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var difficulties = new List<Difficulty>()
        {
            new Difficulty()
            {
                Id = Guid.Parse("11eac7d6-d263-4aa5-8940-0fef9c42914d"),
                Name = "Easy",
            },
            new Difficulty()
            {
                Id = Guid.Parse("50b25498-fc8a-459d-816a-de45b1972945"),
                Name = "Medium"
            },
            new Difficulty()
            {
                Id = Guid.Parse("62c85563-373c-4caf-b278-b53c3ada2218"),
                Name = "Hard"
            }
        };

        modelBuilder.Entity<Difficulty>().HasData(difficulties);

        var regions = new List<Region>()
        {
            new Region()
            {
                Id = Guid.Parse("a245cb84-c9da-4d97-bfac-6d23aa05f708"),
                Name = "Auckland Region",
                Code = "ACK",
                RegionImageUrl =  "image-pexels.com/51972983891"
            },
            new Region()
            {
                Id = Guid.Parse("b9a413ee-1433-42fc-9cf2-832e7134ba67"),
                Name = "Morrow Region",
                Code = "MRW",
                RegionImageUrl =  null
            },
            new Region()
            {
                Id = Guid.Parse("46089352-408d-49d3-93b0-a1d70c893555"),
                Name = "Villa Region",
                Code = "VLL",
                RegionImageUrl =  "image-pexels.com/1231134512"
            },
            new Region()
            {
                Id = Guid.Parse("5da11a8e-6a39-40e3-ace1-69fd4a5b28b4"),
                Name = "Loyalt Region",
                Code = "LYT",
                RegionImageUrl =  "image-pexels.com/53445354g"
            },
            new Region()
            {
                Id = Guid.Parse("cf1dc48e-4bc8-44ae-9699-5cd88dbc48d2"),
                Name = "Persian Region",
                Code = "PRS",
                RegionImageUrl =  "image-pexels.com/128y3h1y345"
            },
            new Region()
            {
                Id = Guid.Parse("81b12d4c-6e51-48d7-9119-974ca9f526ab"),
                Name = "Kato Region",
                Code = "KTO",
                RegionImageUrl =  null
            }
        };
        
        modelBuilder.Entity<Region>().HasData(regions);
        
    }
}