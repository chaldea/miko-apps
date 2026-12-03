# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repo is

A collection of sample apps (`Anime/`, `FBox/`) built with [Miko](https://github.com/chaldea/miko), a native .NET UI engine: UI is authored as Razor components (`.razor`) and every pixel is drawn with SkiaSharp. There is no browser, WebView, or HTML/CSS runtime, so do not assume web or Blazor behavior. The repo also holds a static `showcase/` website (Node.js) that presents the apps.

The framework source is the `miko/` **git submodule** (`chaldea/miko`). Apps reference its projects directly with `ProjectReference` (not NuGet). Run `git submodule update --init --recursive` after cloning. Changes inside `miko/` belong to a different repo; `miko/CLAUDE.md` has the framework's own guidance.

## Miko reference (read before writing UI)

`AGENTS.md` and `.codex/config.md` refer to a `.miko/` docs folder in the app root. **That folder does not exist in this repo.** The same docs and rules ship with the submodule:

- `miko/agent/.miko/llms.txt` indexes all guides and Ionic component pages.
- `miko/agent/.miko/rules.md` holds the rules that `AGENTS.md` inlines.
- `miko/docs/` has the docs site source.

Rules from `AGENTS.md` that matter most:
- Styles are typed C#: `GlobalStyles.cs` (`StyleSheet` + `CssObject`) or a bound `Style` object. `style="color:red"` does nothing.
- Only Miko's fixed set of elements and attributes exists. Unknown attributes are dropped silently (e.g. `placeholder`, `disabled` on `<input>`).
- Prefer `Miko.Ionic` components. Each component page lists every parameter, event, and slot. A parameter that isn't listed doesn't exist.
- Structure is `IonApp` › `IonPage` › `IonHeader` / `IonContent`. Named slots are child elements (`<Start>`, `<End>`). Once you use one, put the default content in `<ChildContent>`.
- Component events are `EventCallback` parameters. `@onclick` and the other `@on…` directives only work on elements.
- A component re-renders after its own handlers. When a child's callback changes state rendered by another component, call `StateHasChanged()`. Give reorderable list items a `@key`.
- Don't use `@onscroll` or `@onpointermove` for per-frame work.
- Pages use `@page "/route"`. Routes are discovered at build time. Dynamic routes (`/detail/{Id:int}`) and navigation state (`NavigateTo(url, state)` / `GetState<T>()`) are supported and should be used instead of custom navigation or global "selected item" state. `issues/ISSUE-001.md` records this convention.
- Fix every error and warning in your `.razor` files.

## Build and run

The SDK is pinned in `global.json` (.NET `11.0.100`, `rollForward: latestPatch`), and all projects target `net11.0`.

```sh
dotnet build                                   # whole miko-apps.slnx (needs Android/iOS workloads)
dotnet build Anime/MikoApp.Anime.Desktop       # a single host is usually enough
dotnet run --project Anime/MikoApp.Anime.Desktop
dotnet run --project Anime/MikoApp.Anime.Simulator   # device preview + Miko MCP server (localhost:5800)
dotnet run --project FBox/MikoApp.FBox.Desktop
dotnet run --project FBox/MikoApp.FBox.Simulator     # MCP on localhost:5801; FBox/.mcp.json configures it
```

On Windows, close a running host before rebuilding, because the output DLL stays locked.

There is no unit-test project in this repo. Tests are the per-app `*.Verification` console projects. They render the app off-screen with SkiaSharp, drive real hit-tested clicks and keyboard input, and write screenshots, layout boxes, and `.styles.txt` to an output directory (`Anime/artifacts/`, `FBox/artifacts/`, git-ignored). Each flag runs one check suite:

```sh
# Anime
dotnet run --project Anime/MikoApp.Anime.Verification                    # default visual/interaction run
dotnet run --project Anime/MikoApp.Anime.Verification -- --navigation    # routing / back-stack checks
dotnet run --project Anime/MikoApp.Anime.Verification -- --demo-mode
dotnet run --project Anime/MikoApp.Anime.Verification -- --safe-area
dotnet run --project Anime/MikoApp.Anime.Verification -- --images
# FBox
dotnet run --project FBox/MikoApp.FBox.Verification -- --protocol
dotnet run --project FBox/MikoApp.FBox.Verification -- --mode
dotnet run --project FBox/MikoApp.FBox.Verification -- --navigation
dotnet run --project FBox/MikoApp.FBox.Verification -- FBox/artifacts/verification   # full UI pass
```

Add `--ios` for the iOS-style Ionic mode. To run a single check, pass only that flag. The full flag list is in each app's README, and `Anime` also has `--live*` flags that hit real third-party servers, so don't run them casually.

Showcase site (Node ≥ 22, no npm install needed for build or catalog tests):

```sh
cd showcase
npm run dev                                   # build + serve on http://127.0.0.1:4173
npm run build                                 # → showcase/dist
node --test scripts/catalog.test.mjs          # validate apps.json (what CI runs)
npm run covers -- <id> [--capture]            # needs `npm ci` + Playwright; --capture reruns the app's Verification project
```

## Architecture

**Per-app layout**

- `MikoApp.<App>/` is a Razor SDK class library (`Microsoft.NET.Sdk.Razor`) holding all shared UI and logic. It has `App.cs`, `MainLayout.razor`, `GlobalStyles.cs`, `Pages/`, `Components/`, `Services/`, and `Models/`. Assets under `Assets/**` are embedded resources, registered through `builder.AddResourceAssembly(typeof(App).Assembly)`.
- `MikoApp.<App>.{Desktop,Android,iOS,Simulator}/` are thin platform hosts. Each sets `<StartupType>` and imports `Startup.props`, which adds the matching `miko/src/Miko.*` host project reference (Windowing, Android, iOS, or Simulator + McpServer + DevTools).
- `MikoApp.<App>.Verification/` is the off-screen test harness described above. `AppHarness.cs` boots the app and drives it.

**Composition root.** `App.CreateContext(Action<MikoAppBuilder>? configure)` in each shared project creates the `MikoAppBuilder`, calls `AddIonic(theme)`, registers services as singletons, calls `AddStyleSheet(GlobalStyles.Create())`, `UseGeneratedRoutes()` and `UseDefaultLayout<MainLayout>()`, and enables hot reload. Platform hosts and the verification harness all call this one method. The `configure` callback is how the Simulator adds the MCP server without the shared assembly referencing head-only packages.

**State.** Each app has one big singleton store injected into pages through `_Imports.razor` (`@inject AnimeStore Store` / `FBoxStore`) next to a protocol client (`LanercClient`, `FBoxClient`), plus settings and demo-data services. Both apps default to an **offline demo mode** using bundled data and make no network calls. Real-server mode is opt-in, either through the in-app settings page or environment variables (`ANIME_OFFLINE`, `ANIME_DATA_DIR`, `FBOX_DEMO`, `FBOX_API_URL`, `FBOX_DATA_DIR`, …). Tokens and passwords are kept in memory only, never written to disk. Switching mode or server cancels in-flight requests and signs out. Preserve those isolation guarantees when you edit the store or client code.

**Razor compilation (non-obvious).** `Directory.Build.targets` replaces the Razor SDK's source generator with `miko/src/Miko.Razor.Compiler` for every Razor-SDK project that isn't an ASP.NET Core web project. It adds a build-order-only `ProjectReference` to the compiler, and it fails the build if the compiler DLL isn't in `miko/src/Miko.Razor.Compiler/bin/<Config>/net10.0/`. A solution build handles the ordering. If you build a single app project from a clean checkout and hit "Miko.Razor.Compiler was not found", build the compiler project first. It's the same compiler that produces `UseGeneratedRoutes()` and `.razor.css` handling.

**Showcase.** `showcase/apps.json` is the single source of truth for the gallery: id, `sourcePath`, tags, platforms, cover config, and an optional `capture.project`. A new sample app needs a row in the root `README.md` table, an `apps.json` entry, two screenshots plus a generated cover, and its own README for app-specific docs. `.github/workflows/showcase.yml` validates the catalog and deploys to GitHub Pages from `main`.

## Conventions

- `.editorconfig`: LF line endings, UTF-8, 4-space indent for C#, 2-space for project and JSON files, and a required MIT file-header template for `.cs` files.
- App READMEs and `issues/*.md` are mostly written in Chinese. `issues/` holds task briefs and reference screenshots (`issues/anime.md`, `issues/fbox.md`) that the apps were built from. They are not tracked bugs.
- Demo assets (anime posters, FBox reference screenshots, the splash illustration) are third-party material. The MIT license covers only the code (see the README's licensing section), so don't bundle or add new third-party assets without noting their provenance. `Anime/DEMO_ASSETS.md` documents the bundled set.
