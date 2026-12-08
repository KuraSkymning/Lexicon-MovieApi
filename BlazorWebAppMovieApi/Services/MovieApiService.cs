using BlazorWebAppMovieApi.Models;

namespace BlazorWebAppMovieApi.Services
{
    public class MovieApiService
    {
        private readonly IHttpClientFactory _clientFactory;

        public MovieApiService(IHttpClientFactory httpClientFactory)
        {
            _clientFactory = httpClientFactory;
        }

        private HttpClient CreateClient()
        {
            return _clientFactory.CreateClient("MovieApi");
        }

        public async Task<PagedResultDto<MovieDto>> GetMoviesAsync(int page, int pageSize, string title)
        {
            using HttpClient client = CreateClient();
            string url = $"movies?page={page}&pageSize={pageSize}";
            if (title != "")
            {
                url += $"&title={Uri.EscapeDataString(title)}";
            }

            return await client.GetFromJsonAsync<PagedResultDto<MovieDto>>(url) ??
                new PagedResultDto<MovieDto>()
                {
                    Data = [],
                    Meta = new PagedResultMeta()
                    {
                        CurrentPage = 1,
                        PageSize = 10,
                        TotalItems = 0,
                        TotalPages = 1
                    }
                };
        }

        public async Task<MovieDto?> GetMovieAsync(int id)
        {
            using HttpClient client = CreateClient();

            return await client.GetFromJsonAsync<MovieDto>($"movies/{id}");
        }

        public async Task<MovieDetailDto?> GetMovieDetailsAsync(int id)
        {
            using HttpClient client = CreateClient();

            return await client.GetFromJsonAsync<MovieDetailDto>($"movies/{id}/details");
        }

        public async Task CreateMovieAsync(MovieCreateDto movie)
        {
            using HttpClient client = CreateClient();

            await client.PostAsJsonAsync<MovieCreateDto>($"movies", movie);
        }

        public async Task UpdateMovieAsync(int id, MovieUpdateDto movie)
        {
            using HttpClient client = CreateClient();

            await client.PutAsJsonAsync<MovieUpdateDto>($"movies/{id}", movie);
        }

        public async Task DeleteMovieAsync(int id)
        {
            using HttpClient client = CreateClient();

            await client.DeleteAsync($"movies/{id}");
        }

        public async Task<bool> MovieExistsAsync(int id)
        {
            using HttpClient client = CreateClient();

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
    }
}
