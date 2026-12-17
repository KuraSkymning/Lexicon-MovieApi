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

        private HttpClient CreateClient()
        {
            return _clientFactory.CreateClient("MovieApi");
        }

        public async Task<bool> Login(string username, string password)
        {
            using HttpClient client = CreateClient();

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

        public async Task<string> GetToken()
        {
            var value = await _sessionStorage.GetAsync<string>("token");
            Console.WriteLine("token: " + value.Value);
            return value.Value ?? "";
        }

        public async Task<string?> GetSecret()
        {
            using HttpClient client = CreateClient();
            string token = await GetToken();
            if (token != "")
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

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
