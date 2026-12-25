using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Palermo.BlazorMvc;
using Sample.Web.Net11.Client.Nested;

namespace IntegrationTests.Web
{
    /// <summary>Proves the nested BlazorMvc controller hierarchy works: three levels of
    /// composition, the innermost controller's method broadcasts on the UI bus, and the
    /// outer/middle controllers react. These are the controller 'methods' exercised in
    /// isolation, independent of any render mode.</summary>
    public class NestedControllerTests
    {
        private BunitContext ctx = null!;

        [SetUp]
        public void Setup()
        {
            ctx = new BunitContext();
            ctx.Services.AddLogging();
            ctx.Services.AddScoped<IUiBus, MvcBus>();
        }

        [TearDown]
        public void TearDown() => ctx.Dispose();

        [Test]
        public void NestedDemo_RendersAllThreeLevels()
        {
            var cut = ctx.Render<NestedDemoController>();

            cut.WaitForAssertion(() =>
            {
                cut.Markup.ShouldContain("Outer panel (level 1)");
                cut.Markup.ShouldContain("Middle panel (level 2)");
                cut.Markup.ShouldContain("Inner panel (level 3)");
                cut.Markup.ShouldContain("Ping the bus");
            });
        }

        [Test]
        public void InnerPing_BroadcastsEvent_OuterAndMiddleReact()
        {
            var cut = ctx.Render<NestedDemoController>();
            cut.WaitForAssertion(() => cut.Markup.ShouldContain("Inner panel (level 3)"));

            // The only button in the tree is the inner controller's Ping button.
            var pingButton = cut.Find("button");
            pingButton.Click();

            // Both Outer and Middle listen for NestedPingEvent and should react.
            cut.WaitForAssertion(() =>
            {
                cut.FindAll(".nested-ping").Count.ShouldBe(2);
                cut.Markup.ShouldContain("ping #1 from Inner");
            });
        }

        [Test]
        public void InnerPing_Twice_UpdatesCountAndMessage()
        {
            var cut = ctx.Render<NestedDemoController>();
            cut.WaitForAssertion(() => cut.Markup.ShouldContain("Inner panel (level 3)"));

            var pingButton = cut.Find("button");
            pingButton.Click();
            cut.WaitForAssertion(() => cut.Markup.ShouldContain("ping #1 from Inner"));

            pingButton.Click();
            cut.WaitForAssertion(() =>
            {
                cut.Markup.ShouldContain("ping #2 from Inner");
                cut.Markup.ShouldContain("Count:");
            });
        }
    }
}
