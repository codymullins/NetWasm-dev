using NetWasm.UI;
using NetWasmDev.Pages;
using static NetWasm.UI.Html;
using NetWasm.UI.Routing;

namespace NetWasmDev;

public sealed class App : Component
{
    protected override Node Build() =>
        Div(
            Class("site-shell"),
            Header(
                Class("site-header"),
                Div(
                    Class("header-inner"),
                    A(
                        Href("/"),
                        Class("brand"),
                        Attr("aria-label", "NetWasm community home"),
                        Span(Class("brand-mark"), "N"),
                        Span("NetWasm"),
                        Span(Class("brand-label"), "Community")),
                    Nav(
                        Class("top-menu"),
                        Attr("aria-label", "Main navigation"),
                        Link("/", Class("menu-link"), "Projects"),
                        Link("/getting-started", Class("menu-link"), "Getting Started")))),
            Main(
                Routes(
                    () => new HomePage().Render(),
                    new Route("/", _ => new HomePage().Render()),
                    new Route("/getting-started", _ => new GettingStartedPage().Render()))),
            Footer(
                Class("site-footer"),
                Div(
                    Class("footer-inner"),
                    Span("Built with NetWasm and NetWasm.UI."),
                    A(
                        Href(ProjectLinks.Repository),
                        Attr("target", "_blank"),
                        Attr("rel", "noopener noreferrer"),
                        "GitHub",
                        Span(Attr("aria-hidden", "true"), " ↗")))));
}
