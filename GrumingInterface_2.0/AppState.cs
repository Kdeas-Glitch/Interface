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


        public List<Breed> allbreeds = new();

        public List<TypeAnimal> alltypes = new();

        public List<ClientPet> allpets = new();

        public List<Complex> allcomplex = new();

        public List<Service> allservice = new();


        public async Task GetAllList(IJSRuntime js)
        {
            allbreeds = await client.GetFromJsonAsync<List<Breed>>($"api/Breed");

            alltypes = await client.GetFromJsonAsync<List<TypeAnimal>>($"api/Type");

            allpets = await client.GetFromJsonAsync<List<ClientPet>>($"api/Pets");

            allcomplex = await client.GetFromJsonAsync<List<Complex>>($"api/Service/complex");

            allservice = await client.GetFromJsonAsync<List<Service>>($"api/Service");

            await js.InvokeVoidAsync("console.log", allcomplex);
        }

        public async void UpdateClientPets()
        {
            var l = await client.GetFromJsonAsync<List<ClientPet>>($"api/Pets");

            allpets.Clear();

            allpets = l.Where(q => q.IdClient == User.Clientid).ToList();
        }

        public AppState()
        {
            client.BaseAddress = new Uri("https://324rwtk0-7073.euw.devtunnels.ms/");
        }

        public async Task InitializeAsync(IJSRuntime js)
        {
            if (js is null)
                return;

            await js.InvokeVoidAsync("console.log", "запрос профиля");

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

                    reg = true;

                    if (User.Role == "User")
                    {
                        allpets = allpets.Where(q => q.IdClient == User.Clientid).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                await js.InvokeVoidAsync("console.error", "Сбой:", ex.Message);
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
