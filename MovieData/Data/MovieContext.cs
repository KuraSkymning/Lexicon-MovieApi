using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieApi.Models;
using MovieCore.Models;

namespace MovieApi.Data
{
    public class MovieContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public DbSet<Movie> Movie { get; set; } = default!;
        public DbSet<Actor> Actor { get; set; } = default!;
        public DbSet<Director> Director { get; set; } = default!;
        public DbSet<Country> Country { get; set; } = default!;
        public DbSet<Genre> Genre { get; set; } = default!;
        public DbSet<Review> Review { get; set; } = default!;
        public DbSet<MovieActor> MovieActor { get; set; } = default!;

        public MovieContext(DbContextOptions<MovieContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSeeding(Seed.DbSeeder.Initialize);
        }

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

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Director)
                .WithMany(c => c.Movies)
                .HasForeignKey(m => m.DirectorId)
                .IsRequired(false);

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Country)
                .WithMany(c => c.Movies)
                .HasForeignKey(m => m.CountryId)
                .IsRequired(false);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Movie)
                .WithMany(m => m.Reviews)
                .HasForeignKey(r => r.MovieId)
                .IsRequired();

            modelBuilder.Entity<MovieActor>()
                .HasKey(ma => new { ma.MovieId, ma.ActorId });

            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Actors)
                .WithMany(a => a.Movies)
                .UsingEntity<MovieActor>();

            List<string> genres = [
                "action",
                "adventure",
                "animation",
                "biography",
                "comedy",
                "crime",
                "documentary",
                "drama",
                "family",
                "fantasy",
                "film-noir",
                "history",
                "horror",
                "music",
                "musical",
                "mystery",
                "romance",
                "sci-fi",
                "sport",
                "thriller",
                "war",
                "western",
            ];

            int id = 1;
            modelBuilder.Entity<Genre>().HasData(genres.Select(genre =>
                new Genre { Id = id++, GenreName = genre }));
        }
    }
}