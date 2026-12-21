using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Net;
using System.Net.Http.Headers;

namespace BlazorWebAppMovieApi.Services
{
    public class AuthenticationService
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly ProtectedSessionStorage _sessionStorage;

        public AuthenticationService(IHttpClientFactory httpClientFactory, ProtectedSessionStorage SessionStorage)
        {
            _clientFactory = httpClientFactory;
            _sessionStorage = SessionStorage;
        }

        internal async Task<HttpClient> CreateAuthorizedClient()
        {
            var client = _clientFactory.CreateClient("MovieApi");

            string? token = await GetToken();
            if (token != null)
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        private async Task<string?> GetToken()
        {
            return (await _sessionStorage.GetAsync<string>("token")).Value;
        }

        public async Task<bool> IsLoggedIn()
        {
            return (await GetToken()) != null;
        }

        public async Task<bool> Login(string username, string password)
        {
            using HttpClient client = await CreateAuthorizedClient();

            LoginDto login = new() { Username = username, Password = password };
            var response = await client.PostAsJsonAsync<LoginDto>("auth/login", login);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                TokenDto? value = await response.Content.ReadFromJsonAsync<TokenDto>();
                if (value != null)
                {
                    await _sessionStorage.SetAsync("token", value.Token);
                    return true;
                }
            }
            return false;
        }

        public async Task Logout()
        {
            await _sessionStorage.DeleteAsync("token");
        }

        public async Task<string?> GetSecret()
        {
            using HttpClient client = await CreateAuthorizedClient();

            try
            {
                var message = await client.GetFromJsonAsync<MessageDto>("SecureData");
                return message?.Message;
            }
            catch
            {
                return null;
            }
        }
    }

    public class TokenDto
    {
        public string Token { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        /// <summary>Användarnamn</summary>
        public string Username { get; set; } = string.Empty;
        /// <summary>Lösenord</summary>
        public string Password { get; set; } = string.Empty;
    }

    public class MessageDto
    {
        public string Message { get; set; } = string.Empty;
    }
}
