using GrumingInterface_2._0.Models;
using Microsoft.JSInterop;
using System.Net;
using System.Net.Http.Json;

namespace GrumingInterface_2._0
{
    public class AppState
    {
        private bool _initialized;

        public bool reg = false;

        public VkUserDto? User = null;

        public HttpClient client = new();

        public int curPetClient = -1;

        public AppState()
        {
            client.BaseAddress = new Uri("https://324rwtk0-7073.euw.devtunnels.ms/");
        }

        public async Task InitializeAsync(IJSRuntime js)
        {
            if (js is null)
                return;

            await js.InvokeVoidAsync("console.log", "[Blazor] Начинаю запрос профиля...");

            if (_initialized)
                return;

            try
            {
                User = await js.InvokeAsync<VkUserDto?>("getVkUserInfo");

                _initialized = true;

                var r = await client.PostAsJsonAsync(
                    $"api/Users/check?vkid={User.Id}",
                    new
                    {
                        vkid = User.Id
                    }
                );

                if (r.StatusCode == HttpStatusCode.NoContent)
                    reg = false;
                else
                {
                    var ans = await r.Content.ReadFromJsonAsync<AuthR>(); //проверить на админа

                    User.Role = ans.Role;

                    User.Clientid = ans.IdClient;


                    await js.InvokeVoidAsync("console.log", "Роль: ");

                    reg = true;
                }
            }
            catch (Exception ex)
            {
                await js.InvokeVoidAsync("console.error", "[Blazor] Сбой:", ex.Message);
            }
        }

        public event Action? OnChange;


        public string? LastError { get; private set; }

        public class AuthR
        {
            public string? Role { get; set; }
            public int IdClient { get; set; }
        }

        public void SetError(string? message)
        {

            LastError = message;
            NotifyStateChanged();
        }


        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
