using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MovieApi.Data;
using MovieApi.DomainContracts;
using MovieApi.Repositories;
using MovieApi.ServiceContracts;
using MovieApi.Services;
using MovieInfrastructure;
using MovieInfrastructure.Data;
using Scalar.AspNetCore;
using System.Text;

namespace MovieApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("MovieContext") ??
                throw new InvalidOperationException("Connection-strängen 'MovieContext' hittades inte.");
            builder.Services.AddDbContext<MovieContext>(options => options.UseSqlServer(connectionString));

            connectionString = builder.Configuration.GetConnectionString("IdentityContext") ??
                throw new InvalidOperationException("Connection-strängen 'IdentityContext' hittades inte.");
            builder.Services.AddDbContext<IdentityContext>(options => options.UseSqlServer(connectionString));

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
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            //builder.Services.AddScoped<IActorService, ActorService>();
            //builder.Services.AddScoped<IDirectorService, DirectorService>();
            //builder.Services.AddScoped<IMovieService, MovieService>();
            //builder.Services.AddScoped<IReportService, ReportService>();
            //builder.Services.AddScoped<IReviewService, ReviewService>();

            builder.Services.AddProblemDetails();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi("v1");
            builder.Services.AddOpenApi("v2");

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Products API",
                    Version = "v1"
                });

                options.SwaggerDoc("v2", new OpenApiInfo
                {
                    Title = "Products API",
                    Version = "v2"
                });

                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "MovieCore.xml"));
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "MoviePresentation.xml"));

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT-1234567890abcdefghijklmnopqrstuvxz"
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("BlazorWebAppMovieApi", policy =>
                {
                    policy.WithOrigins("http://localhost:5022", "https://localhost:7152")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            var jwtSettings = builder.Configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

            builder.Services.AddAuthorization();

            builder.Services.AddDataProtection();

            builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<IdentityContext>()
            .AddDefaultTokenProviders();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi().WithDocumentPerVersion();
                app.MapScalarApiReference(options => options.AddDocuments("v1", "v2"));
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MovieApi v1");
                    options.SwaggerEndpoint("/swagger/v2/swagger.json", "MovieApi v2");
                });
            }

            app.UseHttpsRedirection();

            app.UseCors("BlazerWebAppMovieApi");

            app.UseAuthorization();

            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                MovieContext movieContext = scope.ServiceProvider.GetRequiredService<MovieContext>();
                if (movieContext.Database.IsSqlServer())
                {
                    movieContext.Database.Migrate();
                }

                IdentityContext identityContext = scope.ServiceProvider.GetRequiredService<IdentityContext>();
                if (identityContext.Database.IsSqlServer())
                {
                    identityContext.Database.Migrate();
                    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
                }
            }

            app.Run();
        }
    }
}
