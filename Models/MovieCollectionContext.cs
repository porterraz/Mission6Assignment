using Microsoft.EntityFrameworkCore;

namespace Mission06_Rasmussen.Models
{
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options) : base(options) { }
        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Movie>().HasData(
                new Movie { MovieId = 1, Category = "Sci-Fi", Title = "Inception", Year = 2010, Director = "Christopher Nolan", Rating = "PG-13" },
                new Movie { MovieId = 2, Category = "Drama", Title = "The Prestige", Year = 2006, Director = "Christopher Nolan", Rating = "PG-13" },
                new Movie { MovieId = 3, Category = "Action", Title = "The Dark Knight", Year = 2008, Director = "Christopher Nolan", Rating = "PG-13" }
            );
        }
    }
}