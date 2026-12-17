using NetWasm.UI;
using NetWasmDev.Pages;
using static NetWasm.UI.Html;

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
                        Span(Class("brand-label"), "Community")))),
            Main(new HomePage().Render()),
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
