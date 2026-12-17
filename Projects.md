# NetWasm Projects

A curated list of projects, UI libraries, samples and demos built with or for [NetWasm](https://www.netwasm.com/).

## NetWasm

| Name | Author | Description | GitHub |
|---|---|---|---|
| [NetWasm](https://www.netwasm.com/) | `zion-sati` | The project that started it all. Independent C# 15/.NET toolchain and runtime for WebAssembly and WASI. Compiles .NET CIL ahead-of-time into standalone components with precise garbage collection, runtime async, NuGet compatibility and JavaScript interop. | [🔗](https://github.com/zion-sati/NetWasm) |
| [SharpFlare](https://sebastienros.github.io/SharpFlare/) | `sebastienros` | Build Cloudflare Workers in C# / .NET, compiled ahead-of-time by NetWasm to tiny standalone WebAssembly modules with a Wrangler-ready bundle and full platform bindings. | [🔗](https://github.com/sebastienros/SharpFlare) |
| [NetWasm.Libraries](https://github.com/zion-sati/NetWasm.Libraries) | `zion-sati` | Ported .NET standard library packages and NetWasm-authored browser APIs targeting `net10.0-netwasm`, on a pay-for-what-you-use model. | [🔗](https://github.com/zion-sati/NetWasm.Libraries) |

## UI Libraries

| Name | Author | Description | GitHub |
|---|---|---|---|
| [NetWasm.UI](https://matengo.github.io/NetWasm.UI/) | `matengo` | Reflection-free, signal-driven C# UI framework for the browser (inspired by Solid and Svelte), compiled ahead-of-time to WebAssembly with NetWasm. Includes `.nwui` templates, router, forms, async/Suspense and DI. | [🔗](https://github.com/matengo/NetWasm.UI) |
| [NetWasm.IMGUI](https://ambitious-mud-0ec34900f.8.azurestaticapps.net/) | `jburman` | WebGPU-backed immediate mode UI primitives library for C# on NetWasm, with three-pass flex layout, DPR-aware text/glyph atlas and single-flush batched rendering. | [🔗](https://github.com/jburman/NetWasm.IMGUI) |
| [Dnet.NetWasm](https://datalnet.com/netwasm/) | `ValdtechSSO` | Dnet.Blazor's look, design tokens, themes and accessibility built natively on NetWasm.UI. Full styled components — broad component set with a strong `BlgGrid` data grid and themes. | [🔗](https://github.com/ValdtechSSO/DnetNetWasmUI) |
| [BlaizioNw](https://james-j-li.github.io/blaizio-netwasm/) | `james-j-li` | 77 accessible, themeable C# UI components built on NetWasm.UI, plus a chart (`BzPlot`, up to 10 million points), a data grid (`BzDataGrid`, 1 million rows) and a scheduler. Showcase with high-scale data viz and grid. | [🔗](https://github.com/james-j-li/blaizio-netwasm) |
| [materialwasm](https://pearlve.github.io/materialwasm/) | `Pearlve` | Material Design 3 component library in C# for NetWasm, with a responsive demo site. | [🔗](https://github.com/Pearlve/materialwasm) |

## Cool samples and demo's

| Name | Author | Description | GitHub |
|---|---|---|---|
| [NetWasm Playground](https://playground.netwasm.com/) | `zion-sati` | Compile and run C# 15 as WebAssembly entirely in the browser with NetWasm; inspect diagnostics and download the standalone Wasm component. | [🔗](https://github.com/zion-sati/NetWasm.Playground) |
| [NetWasm.IMGUI Live Samples](https://ambitious-mud-0ec34900f.8.azurestaticapps.net/) | `jburman` | Live samples for NetWasm.IMGUI: Showcase & 2K Stress Test, Notepad Clone, Space Invaders, Laser Hockey and DoomSharp (a pure C# Doom engine running Freedoom). | [🔗](https://github.com/jburman/NetWasm.IMGUI) |
| [NetWasm.UI Live Examples](https://matengo.github.io/NetWasm.UI/examples) | `matengo` | Interactive examples of NetWasm.UI components and patterns, running as a NetWasm.UI app. | [🔗](https://github.com/matengo/NetWasm.UI) |
| [BlaizioNw Showcase](https://james-j-li.github.io/blaizio-netwasm/) | `james-j-li` | Component gallery, million-point plot, million-row data grid, scheduler demos and full dashboard/ERP example apps built with BlaizioNw. | [🔗](https://github.com/james-j-li/blaizio-netwasm) |
| [Dnet.NetWasm Showcase](https://datalnet.com/netwasm/) | `ValdtechSSO` | Live showcase of the Dnet.NetWasm component library, including the `BlgGrid` data grid, themes, image lab and trace viewer. | [🔗](https://github.com/ValdtechSSO/DnetNetWasmUI) |
| [NetWasm Scheduler](https://james-j-li.github.io/netwasm-scheduler/) | `james-j-li` | C# scheduling engine with a smooth WebAssembly resource timeline (NetWasm.UI), shown with 20,000 events, plus feature demos. | [🔗](https://github.com/james-j-li/netwasm-scheduler) |
| [RegexStorm](https://regexstorm.netwasm.com) | `zion-sati` | A .NET regular expression tester that runs entirely in the browser, built with C# and NetWasm. | [🔗](https://github.com/zion-sati/RegexStorm) |
| [NetWasm Cloudflare Workers Samples](https://netwasm-poc.mailpost.workers.dev/) | `michielpost` | A NetWasm.UI client and SharpFlare worker demonstrating Cloudflare Workers features in C#: JSON responses, KV, R2, Queues, the Cache API, cron triggers and bearer-token auth. | [🔗](https://github.com/michielpost/NetWasm-poc) |
| [Starling](https://starlingbrowser.com/) | `voltern-org` | An embeddable browser engine written in C#. NetWasm compiles Starling's rendering engine to WebAssembly so it can render its own website inside your browser. Developers can also use NetWasm to compile C# plugins that run in Starling's own WebAssembly runtime. [Live demo](https://starlingbrowser.com/#engines) · [Code samples](https://github.com/voltern-org/starling/tree/main/samples) | [🔗](https://github.com/voltern-org/starling) |
