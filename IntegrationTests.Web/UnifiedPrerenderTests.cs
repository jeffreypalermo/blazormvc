using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;

namespace IntegrationTests.Web
{
    /// <summary>Boots the unified Blazor Web App (Auto render mode) in-memory and proves the
    /// server renders the nested BlazorMvc controller tree, and that the WebAssembly
    /// hand-off assets are served. The browser-side WASM enhancement itself needs a real
    /// browser and is covered by the manual run instructions, not here.</summary>
    public class UnifiedPrerenderTests
    {
        private WebApplicationFactory<Program> _factory = null!;
        private HttpClient _client = null!;

        [OneTimeSetUp]
        public void Setup()
        {
            _factory = new WebApplicationFactory<Program>();
            _client = _factory.CreateClient();
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            _client.Dispose();
            _factory.Dispose();
        }

        [Test]
        public async Task NestedRoute_PrerendersAllThreeControllerLevels()
        {
            var response = await _client.GetAsync("/nested");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);
            var html = await response.Content.ReadAsStringAsync();

            html.ShouldContain("Nested controllers");
            html.ShouldContain("Outer panel (level 1)");
            html.ShouldContain("Middle panel (level 2)");
            html.ShouldContain("Inner panel (level 3)");
            html.ShouldContain("Ping the bus");
        }

        [Test]
        public async Task WebAssemblyHandoff_AssetsAreServed()
        {
            // The Auto render mode needs blazor.web.js + the .NET runtime bootstrapper.
            var js = await _client.GetAsync("_framework/blazor.web.js");
            js.IsSuccessStatusCode.ShouldBeTrue();
            var dotnet = await _client.GetAsync("_framework/dotnet.js");
            dotnet.IsSuccessStatusCode.ShouldBeTrue();
        }

        [Test]
        public void UnknownRoute_ReturnsNotFound()
        {
            var response = _client.GetAsync("/no-such-page").GetAwaiter().GetResult();
            // The unified app's endpoint routing returns 404 for unmatched routes
            // (it does not crash with a 5xx).
            ((int)response.StatusCode).ShouldBe(404);
        }
    }
}
