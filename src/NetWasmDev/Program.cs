using System.Runtime.InteropServices.JavaScript;
using NetWasm.UI.Browser;

namespace NetWasmDev;

public static partial class Program
{
    /// <summary>Called from wwwroot/app.mjs once the module is loaded.</summary>
    [JSExport("start")]
    public static void Start() => BrowserApp.Start(new App(), "#app");
}
