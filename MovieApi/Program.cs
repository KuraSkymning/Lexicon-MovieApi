using Asp.Versioning;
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

            builder.Services.AddApiVersioning(options =>
            {
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
                options.DefaultApiVersion = new ApiVersion(2, 0);
                options.ReportApiVersions = true;
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            })
            .AddMvc()
            .AddOpenApi();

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

            builder.Services.AddProblemDetails();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi("v1");
            builder.Services.AddOpenApi("v2");

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("BlazorWebAppMovieApi", policy =>
                {
                    policy.WithOrigins("http://localhost:5022", "https://localhost:7152")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi().WithDocumentPerVersion();
                app.MapScalarApiReference(options => options.AddDocuments("v1", "v2"));
            }

            app.UseHttpsRedirection();

            app.UseCors("BlazerWebAppMovieApi");

            app.UseAuthorization();

            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                MovieContext context = scope.ServiceProvider.GetRequiredService<MovieContext>();
                if (context.Database.IsSqlServer())
                {
                    context.Database.Migrate();
                }
            }

            app.Run();
        }
    }
}
