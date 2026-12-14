using GrumingInterface_2._0.Models;
using Microsoft.JSInterop;

namespace GrumingInterface_2._0
{
    public class AppState
    {
        private bool _initialized;

        public VkUserDto? User = null;

        public HttpClient client = new();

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
                await js.InvokeVoidAsync("console.log", "[Blazor] Профиль загружен:", User);
                _initialized = true;
            }
            catch (Exception ex)
            {
                await js.InvokeVoidAsync("console.error", "[Blazor] Сбой:", ex.Message);
            }
        }

        public event Action? OnChange;


        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
