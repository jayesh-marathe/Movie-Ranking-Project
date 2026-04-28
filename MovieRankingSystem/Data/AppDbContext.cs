using Microsoft.EntityFrameworkCore;
using MovieRankingSystem.Models;
namespace MovieRankingSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Title = "Fast Action", Genre = "Action", AvgRating = 4.5, RatingCount = 150 },
                new Movie { Id = 2, Title = "Love Story", Genre = "Romantic", AvgRating = 4.0, RatingCount = 120 },
                new Movie { Id = 3, Title = "Action Hero", Genre = "Action", AvgRating = 3.5, RatingCount = 80 },
                new Movie { Id = 4, Title = "Drama Life", Genre = "Drama", AvgRating = 3.0, RatingCount = 60 },
                new Movie { Id = 5, Title = "Romantic Night", Genre = "Romantic", AvgRating = 2.5, RatingCount = 40 },
                new Movie { Id = 6, Title = "Super Action", Genre = "Action", AvgRating = 4.8, RatingCount = 200 },
                new Movie { Id = 7, Title = "City Action", Genre = "Action", AvgRating = 3.2, RatingCount = 50 },
                new Movie { Id = 8, Title = "Late Night Drama", Genre = "Drama", AvgRating = 4.1, RatingCount = 90 },
                new Movie { Id = 9, Title = "Action Pulse", Genre = "Action", AvgRating = 3.8, RatingCount = 110 },
                new Movie { Id = 10, Title = "Romantic Rain", Genre = "Romantic", AvgRating = 4.2, RatingCount = 130 }
            );
            modelBuilder.Entity<Rating>().HasData(
                new Rating { Id = 1, MovieId = 1, UserId = 1, Value = 5 },
                new Rating { Id = 2, MovieId = 1, UserId = 2, Value = 5 },
                new Rating { Id = 3, MovieId = 1, UserId = 3, Value = 4 },
                new Rating { Id = 4, MovieId = 2, UserId = 1, Value = 4 },
                new Rating { Id = 5, MovieId = 2, UserId = 2, Value = 4 },
                new Rating { Id = 6, MovieId = 3, UserId = 1, Value = 3 },
                new Rating { Id = 7, MovieId = 3, UserId = 3, Value = 4 },
                new Rating { Id = 8, MovieId = 4, UserId = 1, Value = 3 },
                new Rating { Id = 9, MovieId = 5, UserId = 2, Value = 2 },
                new Rating { Id = 10, MovieId = 6, UserId = 1, Value = 5 },
                new Rating { Id = 11, MovieId = 6, UserId = 2, Value = 5 },
                new Rating { Id = 12, MovieId = 7, UserId = 1, Value = 3 },
                new Rating { Id = 13, MovieId = 8, UserId = 3, Value = 4 },
                new Rating { Id = 14, MovieId = 9, UserId = 1, Value = 4 },
                new Rating { Id = 15, MovieId = 10, UserId = 2, Value = 4 }
            );
        }
    }
}


