using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;

namespace IntegrationTests.Web
{
    /// <summary>Boots the unified Blazor Web App in-memory and proves the nested BlazorMvc
    /// controller tree renders under every render mode (static/prerender, InteractiveServer,
    /// InteractiveWebAssembly, InteractiveAuto), that the WebAssembly hand-off assets are served,
    /// and that each interactive section emits the correct render-mode marker. The browser-side
    /// enhancement itself needs a real browser and is covered by the manual run instructions.</summary>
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

        [Test]
        public async Task ModesRoute_PrerendersAllFourRenderModeSections()
        {
            var response = await _client.GetAsync("/modes");
            response.StatusCode.ShouldBe(HttpStatusCode.OK);
            var html = await response.Content.ReadAsStringAsync();

            // Every render-mode section renders the same nested controller tree.
            html.ShouldContain("Static / prerender");
            html.ShouldContain("InteractiveServer");
            html.ShouldContain("InteractiveWebAssembly");
            html.ShouldContain("InteractiveAuto");
            // One nested tree per section => four Outer panels.
            (html.Split("Outer panel (level 1)").Length - 1).ShouldBe(4);
        }

        [Test]
        public async Task RenderModes_EmitCorrectInteractiveMarkers()
        {
            // Headless proof that each matrix section runs in its intended mode: the three
            // interactive sections emit Blazor render-mode markers; the static section emits none.
            var modesResponse = await _client.GetAsync("/modes");
            var modes = await modesResponse.Content.ReadAsStringAsync();
            modes.ShouldContain("\"type\":\"server\"");
            modes.ShouldContain("\"type\":\"webassembly\"");
            modes.ShouldContain("\"type\":\"auto\"");

            // The dedicated /nested Auto demo emits an auto marker.
            var nestedResponse = await _client.GetAsync("/nested");
            var nested = await nestedResponse.Content.ReadAsStringAsync();
            nested.ShouldContain("\"type\":\"auto\"");
        }
    }
}
