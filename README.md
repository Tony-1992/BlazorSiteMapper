# BlazorSiteMapper

[![NuGet version](https://img.shields.io/nuget/vpre/BlazorSiteMapper.svg?&label=nuget%20version&logo=nuget&style=flat-square)](https://www.nuget.org/packages/BlazorSiteMapper/)
[![NuGet downloads](https://img.shields.io/nuget/dt/BlazorSiteMapper.svg?&label=downloads&logo=nuget&style=flat-square)](https://www.nuget.org/packages/BlazorSiteMapper) 

BlazorSiteMapper is a sitemap generator for Blazor applications. It helps search engines understand the structure and update frequency of your site's pages.

## Features
- Easy integration with Blazor applications.
- Automatic sitemap generation.
- Supports setting change frequency and priority for each page.

# Usage
Install Package
```
dotnet add package BlazorSiteMapper
```

Add the following `using` to your `Program.cs`
```csharp
using BlazorSiteMapper.Extensions;
```

Add the following to the `Program.cs`
```csharp
builder.Services.RegisterSitemapper();
```

Add the following to the `Program.cs` above your `app.Run();`
```csharp
app.CreateSitemap();
```

Add the following to the `_Imports.razor`
```razor
@using BlazorSitemapper.Sitemap
```

Visit `/sitemap.xml` to see the pages you've opted in.

## Annotate your pages

Add `[SitemapUrl]` without arguments to opt in a page in the app's main assembly. 

If exactly one of its routes has no parameters, the sitemap uses that `@page` path.

```razor
@page "/about"
@attribute [SitemapUrl]
```

This adds `/about` with `ChangeFreq.Daily` and priority `0.5`.

Use an explicit annotation such as `[SitemapUrl("/posts/getting-started", priority: 1.0)]` to choose among multiple static routes, supply a concrete path for a parameterized route, or customize metadata.
