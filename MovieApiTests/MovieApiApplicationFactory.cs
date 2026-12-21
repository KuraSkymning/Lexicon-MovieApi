using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using MovieApi.Data;
using MovieInfrastructure.Data;
using System.Data.Common;

namespace MovieApiTests
{
    public class MovieApiApplicationFactory : WebApplicationFactory<MovieApi.Program>
    {

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var dbContextDescriptor = services.SingleOrDefault(
                    d => d.ServiceType ==
                        typeof(IDbContextOptionsConfiguration<MovieContext>));
                services.Remove(dbContextDescriptor!);

                var dbConnectionDescriptor = services.SingleOrDefault(
                    d => d.ServiceType ==
                        typeof(DbConnection));
                services.Remove(dbConnectionDescriptor!);

                services.AddKeyedSingleton<DbConnection>("Movie", (_, _) =>
                {
                    var connection = new SqliteConnection("DataSource=:memory:");
                    connection.Open();
                    return connection;
                });

                services.AddDbContext<MovieContext>((container, options) =>
                {
                    var connection = container.GetRequiredKeyedService<DbConnection>("Movie");
                    options.UseSqlite(connection);
                });

                dbContextDescriptor = services.SingleOrDefault(
                    d => d.ServiceType ==
                        typeof(IDbContextOptionsConfiguration<IdentityContext>));
                services.Remove(dbContextDescriptor!);

                services.AddKeyedSingleton<DbConnection>("Identity", (_, _) =>
                {
                    var connection = new SqliteConnection("DataSource=:memory:");
                    connection.Open();
                    return connection;
                });

                services.AddDbContext<IdentityContext>((container, options) =>
                {
                    var connection = container.GetRequiredKeyedService<DbConnection>("Identity");
                    options.UseSqlite(connection);
                });
            });

            builder.UseEnvironment("Development");
        }

        public MovieContext CreateMovieContext()
        {
            MovieContext context = Services.CreateScope().ServiceProvider.GetService<MovieContext>()!;
            context.Database.EnsureCreated();
            return context;
        }

        public async Task<IdentityContext> CreateIdentityContext()
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IdentityContext>();
            context.Database.EnsureCreated();
            await IdentitySeeder.SeedAsync(scope.ServiceProvider);
            return context;
        }
    }
}