using GrumingInterface_2._0.Models;
using Microsoft.JSInterop;
using System.Net;
using System.Net.Http.Json;

namespace GrumingInterface_2._0
{
    public class AppState
    {

#pragma warning disable CS8601 // Возможно, назначение-ссылка, допускающее значение NULL.
#pragma warning disable CS8602 // Разыменование вероятной пустой ссылки.
        private bool _initialized;

        public bool reg = false;

        public VkUserDto? User = null;

        public HttpClient client = new();

        public int curPetClient = -1;

        public OrderClient? curBook = null;

        public History? newBook = null;

        public DateOnly? AdDate = null;

        public List<History> allhistories = new();

        public List<Breed> allbreeds = new();

        public List<TypeAnimal> alltypes = new();

        public List<ClientPet> allpets = new();

        public List<Complex> allcomplex = new();

        public List<Service> allservice = new();


        public async Task GetAllList(IJSRuntime js)
        {
            var res = await client.GetFromJsonAsync<MainRes>($"api/Main");

            if (res == null)
                return;


            allbreeds = res.Breed.ToList();

            alltypes = res.Type.ToList();

            allpets = res.Pets.ToList();

            allcomplex = res.Com.ToList();

            allservice = res.Ser.ToList();
        }

        public async Task GetAllListAdmin()
        {
            var res = await client.GetFromJsonAsync<List<History>>("api/History");

            if (res == null)
                return;

            allhistories = res;
        }

        public class GetAdmin
        {
            public List<History> histories;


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
            if (js is null) return;

            await js.InvokeVoidAsync("console.log", "запрос профиля");

            if (_initialized) return;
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
                    var ans = await r.Content.ReadFromJsonAsync<AuthR>();


                    User.Role = ans.Role;

                    User.Clientid = ans.IdClient;

                    reg = true;

                    if (User.Role == "User")
                    {
                        allpets = allpets.Where(q => q.IdClient == User.Clientid).ToList();
                    }

                    await GetAllListAdmin();

                    await js.InvokeVoidAsync("console.log", allhistories);
                }
            }
            catch (Exception ex)
            {
                await js.InvokeVoidAsync("console.error", "Сбой:", ex.Message);
            }
        }
#pragma warning restore CS8602 // Разыменование вероятной пустой ссылки.
#pragma warning restore CS8601 // Возможно, назначение-ссылка, допускающее значение NULL.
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

        public class MainRes
        {
            public List<Breed> Breed { get; set; } = new();
            public List<TypeAnimal> Type { get; set; } = new();
            public List<ClientPet> Pets { get; set; } = new();
            public List<Service> Ser { get; set; } = new();
            public List<Complex> Com { get; set; } = new();
        }


        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
