using Microsoft.EntityFrameworkCore;
using MovieApi.Models;
using System.Text.Json;

namespace MovieApi.Data.Seed
{
    public static class DbSeeder
    {
        public static void Initialize(DbContext context, bool _)
        {
            if (context is not MovieContext movieContext)
            {
                throw new ArgumentException("Fel typ av DbContext");
            }

            if (movieContext.Movie.Any())
            {
                return;
            }

            string jsonString = File.ReadAllText(@".\Data\Seed\SeedData.json");
            SeedDataDto seedData = JsonSerializer.Deserialize<SeedDataDto>(jsonString) ??
                throw new ArgumentException("Felaktig seed-data");

            movieContext.Movie.AddRange(UnifyDuplicates(seedData.Movies));
            movieContext.SaveChanges();
        }

        // Ersätt dubletter av Genre och Actor med samma objekt
        public static List<Movie> UnifyDuplicates(List<Movie> movies)
        {
            Dictionary<string, Genre> genres = [];
            foreach (Movie movie in movies)
            {
                movie.Genres = [.. movie.Genres.Select(genre =>
                {
                    if (!genres.TryGetValue(genre.GenreName, out Genre? existingGenre))
                    {
                        genres.Add(genre.GenreName, genre);
                        return genre;
                    }
                    return existingGenre;
                })];
            }

            Dictionary<(string Name, int? BirthYear), Actor> actors = [];
            foreach (Movie movie in movies)
            {
                movie.Actors = [.. movie.Actors.Select(actor =>
                {
                    var key = (actor.Name, actor.BirthYear);
                    if (!actors.TryGetValue(key, out Actor? existingActor))
                    {
                        actors.Add(key, actor);
                        return actor;
                    }
                    return existingActor;
                })];
            }

            return movies;
        }
    }

    class SeedDataDto
    {
        public required List<Movie> Movies { get; set; }
    }
}
