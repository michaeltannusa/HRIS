using HRIS.Application.Dtos.Auth;
using HRIS.Application.Dtos.Common;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace HRIS.Web.Authentication
{
    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly ILocalStorageService _localStorageService;
        private readonly IServiceProvider _serviceProvider;

        public AuthHeaderHandler(ILocalStorageService localStorageService, IServiceProvider serviceProvider)
        {
            this._localStorageService = localStorageService;
            this._serviceProvider = serviceProvider;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri?.AbsolutePath.Contains("auth/sign-in") == true || 
                request.RequestUri?.AbsolutePath.Contains("auth/refresh") == true)
            {
                return await base.SendAsync(request, cancellationToken);
            }

            var token = await _localStorageService.GetItemAsync<string>("accessToken");

            if (!string.IsNullOrWhiteSpace(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await base.SendAsync(request, cancellationToken);

            if(response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var refreshed = await TryRefreshTokenAsync(cancellationToken);
                if(refreshed)
                {
                    var newToken = await _localStorageService.GetItemAsync<string>("accessToken");
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                    response = await base.SendAsync(request, cancellationToken);
                }
            }

            return response;
        }

        private async Task<bool> TryRefreshTokenAsync(CancellationToken cancellationToken)
        {
            try
            {
                var accessToken = await _localStorageService.GetItemAsync<string>("accessToken");
                var refreshToken = await _localStorageService.GetItemAsync<string>("refreshToken");

                if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(refreshToken))
                    return false;

                var clientFactory = _serviceProvider.GetRequiredService<IHttpClientFactory>();
                var client = clientFactory.CreateClient("AuthApiClient");

                var refreshDto = new RefreshTokenRequestDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                };

                var refreshResponse = await client.PostAsJsonAsync("auth/refresh", refreshDto, cancellationToken);
                if(!refreshResponse.IsSuccessStatusCode)
                {
                    await ForceLogoutAsync();
                    return false;
                }

                var result = await refreshResponse.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>(cancellationToken);
                if (result == null || string.IsNullOrWhiteSpace(result?.Data?.AccessToken) || string.IsNullOrWhiteSpace(result?.Data?.RefreshToken))
                    return false;

                await _localStorageService.SetItemAsync("accessToken", result.Data.AccessToken);
                await _localStorageService.SetItemAsync("refreshToken", result.Data.RefreshToken);

                var authProvider = (HrisAuthStateProvider)_serviceProvider.GetRequiredService<AuthenticationStateProvider>();
                authProvider.NotifyUserAuthentication(result.Data.AccessToken);

                return true;
            }
            catch (Exception)
            {
                await ForceLogoutAsync();
                return false;
            }
        }

        private async Task ForceLogoutAsync()
        {
            await _localStorageService.RemoveItemAsync("accessToken");
            await _localStorageService.RemoveItemAsync("refreshToken");

            var authProvider = (HrisAuthStateProvider)_serviceProvider.GetRequiredService<AuthenticationStateProvider>();
            authProvider.NotifyUserLogout();
        }

    }
}
