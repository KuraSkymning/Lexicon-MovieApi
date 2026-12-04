using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.Repositories;
using MovieApi.ServiceContracts;
using MovieApi.Services;
using Scalar.AspNetCore;

namespace MovieApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MovieContext") ??
                throw new InvalidOperationException("Connection string 'MovieContext' not found.");

            // Add services to the container.
            builder.Services.AddDbContext<MovieContext>(options => options.UseSqlServer(connectionString));

            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<HttpResponseExceptionFilter>();
            });

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();
            //builder.Services.AddScoped<IActorService, ActorService>();
            //builder.Services.AddScoped<IDirectorService, DirectorService>();
            //builder.Services.AddScoped<IMovieService, MovieService>();
            //builder.Services.AddScoped<IReportService, ReportService>();
            //builder.Services.AddScoped<IReviewService, ReviewService>();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
