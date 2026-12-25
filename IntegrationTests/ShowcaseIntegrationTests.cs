using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using Shouldly;

namespace IntegrationTests
{
    /// <summary>
    /// Boots the Sample.Server.Net11 Blazor application in-memory and asserts that the
    /// BlazorMvc showcase prerenders correctly: routing, layout composition, dynamic
    /// controller composition, and the UI-bus-driven widgets all render server-side.
    /// </summary>
    public class ShowcaseIntegrationTests
    {
        private WebApplicationFactory<Program> _factory = null!;
        private HttpClient _client = null!;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            _factory = new WebApplicationFactory<Program>();
            _client = _factory.CreateClient();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _client.Dispose();
            _factory.Dispose();
        }

        [Test]
        public async Task Home_Renders_Showcase_Prerendered()
        {
            var html = await _client.GetStringAsync("/");

            html.ShouldContain("BlazorMvc Showcase");
            html.ShouldContain("Event-driven shop");
            html.ShouldContain("Product catalog");
            html.ShouldContain("Mechanical Keyboard");
            html.ShouldContain("Noise-Cancelling Headset");
            html.ShouldContain("mvc-cart-badge");   // cart badge composed into the layout header
            html.ShouldContain("Send a notification");
        }

        [Test]
        public async Task Dashboard_Renders_Composed_Widgets()
        {
            var html = await _client.GetStringAsync("/dashboard");

            html.ShouldContain("mvc-dashboard");
            html.ShouldContain("Counter");
            html.ShouldContain("Todo");
            html.ShouldContain("Read the BlazorMvc README");  // seeded todo item
            html.ShouldContain("Increment");
        }

        [Test]
        public async Task Unknown_Route_Renders_NotFound_Fallback()
        {
            var html = await _client.GetStringAsync("/nope");

            html.ShouldContain("Sorry, there's nothing at this address.");
        }
    }
}