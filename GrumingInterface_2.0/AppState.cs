using GrumingInterface_2._0.Models;
using Microsoft.JSInterop;

namespace GrumingInterface_2._0
{
    public class AppState
    {
        private bool _initialized;
        private readonly IJSRuntime _js;

        public VkUserDto? User = null;

        public HttpClient client = new();

        public AppState()
        {
            client.BaseAddress = new Uri("https://324rwtk0-7073.euw.devtunnels.ms/");

            InitializeAsync();
        }

        public async Task InitializeAsync()
        {
            if (_js is null)
                return;

            await _js.InvokeVoidAsync("console.log", "[Blazor] Начинаю запрос профиля...");
            if (_initialized)
                return;

            try
            {
                User = await _js.InvokeAsync<VkUserDto?>("getVkUserInfo");
                await _js.InvokeVoidAsync("console.log", "[Blazor] Профиль загружен:", User);
                _initialized = true;
            }
            catch (Exception ex)
            {
                await _js.InvokeVoidAsync("console.error", "[Blazor] Сбой:", ex.Message);
            }
        }

        public event Action? OnChange;


        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
