using Microsoft.EntityFrameworkCore;
using MovieApi.Models;

namespace MovieApi.Data
{
    public class MovieContext(DbContextOptions<MovieContext> options) : DbContext(options)
    {
        public DbSet<MovieApi.Models.Review> Review { get; set; } = default!;
        public DbSet<MovieApi.Models.Actor> Actor { get; set; } = default!;
        public DbSet<Movie> Movie { get; set; } = default!;
        public DbSet<Genre> Genre { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Genres)
                .WithMany(g => g.Movies)
                .UsingEntity("MovieGenre");

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Details)
                .WithOne(d => d.Movie)
                .HasForeignKey<MovieDetails>(d => d.MovieId)
                .IsRequired();

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Movie)
                .WithMany(m => m.Reviews)
                .HasForeignKey(r => r.MovieId)
                .IsRequired();

            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Actors)
                .WithMany(a => a.Movies)
                .UsingEntity("MovieActor");
        }
    }
}