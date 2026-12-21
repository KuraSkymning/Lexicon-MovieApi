using BlazorWebAppMovieApi.Models;

namespace BlazorWebAppMovieApi.Services
{
    public class MovieApiService
    {
        private readonly AuthenticationService _authenticationService;

        public MovieApiService(AuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public async Task<PagedResultDto<MovieDto>> GetMoviesAsync(int page, int pageSize,
            string orderBy, string title, string genre)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();
            string url = $"movies?page={page}&pageSize={pageSize}&orderBy={orderBy}";
            if (title != "")
            {
                url += $"&title={Uri.EscapeDataString(title)}";
            }
            if (genre != "")
            {
                url += $"&genre={Uri.EscapeDataString(genre)}";
            }

            return await client.GetFromJsonAsync<PagedResultDto<MovieDto>>(url) ??
                EmptyPagedResult<MovieDto>(pageSize);
        }

        public async Task<MovieDto?> GetMovieAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            return await client.GetFromJsonAsync<MovieDto>($"movies/{id}");
        }

        public async Task<MovieDetailDto?> GetMovieDetailsAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            return await client.GetFromJsonAsync<MovieDetailDto>($"movies/{id}/details");
        }

        public async Task CreateMovieAsync(MovieCreateDto movie)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            await client.PostAsJsonAsync<MovieCreateDto>($"movies", movie);
        }

        public async Task UpdateMovieAsync(int id, MovieUpdateDto movie)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            await client.PutAsJsonAsync<MovieUpdateDto>($"movies/{id}", movie);
        }

        public async Task DeleteMovieAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            await client.DeleteAsync($"movies/{id}");
        }

        public async Task<bool> MovieExistsAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            try
            {
                await client.GetFromJsonAsync<MovieDto>($"movies/{id}");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<PagedResultDto<ActorDto>> GetActorsAsync(int page, int pageSize,
            string orderBy, string name)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            string url = $"actors?page={page}&pageSize={pageSize}&orderBy={orderBy}";
            if (name != "")
            {
                url += $"&name={Uri.EscapeDataString(name)}";
            }

            return await client.GetFromJsonAsync<PagedResultDto<ActorDto>>(url) ??
                EmptyPagedResult<ActorDto>(pageSize);
        }

        public async Task<ActorWithMoviesDto?> GetActorAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            return await client.GetFromJsonAsync<ActorWithMoviesDto>($"actors/{id}");
        }

        public async Task CreateActorAsync(ActorCreateDto actor)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            await client.PostAsJsonAsync<ActorCreateDto>($"actors", actor);
        }

        public async Task UpdateActorAsync(int id, ActorUpdateDto actor)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            await client.PutAsJsonAsync<ActorUpdateDto>($"actors/{id}", actor);
        }

        public async Task DeleteActorAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            await client.DeleteAsync($"actors/{id}");
        }

        public async Task<bool> ActorExistsAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            try
            {
                await client.GetFromJsonAsync<ActorWithMoviesDto>($"actors/{id}");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<PagedResultDto<DirectorDto>> GetDirectorsAsync(int page, int pageSize,
            string orderBy, string name)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            string url = $"directors?page={page}&pageSize={pageSize}&orderBy={orderBy}";
            if (name != "")
            {
                url += $"&name={Uri.EscapeDataString(name)}";
            }

            return await client.GetFromJsonAsync<PagedResultDto<DirectorDto>>(url) ??
                EmptyPagedResult<DirectorDto>(pageSize);
        }

        public async Task<DirectorDto?> GetDirectorAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            return await client.GetFromJsonAsync<DirectorDto>($"directors/{id}");
        }

        public async Task CreateDirectorAsync(DirectorCreateDto director)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            await client.PostAsJsonAsync<DirectorCreateDto>($"directors", director);
        }

        public async Task UpdateDirectorAsync(int id, DirectorUpdateDto director)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            await client.PutAsJsonAsync<DirectorUpdateDto>($"directors/{id}", director);
        }

        public async Task DeleteDirectorAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            await client.DeleteAsync($"directors/{id}");
        }

        public async Task<bool> DirectorExistsAsync(int id)
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            try
            {
                await client.GetFromJsonAsync<DirectorDto>($"directors/{id}");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<string>?> GetGenresAsync()
        {
            using HttpClient client = await _authenticationService.CreateAuthorizedClient();

            return await client.GetFromJsonAsync<List<string>>("genres");
        }

        private PagedResultDto<T> EmptyPagedResult<T>(int pageSize)
        {
            return new PagedResultDto<T>()
            {
                Data = [],
                Meta = new PagedResultMeta()
                {
                    CurrentPage = 1,
                    PageSize = pageSize,
                    TotalItems = 0,
                    TotalPages = 1
                }
            };
        }
    }
}
