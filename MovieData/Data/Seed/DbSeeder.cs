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

            string seedDataPath = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "SeedData.json");
            string jsonString = File.ReadAllText(seedDataPath);
            SeedDataDto seedData = JsonSerializer.Deserialize<SeedDataDto>(jsonString) ??
                throw new ArgumentException("Felaktig seed-data");

            UnifyGenres(seedData.Movies, movieContext);
            UnifyDuplicates(seedData.Movies);
            AddRandomReviews(seedData);

            movieContext.Movie.AddRange(seedData.Movies);
            movieContext.SaveChanges();
        }

        // Ersätt Genre med kanoniska objekt
        public static void UnifyGenres(List<Movie> movies, MovieContext movieContext)
        {
            Dictionary<string, Genre> genres = [];
            foreach (Genre genre in movieContext.Genre)
            {
                genres[genre.GenreName] = genre;
            }

            foreach (Movie movie in movies)
            {
                movie.Genres = [.. movie.Genres.Select(g => genres[g.GenreName])];
            }
        }

        // Ersätt dubletter av Country, Actor och Director med kanoniska objekt
        public static List<Movie> UnifyDuplicates(List<Movie> movies)
        {
            //Dictionary<string, Genre> genres = [];
            //foreach (Movie movie in movies)
            //{
            //    movie.Genres = [.. movie.Genres.Select(genre =>
            //    {
            //        if (!genres.TryGetValue(genre.GenreName, out Genre? existingGenre))
            //        {
            //            genres.Add(genre.GenreName, genre);
            //            return genre;
            //        }
            //        return existingGenre;
            //    })];
            //}

            Dictionary<string, Country> countries = [];
            foreach (Movie movie in movies)
            {
                if (movie.Country != null)
                {
                    if (!countries.TryGetValue(movie.Country.CountryName, out Country? existingCountry))
                    {
                        countries.Add(movie.Country.CountryName, movie.Country);
                    }
                    else
                    {
                        movie.Country = existingCountry;
                    }
                }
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

            Dictionary<(string Name, int? BirthYear), Director> directors = [];
            foreach (Movie movie in movies)
            {
                if (movie.Director != null)
                {
                    var key = (movie.Director.Name, movie.Director.BirthYear);
                    if (!directors.TryGetValue(key, out Director? existingDirector))
                    {
                        directors.Add(key, movie.Director);
                    }
                    else
                    {
                        movie.Director = existingDirector;
                    }
                }
            }

            return movies;
        }

        private static void AddRandomReviews(SeedDataDto seedData)
        {
            Random rand = new(4711);

            int twentyYearsAgo = DateTime.Now.Year - 20;
            foreach (Movie movie in seedData.Movies)
            {
                int n = movie.Year < twentyYearsAgo ? rand.Next(0, 6) : rand.Next(0, 11);
                for (int i = 0; i < n; i++)
                {
                    movie.Reviews.Add(new Review()
                    {
                        ReviewerName = "Reviewer " + rand.Next(1, 100),
                        Rating = rand.Next(1, 6)
                    });
                }
            }
        }
    }

    class SeedDataDto
    {
        public required List<Movie> Movies { get; set; }
    }
}
